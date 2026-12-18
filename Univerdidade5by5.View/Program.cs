using Universidade5by5.Models;
using Universidade5by5.Repository;
using Universidade5by5Alone.Repository;

//----------------------------INSERCAO DE ALUNO-----------------------------------------
/**var s = new Student(526258, "Lucas Louco", "3321564");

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


/** var student = new Student(1001, "Rafael", "12345678901");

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
**/

/**StudentsRepositoryProcedure repository = new();

Student student = new Student(
    12345,
    "Luciano Barros",
    "12345678999"
);

Phone phone = new Phone("16991020202", "Celular");

student.Phones.Add(phone);

repository.InsertStudent(student);

//----------------------------BUSCA POR RA-----------------------------------------

var repositoryProcedure = new StudentsRepositoryProcedure();

var students = repositoryProcedure.FindAll();
foreach (var interStudent in students)
{
    Console.WriteLine(interStudent);
}
**/
/**
var studentRepository = new StudentsRepositoryProcedure();

Console.Write("Informe o RA do aluno: ");
int ra = int.Parse(Console.ReadLine()!);

Student? student = studentRepository.FindByRA(ra);

if (student != null)
{
    Console.WriteLine($"RA: {student.RA}");
    Console.WriteLine($"Nome: {student.Name}");
    Console.WriteLine($"CPF: {student.CPF}");

    Console.WriteLine("\nTelefones:");

    if (student.Phones.Count > 0)
    {
        foreach (Phone phone in student.Phones)
        {
            Console.WriteLine($"{phone.Number} - {phone.Type}");
        }
    }
    else
    {
        Console.WriteLine("Nenhum telefone cadastrado.");
    }
}
else
{
    Console.WriteLine("Aluno não encontrado!");
}
**/

//----------------------------BUSCA POR TELEFONE-----------------------------------------
/**var studentRepository = new StudentsRepositoryProcedure();

Console.Write("Informe o numero do aluno para pesquisa: ");
string number = Console.ReadLine()!;

List<Student> students = studentRepository.FindByNumber(number);

foreach (Student student in students)
{
    Console.WriteLine(student);

    foreach (Phone phone in student.Phones)
    {
        Console.WriteLine($"Telefone: {phone.Number} - {phone.Type}");
    }
}
  **/

//-------------------------------------Update de Aluno-----------------------------------
/**
var studentRepository = new StudentsRepositoryProcedure();

Console.Write("Informe o RA do aluno para atualização: ");
int ra = int.Parse(Console.ReadLine()!);

//uso a procesure que busca um aluno pro RA
Student student = studentRepository.FindByRA(ra);

if (student != null)
{
    Console.WriteLine(student);

    Console.Write("Informe o novo nome: ");
    student.Name = Console.ReadLine()!;

    Console.Write("Informe o novo CPF: ");
    student.CPF = Console.ReadLine()!;

    if (studentRepository.UpdateStudent(student))
    {
        Console.WriteLine("Aluno atualizado com sucesso!");
    }
    else
    {
        Console.WriteLine("Erro ao atualizar aluno!");
    }
}
else
{
    Console.WriteLine("Aluno não encontrado!");
}

**/

//-------------------------------------Deletar um Aluno-----------------------------------

/**var studentRepository = new StudentsRepositoryProcedure();

Console.Write("Informe o RA do aluno: ");
int ra = int.Parse(Console.ReadLine()!);

Student? student = studentRepository.FindByRA(ra);

if (student != null)
{
    Console.WriteLine(student);

    Console.Write("Deseja realmente excluir o aluno? (S/N): ");
    string confirmacao = Console.ReadLine()!;

    if (confirmacao.ToUpper() == "S")
    {
        if (studentRepository.DeleteStudent(ra))
        {
            Console.WriteLine("Aluno excluído com sucesso!");
        }
        else
        {
            Console.WriteLine("Erro ao excluir aluno!");
        }
    }
    else
    {
        Console.WriteLine("Exclusão cancelada!");
    }
}
else
{
    Console.WriteLine("Aluno não encontrado!");
}
**/

//--------------------------------------MATRICULA-----------------------------------------

//-------------------------------Cadastrar Matricula-------------------------------------
/**var repository = new EnrollmentRepositoryProcedure();

Enrollment enrollment = new Enrollment(
    2027,
    1,
    null,
    33051081
);

if (repository.InsertEnrollment(enrollment))
{
    Console.WriteLine("Matrícula cadastrada com sucesso!");
}
else
{
    Console.WriteLine("Erro ao cadastrar matrícula!");
}
**/

//-------------------------------------Matricula por ID---------------------------------
/**var enrollmentRepository = new EnrollmentRepositoryProcedure();

Console.Write("Informe o ID da matrícula: ");
int id = int.Parse(Console.ReadLine()!);

Enrollment enrollment = enrollmentRepository.FindById(id);

if (enrollment != null)
{
    Console.WriteLine($"ID: {enrollment.Id}");
    Console.WriteLine($"Ano: {enrollment.Year}");
    Console.WriteLine($"Semestre: {enrollment.Semester}");
    Console.WriteLine($"Status: {enrollment.Status}");
    Console.WriteLine($"RA do aluno: {enrollment.StudentRA}");
}
else
{
    Console.WriteLine("Matrícula não encontrada!");
}

**/

//--------------------------------Atualizar Matricula------------------------------
/**
var repository = new EnrollmentRepositoryProcedure();

Console.Write("Informe o ID da matrícula: ");
int id = int.Parse(Console.ReadLine()!);

Enrollment? enrollment = repository.FindById(id);

if (enrollment != null)
{
    Console.WriteLine("Atualizando Matricula");

    Console.Write("Informe o novo ano: ");
    enrollment.Year = int.Parse(Console.ReadLine()!);

    Console.Write("Informe o novo semestre: ");
    enrollment.Semester = int.Parse(Console.ReadLine()!);

    Console.Write("Informe o novo status: ");
    enrollment.Status = Console.ReadLine();

    if (repository.UpdateEnrollment(enrollment))
    {
        Console.WriteLine("Matrícula atualizada com sucesso!");
    }
    else
    {
        Console.WriteLine("Erro ao atualizar matrícula!");
    }
}
else
{
    Console.WriteLine("Matrícula não encontrada!");
}
**/
//----------------------------------Alterar Status Matricula-------------------------------
/**
var repository = new EnrollmentRepositoryProcedure();

   Console.Write("Informe o ID da matrícula: ");
   int id = int.Parse(Console.ReadLine()!);

   Enrollment enrollment = repository.FindById(id);

    if (enrollment != null)
    {
        Console.WriteLine(enrollment);

        Console.Write("Deseja alterar o status da matrícula? (S/N): ");
        string confirmation = Console.ReadLine()!;

        if (confirmation.ToUpper() == "S")
        {
            if (repository.ChangeStatus(id))
            {
                Console.WriteLine("Operação executada com sucesso!");
            }
            else
            {
                Console.WriteLine("Erro ao alterar status!");
            }
        }
    }
    else
    {
        Console.WriteLine("Matrícula não encontrada!");
    }
    **/
//----------------------------------Cadastrar Disciplina-------------------------------
/**
var repository = new SubjectRepositoryProcedure();

Console.Write("Informe a sigla da disciplina: ");
string code = Console.ReadLine();

Console.Write("Informe o nome da disciplina: ");
string name = Console.ReadLine();

Console.Write("Informe a ementa da disciplina: ");
string syllabus = Console.ReadLine();

Console.Write("Informe a carga horária: ");
int workload = int.Parse(Console.ReadLine());

Subject subject = new Subject(code, name, syllabus, workload);

if (repository.InsertSubject(subject))
{
    Console.WriteLine("Disciplina cadastrada com sucesso!");
}
else
{
    Console.WriteLine("Erro ao cadastrar disciplina!");
}
**/
//----------------------------------Update Disciplina-------------------------------
/**
var repository = new SubjectRepositoryProcedure();

Console.Write("Informe a sigla da disciplina: ");
string code = Console.ReadLine();

Console.Write("Informe o novo nome: ");
string name = Console.ReadLine();

Console.Write("Informe a nova ementa: ");
string syllabus = Console.ReadLine();

Console.Write("Informe a nova carga horária: ");
int workload = int.Parse(Console.ReadLine());

Subject subject = new Subject(code, name, syllabus, workload);

if (repository.UpdateSubject(subject))
{
    Console.WriteLine("Disciplina atualizada com sucesso!");
}
else
{
    Console.WriteLine("Não foi possível atualizar a disciplina!");
}

**/
/**
var repository = new SubjectRepositoryProcedure();

Console.Write("Informe a sigla da disciplina para exclusão: ");
string code = Console.ReadLine()!;

Console.Write("Deseja realmente excluir a disciplina? (S/N): ");
string confirmation = Console.ReadLine()!;

if (confirmation.ToUpper() == "S")
{
    if (repository.DeleteSubject(code))
    {
        Console.WriteLine("Disciplina excluída com sucesso!");
    }
}
else
{
    Console.WriteLine("Exclusão cancelada!");
}

**/
/**
var repository = new SubjectRepositoryProcedure();

Console.Write("Informe a sigla da disciplina: ");
string code = Console.ReadLine();

Subject subject = repository.FindByCode(code);

if (subject != null)
{
    Console.WriteLine(subject);
}
else
{
    Console.WriteLine("Disciplina não encontrada!");
}
**/

//----------------------------Atribuicao de matricula e disciplina------------------
/**
var repository = new EnrollmentSubjectRepositoryProcedure();

//O id da matricula possue uma chave estrangeira que é primaria de aluno 
Console.Write("Informe o ID da matricula: ");
int enrollmentId = int.Parse(Console.ReadLine()!);

//a sigla da disciplina vira chave estrangeira em uma terceira tabela junto com a primaria de matricula
Console.Write("Informe a sigla da disciplina: ");
string subjectCode = Console.ReadLine()!.ToUpper();

EnrollmentSubject enrollmentSubject = new EnrollmentSubject(
    enrollmentId, subjectCode
);

if (repository.InsertEnrollmentSubject(enrollmentSubject))
{
    Console.WriteLine("Disciplina vinculada com sucesso!");
}
else
{
    Console.WriteLine("Erro ao vincular disciplina!");
}
**/
//------------------------------Retorno de Disciplina-Matricula por ID---------------------
/**
var repository = new EnrollmentSubjectRepositoryProcedure();

Console.Write("Informe o ID da disciplina-matrícula: ");
int id = int.Parse(Console.ReadLine()!);

EnrollmentSubject? enrollmentSubject = repository.FindEnrollmentSubject(id);

if (enrollmentSubject != null)
{
    Console.WriteLine($"ID: {enrollmentSubject.Id}");
    Console.WriteLine($"Matrícula: {enrollmentSubject.EnrollmentId}");
    Console.WriteLine($"Disciplina: {enrollmentSubject.SubjectCode}");
    Console.WriteLine($"Faltas: {enrollmentSubject.Absences}");
    Console.WriteLine($"Nota 1: {enrollmentSubject.Grade1}");
    Console.WriteLine($"Nota 2: {enrollmentSubject.Grade2}");
    Console.WriteLine($"Substitutiva: {enrollmentSubject.SubstituteGrade}");
    Console.WriteLine($"Média final: {enrollmentSubject.FinalGrade}");
}
else
{
    Console.WriteLine("Registro não encontrado!");
}
**/
//-----------------------------TODAS AS DISCIPLINAS-Matriculas--------------------------------
/**
var repository = new EnrollmentSubjectRepositoryProcedure();

Console.Write("Informe o ID da matrícula: ");
int id = int.Parse(Console.ReadLine()!);

List<EnrollmentSubject> subjects = repository.FindByEnrollmentId(id);

if (subjects.Count > 0)
{
    foreach (EnrollmentSubject subject in subjects)
    {
        Console.WriteLine($"ID: {subject.Id}");
        Console.WriteLine($"Disciplina: {subject.SubjectCode}");
        Console.WriteLine($"Faltas: {subject.Absences}");
        Console.WriteLine($"Nota 1: {subject.Grade1}");
        Console.WriteLine($"Nota 2: {subject.Grade2}");
        Console.WriteLine($"Substitutiva: {subject.SubstituteGrade}");
        Console.WriteLine($"Média final: {subject.FinalGrade}");
        Console.WriteLine("------------------------");
    }
}
else
{
    Console.WriteLine("Nenhuma disciplina encontrada.");
}
**/
//-----------------------------Pesquisa por Disciplina-Matricula--------------------------------
/**
var repository = new EnrollmentSubjectRepositoryProcedure();

Console.Write("Informe o ID da disciplina-matrícula: ");
int id = int.Parse(Console.ReadLine()!);

EnrollmentSubject? subject = repository.FindEnrollmentSubject(id);

if (subject != null)
{
    Console.WriteLine($"Disciplina: {subject.SubjectCode}");
    Console.WriteLine($"Matrícula: {subject.EnrollmentId}");

    Console.Write("Informe a quantidade de faltas: ");
    subject.Absences = int.Parse(Console.ReadLine()!);

    Console.Write("Informe a nota 1: ");
    subject.Grade1 = decimal.Parse(Console.ReadLine()!);

    Console.Write("Informe a nota 2: ");
    subject.Grade2 = decimal.Parse(Console.ReadLine()!);

    Console.Write("Informe a nota substitutiva (ou Enter): ");
    string? sub = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(sub))
    {
        subject.SubstituteGrade = null;
    }
    else
    {
        subject.SubstituteGrade = decimal.Parse(sub);
    }

    if (repository.UpdateEnrollmentSubject(subject))
    {
        Console.WriteLine("Notas e faltas atualizadas com sucesso!");
    }
    else
    {
        Console.WriteLine("Erro ao atualizar registro!");
    }
}
else
{
    Console.WriteLine("Registro não encontrado!");
}
**/
 
//----------------------------Desassociar uma Matricula-Disciplina--------------------------------

var repository = new EnrollmentSubjectRepositoryProcedure();

Console.Write("Informe o ID da disciplina-matrícula: ");
int id = int.Parse(Console.ReadLine()!);

EnrollmentSubject? subject = repository.FindEnrollmentSubject(id);

if (subject != null)
{
    Console.WriteLine($"Disciplina: {subject.SubjectCode}");
    Console.WriteLine($"Matrícula: {subject.EnrollmentId}");

    Console.Write("Deseja excluir o vínculo? (S/N): ");
    string confirmation = Console.ReadLine()!;

    if (confirmation.ToUpper() == "S")
    {
        if (repository.DeleteEnrollmentSubject(id))
        {
            Console.WriteLine("Vínculo excluído com sucesso!");
        }
        else
        {
            Console.WriteLine("Erro ao excluir vínculo!");
        }
    }
    else
    {
        Console.WriteLine("Exclusão cancelada!");
    }
}
else
{
    Console.WriteLine("Registro não encontrado!");
}