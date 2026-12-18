using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Data;
using Universidade5by5.Models;


namespace Universidade5by5Alone.Repository
{
    public class StudentsRepositoryProcedure
    {
        //SqlConnection precisa de um provedore de acesso a dados, que esta sendo 
        // passando no construtor
        public SqlConnection Connection { get; set; }

        public StudentsRepositoryProcedure()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();

                SqlCommand command = new SqlCommand(
                    "SP_CadastrarAluno", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pRA", student.RA);
                command.Parameters.AddWithValue("@pNOME", student.Name);
                command.Parameters.AddWithValue("@pCPF", student.CPF);


                if (student.Phones.Count > 0)
                {
                    command.Parameters.AddWithValue(
                        "@pTelefone", student.Phones[0].Number);

                    command.Parameters.AddWithValue(
                        "@pTipoTelefone", student.Phones[0].Type);
                }

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);

                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<Student> FindAll()
        {
            List<Student> students = new List<Student>();

            try
            {
                Connection.Open();

                string query = "SELECT RA, NOME, CPF FROM Aluno";

                SqlCommand command = new SqlCommand(query, Connection)
                {
                    CommandType = CommandType.Text
                };

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string cpf = reader.GetString(2);

                    Student student = new Student(ra, name, cpf);

                    students.Add(student);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return students;
        }

        //Buscar Aluno por 

        //Buscar o aluno por RA
        public Student FindByRA(int ra)
        {
            Student student = null;

            try
            {
                Connection.Open();

                SqlCommand command = new SqlCommand(
                    "SP_BuscarAlunoPorRA", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pRA", ra);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    if (student == null)
                    {
                        student = new Student(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2)
                        );
                    }

                    if (!reader.IsDBNull(3))
                    {
                        Phone phone = new Phone(
                            reader.GetString(3),
                            reader.GetString(4)
                        );

                        student.Phones.Add(phone);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                Connection.Close();
            }

            return student;
        }


        public List<Student> FindByNumber(string number)
        {

            //Um mesmo numero pode estar associado a varios alunos
            List<Student> students = new List<Student>();

            try
            {
                Connection.Open();

                SqlCommand command = new SqlCommand(
                    "SP_BuscaPorTelefone", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pTelefone", number);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string cpf = reader.GetString(2);

                    //busco o estudante dentro da lista de acordo com RA retornado do banco
                    Student student = students.Find(s => s.RA == ra);

                    if (student == null)
                    {
                        student = new Student(ra, name, cpf);
                        students.Add(student);
                    }

                    Phone phone = new Phone(
                        reader.GetString(3),
                        reader.GetString(4)
                    );

                    student.Phones.Add(phone);

                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                Connection.Close();
            }

            return students;
        }



        public bool UpdateStudent(Student student)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_AtualizarAluno", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pRA", student.RA);
                command.Parameters.AddWithValue("@pNOME", student.Name);
                command.Parameters.AddWithValue("@pCPF", student.CPF);

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);

                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool DeleteSubject(string code)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_DeletarDisciplina", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pSIGLA", code);

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

    }
}

