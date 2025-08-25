using Microsoft.Data.SqlClient;
using System.Data;
using TODOAPI.Models;

namespace TODOAPI.Data
{
    public class CompletedTaskRepository
    {
        #region confi
        private readonly string _configuration;
        public CompletedTaskRepository(IConfiguration configuration)
        {
            _configuration = configuration.GetConnectionString("ConnectionString");
        }
        #endregion

        #region getall
        public IEnumerable<CompletedTaskModel> GetAll()
        {
            var completedTask = new List<CompletedTaskModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_SelectCompletedTasks", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    completedTask.Add(new CompletedTaskModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        DueDate = Convert.ToDateTime(reader["DueDate"]),
                        Priority = Convert.ToInt32(reader["Priority"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]),
                        IsCompleted = Convert.ToBoolean(reader["IsCompleted"])
                    });
                }
            };
            return completedTask;
        }
        #endregion

        #region clearall
        public void ClearAllCompletedTasks()
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand command = new SqlCommand("PR_CompletedTask_ClearAll", connection)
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
