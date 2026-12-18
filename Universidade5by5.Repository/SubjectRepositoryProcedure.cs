using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class SubjectRepositoryProcedure
    {
        public SqlConnection Connection { get; set; }

        public SubjectRepositoryProcedure()
        {
            Connection = ConnectionDB.CreateConnection();
        }

    public bool InsertSubject(Subject subject)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_CadastrarDisciplina", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pSIGLA", subject.Code);
                command.Parameters.AddWithValue("@pNOME", subject.Name);
                command.Parameters.AddWithValue("@pEMENTA", subject.Syllabus);
                command.Parameters.AddWithValue("@pCARGA_HORARIA", subject.Workload);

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

        public bool UpdateSubject(Subject subject)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_AtualizarDisciplina", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pSIGLA", subject.Code);
                command.Parameters.AddWithValue("@pNOME", subject.Name);
                command.Parameters.AddWithValue("@pEMENTA", subject.Syllabus);
                command.Parameters.AddWithValue("@pCARGA_HORARIA", subject.Workload);

                return command.ExecuteNonQuery() > 0;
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

                int result = Convert.ToInt32(command.ExecuteScalar());

                return result == 1;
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

        public Subject FindByCode(string code)
        {
            Subject subject = null;

            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_BuscarDisciplinaPorSigla", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pSIGLA", code);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    subject = new Subject(
                        reader.GetString(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetInt32(3)
                    );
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

            return subject;
        }
    }
}
