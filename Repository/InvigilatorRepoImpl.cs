using Microsoft.Data.SqlClient;
using System.Data;
using TEST.Models;
using TEST.ViewModel;

namespace TEST.Repository
{
    public class InvigilatorRepoImpl:IInvigilatorRepo   
    {

        private readonly string _connectionString;

        public InvigilatorRepoImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStringMVC");
        }

        #region list studentbasic

        public List<StudentModel> GetActiveStudentsBasic()
        {
            List<StudentModel> students = new List<StudentModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetActiveStudentsBasic", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentModel student = new StudentModel
                            {
                                StudentId = Convert.ToInt32(reader["StudentId"]),
                                RollNumber = reader["RollNumber"].ToString(),
                                Name = reader["Name"].ToString()
                            };

                            students.Add(student);
                        }
                    }
                }
            }

            return students;
        }

        #endregion

        #region list student marks by id
        public List<StudentMarkModel> GetStudentMarksByStudentId(int studentId)
        {
            List<StudentMarkModel> marksList = new List<StudentMarkModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetStudentMarksByStudentId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            marksList.Add(new StudentMarkModel
                            {
                                SubjectName = reader["SubjectName"].ToString(),
                                Marks = Convert.ToInt32(reader["Marks"])
                            });
                        }
                    }
                }
            }

            return marksList;
            #endregion
        }



        public StudentEditViewModel GetMarksForEdit(int studentId)
        {
            var model = new StudentEditViewModel();
            model.StudentId = studentId;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetStudentMarksByStudentId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string subject = reader["SubjectName"].ToString();
                            int marks = Convert.ToInt32(reader["Marks"]);

                            if (subject == "Maths")
                                model.MathsMarks = marks;
                            else if (subject == "Physics")
                                model.PhysicsMarks = marks;
                            else if (subject == "Chemistry")
                                model.ChemistryMarks = marks;
                            else if (subject == "English")
                                model.EnglishMarks = marks;
                            else if (subject == "Programming")
                                model.ProgrammingMarks = marks;
                        }
                    }
                }
            }

            return model;
        }


        public void UpdateStudentMarks(StudentEditViewModel model)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_UpdateStudentMarks", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StudentId", model.StudentId);
                    command.Parameters.AddWithValue("@MathsMarks", model.MathsMarks);
                    command.Parameters.AddWithValue("@PhysicsMarks", model.PhysicsMarks);
                    command.Parameters.AddWithValue("@ChemistryMarks", model.ChemistryMarks);
                    command.Parameters.AddWithValue("@EnglishMarks", model.EnglishMarks);
                    command.Parameters.AddWithValue("@ProgrammingMarks", model.ProgrammingMarks);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
