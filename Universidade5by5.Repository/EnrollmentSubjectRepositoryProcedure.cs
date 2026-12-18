using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class EnrollmentSubjectRepositoryProcedure
    {
        public SqlConnection Connection { get; set; }

        public EnrollmentSubjectRepositoryProcedure()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertEnrollmentSubject(EnrollmentSubject enrollmentSubject)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_CadastrarDisciplinaMatricula", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue(
                    "@pMatricula", enrollmentSubject.EnrollmentId);

                command.Parameters.AddWithValue(
                    "@pDisciplina", enrollmentSubject.SubjectCode);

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