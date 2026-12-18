using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class EnrollmentRepositoryProcedure
    {
        public SqlConnection Connection { get; set; }

        public EnrollmentRepositoryProcedure()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertEnrollment(Enrollment enrollment)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_CadastrarMatricula", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                //O provedor infere o tipo do valor
                command.Parameters.AddWithValue("@pAno", enrollment.Year);
                command.Parameters.AddWithValue("@pSemestre", enrollment.Semester);
                command.Parameters.AddWithValue("@pRA", enrollment.StudentRA);

                //podemos cadastrar uma matricula sem informar o status
                SqlParameter parameter = command.Parameters.Add(
                     "@pStatus", SqlDbType.VarChar, 1);

                //Quando queremos enviar explicitamente um NULL
                //ao banco através do ADO.NET, utilizamos DBNull.Value
                if (enrollment.Status == null)
                {
                    command.Parameters.AddWithValue("@pStatus", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@pStatus", enrollment.Status);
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


        public Enrollment FindById(int id)
        {
            Enrollment enrollment = null;

            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_BuscarMatriculaPorID", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pID", id);

                using SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
            {
                    int idMatricula = reader.GetInt32(0);
                    int year = reader.GetInt32(1);
                    int semester = reader.GetInt32(2);
                    string status = null;
                    int studentRA = reader.GetInt32(4);

                    if (!reader.IsDBNull(3))
                    {
                        status = reader.GetString(3);
                    }

                    enrollment = new Enrollment(
                        idMatricula, year, semester, status, studentRA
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

            return enrollment;
        }


        public bool UpdateEnrollment(Enrollment enrollment)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_AtualizarMatricula", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pID", enrollment.Id);
                command.Parameters.AddWithValue("@pAno", enrollment.Year);
                command.Parameters.AddWithValue("@pSemestre", enrollment.Semester);

                SqlParameter parameter = command.Parameters.Add(
                     "@pStatus", SqlDbType.VarChar, 1);

                if (enrollment.Status == null)
                {
                    command.Parameters.AddWithValue("@pStatus", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@pStatus", enrollment.Status);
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



        public bool ChangeStatus(int id)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_AlterarStatusMatricula", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pID", id);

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
