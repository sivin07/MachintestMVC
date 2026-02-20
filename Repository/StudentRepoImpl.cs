using Microsoft.Data.SqlClient;
using System.Data;
using TEST.Models;

namespace TEST.Repository
{
    public class StudentRepoImpl : IStudentRepo
    {

        private readonly string _connectionString;

        public StudentRepoImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStringMVC");
        }
        #region student can see his/her marks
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
        }
        #endregion
    }
}
       
