using POS.Domain.Models;
using POS.Infrastructure.Dtos;

namespace POS.Infrastructure.Mappers;


internal static class StudentMapper
{
    internal static StudentDto ToDto(Student student)
    {
        return new StudentDto(student.Id, student.Name, student.Surname);
    }

    internal static Student ToDomain(StudentDto dto)
    {
        return new Student(dto.Id, dto.Name, dto.Surname);
    }
}
