using POS.Domain.Models;

namespace POS.Tests;

public class StudentTests
{
    [Fact]
    public void Create_WithEmptyName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Student("", "Кулаков"));
    }
    
    [Fact]
    public void Create_WithEmptySurname_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Student("Петя", "   "));
    }

    [Fact]
    public void Create_TrimsSpaces()
    {
        var student = new Student("  Иван ", " Петров  ");

        Assert.Equal("Иван", student.Name);
        Assert.Equal("Петров", student.Surname);
    }

    [Fact]
    public void TwoStudents_HaveDifferentIds()
    {
        var first = new Student("Вася", "Алжинович");
        var second = new Student("Вася", "Алжинович");

        Assert.NotEqual(first.Id, second.Id);
    }


}
