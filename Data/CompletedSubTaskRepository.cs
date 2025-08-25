using Microsoft.Data.SqlClient;
using System.Data;
using TODOAPI.Models;

namespace TODOAPI.Data
{
    public class CompleteSubTaskRepository
    {
        #region confi
        private readonly string _configuration;

        public CompleteSubTaskRepository(IConfiguration configuration)
        {
            _configuration = configuration.GetConnectionString("ConnectionString");
        }
        #endregion

        #region getall
        public IEnumerable<CompleteSubTaskModel> GetAll()
        {
            var completeSubTasks = new List<CompleteSubTaskModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_CompleteSubTask_GetAllCompleteSubTasks", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    completeSubTasks.Add(new CompleteSubTaskModel
                    {
                        CompleteSubTaskId = Convert.ToInt32(reader["CompleteSubTaskId"]),
                        SubTaskId = Convert.ToInt32(reader["SubTaskId"]),
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        DueDate = reader["DueDate"] as DateTime?,
                        Priority = Convert.ToInt32(reader["Priority"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] as DateTime?,
                        CompletedAt = Convert.ToDateTime(reader["CompletedAt"])
                    });
                }
            }
            return completeSubTasks;
        }
        #endregion

        #region clear
        public void ClearAllCompleteSubTasks()
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand command = new SqlCommand("PR_CompleteSubTask_ClearAllCompleteSubTasks", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        #endregion
    }
}
