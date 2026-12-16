using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Data;
using Universidade5by5.Models;


namespace Universidade5by5Alone.Repository
{
    public class StudentsRepositoryProcedure
    {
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
                    "SP_CadastrarAluno", Connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pRA", student.RA);
                command.Parameters.AddWithValue("@pNOME", student.Name);
                command.Parameters.AddWithValue("@pCPF", student.CPF);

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