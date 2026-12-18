namespace Universidade5by5.Models
{
    //Disciplina de Matricula 
    public class EnrollmentSubject
    {
        //Chave primaria
        public int Id { get; set; }

          // Chaves das tabelas Enrollment e Subject
        public int EnrollmentId { get; set; }
        public string SubjectCode { get; set; }

        //Atributos proprios do relacionament
        public int Absences { get; set; }
        public decimal? Grade1 { get; set; }
        public decimal? Grade2 { get; set; }
        public decimal? SubstituteGrade { get; set; }
        public decimal? FinalGrade { get; set; }


        public EnrollmentSubject(int enrollmentId, string subjectCode)
        {
            EnrollmentId = enrollmentId;
            SubjectCode = subjectCode;
        }
    }
}