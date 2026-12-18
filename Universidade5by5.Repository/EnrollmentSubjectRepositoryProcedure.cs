using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.NetworkInformation;
using System.Text;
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

        public EnrollmentSubject? FindEnrollmentSubject(int id)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_BuscarDisciplinaMatriculaPorID", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pID", id);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    int enrollmentSubjectId = reader.GetInt32(0);
                    int absences = reader.GetInt32(1);

                    decimal? grade1 = null;
                    decimal? grade2 = null;
                    decimal? substituteGrade = null;
                    decimal? finalGrade = null;

                    if (!reader.IsDBNull(2))
                    {
                        grade1 = reader.GetDecimal(2);
                    }

                    if (!reader.IsDBNull(3))
                    {
                        grade2 = reader.GetDecimal(3);
                    }

                    if (!reader.IsDBNull(4))
                    {
                        substituteGrade = reader.GetDecimal(4);
                    }

                    if (!reader.IsDBNull(5))
                    {
                        finalGrade = reader.GetDecimal(5);
                    }


                    string subjectCode = reader.GetString(6);
                    int enrollmentId = reader.GetInt32(7);

                    //atribuo as duas chaves estrangeiras
                    EnrollmentSubject enrollmentSubject = new EnrollmentSubject(
                        enrollmentId, subjectCode
                    );

                    enrollmentSubject.Id = enrollmentSubjectId;
                    enrollmentSubject.Absences = absences;
                    enrollmentSubject.Grade1 = grade1;
                    enrollmentSubject.Grade2 = grade2;
                    enrollmentSubject.SubstituteGrade = substituteGrade;
                    enrollmentSubject.FinalGrade = finalGrade;

                    return enrollmentSubject;
                }
                return null;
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
        }


        public List<EnrollmentSubject> FindByEnrollmentId(int enrollmentId)
        {
            List<EnrollmentSubject> subjects = new List<EnrollmentSubject>();

            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_BuscarDisciplinasPorMatricula", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pMatricula", enrollmentId);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    EnrollmentSubject subject = new EnrollmentSubject(
                        reader.GetInt32(7),
                        reader.GetString(6)
                    );

                    subject.Id = reader.GetInt32(0);
                    subject.Absences = reader.GetInt32(1);

                    if (!reader.IsDBNull(2))
                        subject.Grade1 = reader.GetDecimal(2);

                    if (!reader.IsDBNull(3))
                        subject.Grade2 = reader.GetDecimal(3);

                    if (!reader.IsDBNull(4))
                        subject.SubstituteGrade = reader.GetDecimal(4);

                    if (!reader.IsDBNull(5))
                        subject.FinalGrade = reader.GetDecimal(5);

                    subjects.Add(subject);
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

            return subjects;
        }

        public bool UpdateEnrollmentSubject(EnrollmentSubject subject)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_AtualizarDisciplinaMatricula", Connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@pID", subject.Id);
                command.Parameters.AddWithValue("@pFALTAS", subject.Absences);

                
                command.Parameters.AddWithValue(
                    "@pNOTA1", (object?)subject.Grade1 ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@pNOTA2", (object?)subject.Grade2 ?? DBNull.Value);

                //Se o aluno não realizou a prova substitutiva
                //envia um NULL para o SQL Server.
                command.Parameters.AddWithValue(
                    "@pSUB", (object?)subject.SubstituteGrade ?? DBNull.Value);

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

        public bool DeleteEnrollmentSubject(int id)
        {
            try
            {
                Connection.Open();

                using SqlCommand command = new SqlCommand(
                    "SP_DeletarDisciplinaMatricula", Connection)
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