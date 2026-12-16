using Universidade5by5.Models;
using Universidade5by5.Repository;
using Universidade5by5Alone.Repository;
/**
var s = new Student(5461, "John Doe", "1251564");

var repository = new StudentRepository();

bool result = repository.InsertStudent(s);

if (result)
{
    Console.WriteLine("Aluno cadastrado com sucesso!");
}
else
{
    Console.WriteLine("Erro ao cadastrar aluno!");
}
**/

var student = new Student(1001, "Rafael", "12345678901");

student.Phones.Add(new Phone
{
    Number = 33334444,
    Type = "Residencial"
});

var repository = new StudentRepository();

repository.InsertStudent(student);

var repositoryProcedure = new StudentsRepositoryProcedure();

bool result2 = repositoryProcedure.InsertStudent(student);


if (result2)
{
    Console.WriteLine("Aluno cadastrado com sucesso!");
}
else
{
    Console.WriteLine("Erro ao cadastrar aluno!");
}
