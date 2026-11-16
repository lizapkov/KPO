using System.Globalization;
using POS.Application;
using POS.Domain.Models;

namespace POS.Presentation;

public sealed class ConsoleMenu(Facade facade)
{
    public void Run()
    {
        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            if (choice == null || choice == "0")
            {
                break;
            }

            try
            {
                Handle(choice);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка работы с файлом: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== ПОС ===");
        Console.WriteLine("1. Добавить студента");
        Console.WriteLine("2. Посмотреть список студентов");
        Console.WriteLine("3. Добавить критерий");
        Console.WriteLine("4. Посмотреть список критериев");
        Console.WriteLine("5. Выставить оценку");
        Console.WriteLine("6. Посмотреть оценки студента");
        Console.WriteLine("7. Исправить оценку");
        Console.WriteLine("8. Удалить оценку");
        Console.WriteLine("9. Посчитать итог студента");
        Console.WriteLine("10. Экспортировать итоги в JSON");
        Console.WriteLine("11. Выбрать правило расчёта итога");
        Console.WriteLine("12. Удалить студента (вместе с оценками)");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private void Handle(string choice)
    {
        switch (choice)
        {
            case "1":
                AddStudent();
                break;
            case "2":
                ShowListStudents();
                break;
            case "3":
                AddCriterion();
                break;
            case "4":
                ShowListCriteria();
                break;
            case "5":
                SetEvaluation();
                break;
            case "6":
                ShowListEvaluations();
                break;
            case "7":
                ChangeEvaluation();
                break;
            case "8":
                RemoveEvaluation();
                break;
            case "9":
                ShowFinalScore();
                break;
            case "10":
                ExportResults();
                break;
            case "11":
                ChooseScoringRule();
                break;
            case "12":
                RemoveStudent();
                break;
            default:
                Console.WriteLine("Такого пункта меню нет.");
                break;
        }
    }

    private void AddStudent()
    {
        string name = ReadText("Имя: ");
        string surname = ReadText("Фамилия: ");

        var student = facade.AddStudent(name, surname);
        Console.WriteLine($"Студент добавлен: {student.Surname} {student.Name}");
    }

    private void ShowListStudents()
    {
        var students = facade.GetStudents();

        if (students.Count == 0)
        {
            Console.WriteLine("Список студентов пуст.");
            return;
        }

        for (int i = 0; i < students.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {students[i].Surname} {students[i].Name}");
        }
    }

    private void AddCriterion()
    {
        string title = ReadText("Название критерия: ");
        decimal maxScore = ReadDecimal("Максимальный балл: ");
        decimal weight = ReadDecimal("Вес: ");

        var criterion = facade.AddCriterion(title, maxScore, weight);
        Console.WriteLine($"Критерий добавлен: {criterion.Title}");
    }

    private void ShowListCriteria()
    {
        var criteria = facade.GetCriteria();

        if (criteria.Count == 0)
        {
            Console.WriteLine("Список критериев пуст.");
            return;
        }

        for (int i = 0; i < criteria.Count; i++)
        {
            var c = criteria[i];
            Console.WriteLine($"{i + 1}. {c.Title} (максимум {c.MaxScore}, вес {c.Weight})");
        }
    }

    private Student? ChooseStudent()
    {
        var students = facade.GetStudents();

        if (students.Count == 0)
        {
            Console.WriteLine("Список студентов пуст.");
            return null;
        }

        ShowListStudents();
        int number = ReadNumber("Номер студента: ", students.Count);
        return students[number - 1];
    }

    private Criterion? ChooseCriterion()
    {
        var criteria = facade.GetCriteria();

        if (criteria.Count == 0)
        {
            Console.WriteLine("Список критериев пуст.");
            return null;
        }

        ShowListCriteria();
        int number = ReadNumber("Номер критерия: ", criteria.Count);
        return criteria[number - 1];
    }
    private Evaluation? ChooseEvaluation(Guid studentId)
    {
        var evaluations = facade.GetEvaluations(studentId);

        if (evaluations.Count == 0)
        {
            Console.WriteLine("У этого студента ещё нет оценок.");
            return null;
        }

        PrintEvaluations(evaluations);
        int number = ReadNumber("Номер оценки: ", evaluations.Count);
        return evaluations[number - 1];
    }
    private void SetEvaluation()
    {
        var student = ChooseStudent();
        if (student == null)
        {
            return;
        }

        var criterion = ChooseCriterion();
        if (criterion == null)
        {
            return;
        }

        decimal score = ReadDecimal("Балл: ");
        string? comment = ReadComment();

        facade.SetEvaluation(student.Id, criterion.Id, score, comment);
        Console.WriteLine("Оценка выставлена.");
    }

    private void ShowListEvaluations()
    {
        var student = ChooseStudent();
        if (student == null)
        {
            return;
        }
        var evaluations = facade.GetEvaluations(student.Id);

        if (evaluations.Count == 0)
        {
            Console.WriteLine("У этого студента еще нет оценок.");
            return;
        }

        PrintEvaluations(evaluations);
        
    }

    private void ChangeEvaluation()
    {
        var student = ChooseStudent();
        if (student == null)
        {
            return;
        }
        var evaluation = ChooseEvaluation(student.Id);
        if (evaluation == null)
        {
            return;
        }

        decimal score = ReadDecimal("Новый балл: ");
        string? comment = ReadComment();

        facade.ChangeEvaluation(evaluation.Id, score, comment);
        Console.WriteLine("Оценка исправлена.");
    }

    private void RemoveEvaluation()
    {
        var student = ChooseStudent();
        if (student == null)
        {
            return;
        }

        var evaluation = ChooseEvaluation(student.Id);
        if (evaluation == null)
        {
            return;
        }

        facade.RemoveEvaluation(evaluation.Id);
        Console.WriteLine("Оценка удалена.");
    }

    private void RemoveStudent()
    {
        var student = ChooseStudent();
        if (student == null)
        {
            return;
        }

        Console.Write($"Удалить студента {student.Surname} {student.Name} и все его оценки? (да/нет): ");
        string? answer = Console.ReadLine();

        if (answer == null || answer.Trim().ToLower() != "да")
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        facade.RemoveStudent(student.Id);
        Console.WriteLine("Студент и его оценки удалены.");
    }

    private void ShowFinalScore()
    {
        var student = ChooseStudent();
        if (student == null)
        {
            return;
        }

        var result = facade.CalculateFinalScore(student.Id);
        Console.WriteLine($"Итог студента {student.Surname} {student.Name}: {result.Value} из 10");
    }
    private void ExportResults()
    {
        Console.Write("Имя файла (Enter, чтобы взять results.json): ");
        string? path = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(path))
        {
            path = "results.json";
        }

        facade.ExportResults(path.Trim());
        Console.WriteLine($"Итоги сохранены в файл {path.Trim()}");
    }

    private void ChooseScoringRule()
    {
        var rules = facade.GetScoringRules();
        Console.WriteLine($"Сейчас выбрано: {facade.GetCurrentScoringRule().Name}");

        for (int i = 0; i < rules.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {rules[i].Name}: {rules[i].Description}");
        }

        int number = ReadNumber("Номер правила: ", rules.Count);
        facade.SetScoringRule(rules[number - 1]);

        Console.WriteLine($"Выбрано правило: {rules[number - 1].Name}");
    }
    
    private void PrintEvaluations(IReadOnlyList<Evaluation> evaluations)
    {
        var criteria = facade.GetCriteria();

        for (int i = 0; i < evaluations.Count; i++)
        {
            var e = evaluations[i];
            var criterion = criteria.First(c => c.Id == e.CriterionId);

            Console.WriteLine(
                $"{i + 1}. {criterion.Title}: {e.Score} из {criterion.MaxScore} ({e.Date:dd.MM.yyyy})");

            if (e.Comment != null)
            {
                Console.WriteLine($"   Комментарий: {e.Comment}");
            }
        }
    }
    private static string? ReadComment()
    {
        Console.WriteLine("Введите комментарий или Enter, чтобы пропустить: ");
        string? comment = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(comment))
        {
            return null;
        }

        return comment.Trim();
    }

    private static int ReadNumber(string text, int max)
    {
        while (true)
        {
            Console.Write(text);
            string? answer = Console.ReadLine();

            if (int.TryParse(answer, out int number) && number >= 1 && number <= max)
            {
                return number;
            }

            Console.WriteLine($"Введите число от 1 до {max}.");
        }
    }

    private static string ReadText(string text)
    {
        while (true)
        {
            Console.Write(text);
            string? answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                return answer.Trim();
            }

            Console.WriteLine("Поле не может быть пустым.");
        }
    }

    private static decimal ReadDecimal(string text)
    {
        while (true)
        {
            Console.Write(text);
            string? answer = Console.ReadLine();

            if (answer != null && decimal.TryParse(answer.Replace(',', '.'), 
            NumberStyles.Number,
            CultureInfo.InvariantCulture, out decimal value))
            {
                return value;
            }

            Console.WriteLine("Нужно ввести число, например 7 или 7.5.");
        }
    }
}
