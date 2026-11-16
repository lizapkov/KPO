using POS.Domain.Models;

namespace POS.Domain.Repositories;

public interface IStudentRepository
{
    void Add(Student student);
    void Remove(Guid id);
    Student? GetById(Guid id);
    IReadOnlyList<Student> GetAll();
}
