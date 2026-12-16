using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();

                string query = "INSERT INTO Aluno (RA, Nome, CPF) " +
                               "VALUES (@RA, @Nome, @CPF)";

                SqlCommand command = new SqlCommand(query, Connection);


                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);


                ///Count retorna a quantidade de elementos existentes
                /////No Java, seria equivalente a
                //if (student.getPhones().size() > 0)
                    if (student.Phones.Count > 0)
                {

                    //Enviando os parametros para a procedure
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
    }
}