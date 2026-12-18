namespace Universidade5by5.Models
{
    public class Subject
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int Workload { get; set; }
        public string Syllabus { get; set; }
        public Subject(string code, string name, string syllabus, int workload)
        {
            Code = code;
            Name = name;
            Syllabus = syllabus;
            Workload = workload;
        }

        public override string ToString()
        {
            return $"Sigla: {Code} | Nome: {Name} | " +
                   $"Carga horária: {Workload}";
        }
    }
}