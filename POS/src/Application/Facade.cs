using POS.Domain.Factories;
using POS.Domain.Models;
using POS.Domain.Repositories;
using POS.Domain.Services;


namespace POS.Application;

public sealed class Facade
{
    private readonly IStudentRepository _students;
    private readonly ICriterionRepository _criteria;
    private readonly IEvaluationRepository _evaluations;
    private readonly FinalScoreCalculator _calculator;
    private readonly EvaluationFactory _factory;
    private readonly IResultExporter _exporter;
    private readonly List<IFinalScoreStrategy> _rules;
    private IFinalScoreStrategy _currentRule;

    public Facade(
        IStudentRepository students,
        ICriterionRepository criteria,
        IEvaluationRepository evaluations,
        FinalScoreCalculator calculator,
        EvaluationFactory factory,
        IResultExporter exporter,
        IEnumerable<IFinalScoreStrategy> rules)
    {
        _students = students;
        _criteria = criteria;
        _evaluations = evaluations;
        _calculator = calculator;
        _factory = factory;
        _exporter = exporter;
        _rules = rules.ToList();
        _currentRule = _rules[0];
    }

    public Student AddStudent(string name, string surname)
    {
        var student = new Student(name, surname);
        _students.Add(student);
        return student;
    }

    public IReadOnlyList<Student> GetStudents()
    {
        return _students.GetAll();
    }

    public Criterion AddCriterion(string title, decimal maxScore, decimal weight)
    {
        var criterion = new Criterion(title, maxScore, weight);
        _criteria.Add(criterion);
        return criterion;
    }

    public IReadOnlyList<Criterion> GetCriteria()
    {
        return _criteria.GetAll();
    }

    public Evaluation SetEvaluation(Guid studentId, Guid criterionId, decimal score, string? comment = null)
    {
        var student = FindStudent(studentId);
        var rubric = _criteria.GetAll();
        var studentEvaluations = _evaluations.GetByStudent(studentId);

        var evaluation = _factory.Create(student, criterionId, rubric, studentEvaluations, score, comment);

        _evaluations.Add(evaluation);
        return evaluation;
    }

    public void ChangeEvaluation(Guid evaluationId, decimal newScore, string? comment = null)
    {
        var evaluation = FindEvaluation(evaluationId);
        var criterion = FindCriterion(evaluation.CriterionId);

        evaluation.Change(criterion, newScore, comment);
        _evaluations.Update(evaluation);
    }

    public void RemoveEvaluation(Guid evaluationId)
    {
        FindEvaluation(evaluationId);
        _evaluations.Remove(evaluationId);
    }

    public void RemoveStudent(Guid studentId)
    {
        FindStudent(studentId);

        var evaluations = _evaluations.GetByStudent(studentId);

        foreach (var evaluation in evaluations)
        {
            _evaluations.Remove(evaluation.Id);
        }

        _students.Remove(studentId);
    }

    public IReadOnlyList<Evaluation> GetEvaluations(Guid studentId)
    {
        return _evaluations.GetByStudent(studentId);
    }

    public IReadOnlyList<IFinalScoreStrategy> GetScoringRules()
    {
        return _rules;
    }

    public IFinalScoreStrategy GetCurrentScoringRule()
    {
        return _currentRule;
    }

    public void SetScoringRule(IFinalScoreStrategy rule)
    {
        _currentRule = rule;
    }

    public FinalScore CalculateFinalScore(Guid studentId)
    {
        FindStudent(studentId);

        var criteria = _criteria.GetAll();
        var evaluations = _evaluations.GetByStudent(studentId);

        return _calculator.Calculate(criteria, evaluations, _currentRule);
    }

    public void ExportResults(string path)
    {
        var students = _students.GetAll();

        if (students.Count == 0)
        {
            throw new ArgumentException("Нет студентов для экспорта.");
        }

        var results = new List<StudentResult>();

        foreach (var student in students)
        {
            var score = CalculateFinalScore(student.Id);
            results.Add(new StudentResult(student.Surname, student.Name, score.Value));
        }

        _exporter.Export(results, path);
    }

    private Student FindStudent(Guid id)
    {
        var student = _students.GetById(id);

        if (student == null)
        {
            throw new ArgumentException("Студент не найден.");
        }

        return student;
    }

    private Criterion FindCriterion(Guid id)
    {
        var criterion = _criteria.GetById(id);

        if (criterion == null)
        {
            throw new ArgumentException("Критерий не найден.");
        }

        return criterion;
    }

    private Evaluation FindEvaluation(Guid id)
    {
        var evaluation = _evaluations.GetById(id);

        if (evaluation == null)
        {
            throw new ArgumentException("Оценка не найдена.");
        }

        return evaluation;
    }
}
