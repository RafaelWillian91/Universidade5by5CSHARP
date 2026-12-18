public class Enrollment
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Semester { get; set; }
    public string? Status { get; set; }
    public int StudentRA { get; set; }


    public Enrollment(int year, int semester,
                      string? status, int studentRA)
    {
        Year = year;
        Semester = semester;
        Status = status;
        StudentRA = studentRA;
    }

   
    public Enrollment(int id, int year, int semester,
                      string? status, int studentRA)
        : this(year, semester, status, studentRA)
    {
        Id = id;
    }
}