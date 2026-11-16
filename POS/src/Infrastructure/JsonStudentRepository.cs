using POS.Domain.Models;
using POS.Domain.Repositories;
using POS.Infrastructure.Mappers;

namespace POS.Infrastructure;

internal sealed class JsonStudentRepository(IDataStorage storage) : IStudentRepository
{
    public void Add(Student student)
    {
        var database = storage.Load();
        database.Students.Add(StudentMapper.ToDto(student));
        storage.Save(database);
        
    }

    public void Remove(Guid id)
    {
        var database = storage.Load();
        database.Students.RemoveAll(student => student.Id == id);
        storage.Save(database);
    }

    public Student? GetById(Guid id)
    {
        var dto = storage.Load().Students.FirstOrDefault(stud => stud.Id == id);
        
        if (dto == null)
        {
            return null;
        }

        return StudentMapper.ToDomain(dto);
    }

    public IReadOnlyList<Student> GetAll()
    {
        return storage.Load().Students.Select(StudentMapper.ToDomain).ToList();
    }
    
}
