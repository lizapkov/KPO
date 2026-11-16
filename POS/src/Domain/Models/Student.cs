namespace POS.Domain.Models;

public sealed class Student
{
    public Guid Id { get; }
    public string Name { get; }
    public string Surname { get;}


    public Student(string name, string surname): this(Guid.NewGuid(), name, surname)
    {
    }

    public Student(Guid id, string name, string surname)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя студента не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(surname))
        {
            throw new ArgumentException("Фамилия студента не может быть пустой.");
        }

        Id = id;
        Name = name.Trim();
        Surname = surname.Trim();
    }


}
