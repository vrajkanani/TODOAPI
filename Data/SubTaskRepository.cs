using Microsoft.Data.SqlClient;
using System.Data;
using TODOAPI.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TODOAPI.Data
{
    public class SubTaskRepository
    {
        #region configration
        private readonly string _configuration;
        public SubTaskRepository(IConfiguration configuration)
        {
            _configuration = configuration.GetConnectionString("ConnectionString");
        }
        #endregion

        #region getall
        public IEnumerable<SubTaskModel> GetAll()
        {
            var subTask = new List<SubTaskModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_SubTask_GetAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    subTask.Add(new SubTaskModel
                    {
                        SubTaskId = Convert.ToInt32(reader["SubTaskId"]),
                        MainTaskId = Convert.ToInt32(reader["MainTaskId"]),
                        Title = reader["Title"]?.ToString(),
                        Description = reader["Description"]?.ToString(),
                        DueDate = reader["DueDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DueDate"]),
                        Priority = reader["Priority"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Priority"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UpdatedAt"]),
                        IsCompleted = reader["IsCompleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsCompleted"])
                    });
                }
            };
            return subTask;
        }
		#endregion

		//#region getall_userid
		//public IEnumerable<SubTaskModel> GetAll_UserID(int UserID)
		//{
		//	var subTask = new List<SubTaskModel>();
		//	using (SqlConnection connection = new SqlConnection(_configuration))
		//	{
		//		SqlCommand sqlCommand = new SqlCommand("PR_SubTask_GetAll_By_LoginId", connection)
		//		{
		//			CommandType = CommandType.StoredProcedure
		//		};
		//		sqlCommand.Parameters.AddWithValue("@UserID", UserID);

		//		connection.Open();
		//		SqlDataReader reader = sqlCommand.ExecuteReader();
		//		while (reader.Read())
		//		{
		//			subTask.Add(new SubTaskModel
		//			{
		//				SubTaskId = Convert.ToInt32(reader["SubTaskId"]),
		//				MainTaskId = Convert.ToInt32(reader["MainTaskId"]),
		//				Title = reader["Title"]?.ToString(),
		//				Description = reader["Description"]?.ToString(),
		//				DueDate = reader["DueDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DueDate"]),
		//				Priority = reader["Priority"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Priority"]),
		//				CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
		//				UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UpdatedAt"]),
		//				IsCompleted = reader["IsCompleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsCompleted"]),
		//				UserID = Convert.ToInt32(reader["UserID"])
		//			});
		//		}
		//	};
		//	return subTask;
		//}
		//#endregion

		#region getbyid
		public SubTaskModel GetSubTaskById(int subTaskId)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand command = new SqlCommand("PR_SubTask_GetById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@SubTaskId", subTaskId);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new SubTaskModel
                    {
                        SubTaskId = Convert.ToInt32(reader["SubTaskId"]),
                        MainTaskId = Convert.ToInt32(reader["MainTaskId"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        DueDate = reader["DueDate"] as DateTime?,
                        Priority = Convert.ToInt32(reader["Priority"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]),
                        IsCompleted = Convert.ToBoolean(reader["IsCompleted"])
                    };
                }
                return null;
            }
        }
        #endregion

        #region GetByMainTaskId
        public IEnumerable<SubTaskModel> GetByMainTaskId(int mainTaskId)
        {
            var subTask = new List<SubTaskModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_SubTask_GetSubTasksByMainTaskId", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@MainTaskId", mainTaskId);

                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    subTask.Add(new SubTaskModel
                    {
                        SubTaskId = Convert.ToInt32(reader["SubTaskId"]),
                        MainTaskId = Convert.ToInt32(reader["MainTaskId"]),
                        Title = reader["Title"]?.ToString(),
                        Description = reader["Description"]?.ToString(),
                        DueDate = reader["DueDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DueDate"]),
                        Priority = reader["Priority"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Priority"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UpdatedAt"]),
                        IsCompleted = reader["IsCompleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsCompleted"])
                    });
                }
            }
            return subTask;
        }
        #endregion

        #region AddSubTask
        public int AddSubTask(SubTaskModel subTask)
        {
            int newSubTaskId;
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_SubTask_AddSubTask", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@MainTaskId", subTask.MainTaskId);
                sqlCommand.Parameters.AddWithValue("@Title", subTask.Title);
                sqlCommand.Parameters.AddWithValue("@Description", subTask.Description);
                sqlCommand.Parameters.AddWithValue("@DueDate", subTask.DueDate ?? (object)DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@Priority", subTask.Priority);

                connection.Open();
                newSubTaskId = Convert.ToInt32(sqlCommand.ExecuteScalar());
            }
            return newSubTaskId;
        }
        #endregion

        #region EditSubTask
        public bool EditSubTask(SubTaskModel subTask)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_SubTask_EditSubTask", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@SubTaskId", subTask.SubTaskId);
                sqlCommand.Parameters.AddWithValue("@MainTaskId", subTask.MainTaskId);
                sqlCommand.Parameters.AddWithValue("@Title", subTask.Title);
                sqlCommand.Parameters.AddWithValue("@Description", subTask.Description);
                sqlCommand.Parameters.AddWithValue("@DueDate", subTask.DueDate ?? (object)DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@Priority", subTask.Priority);
                sqlCommand.Parameters.AddWithValue("@IsCompleted", subTask.IsCompleted);

                connection.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        #endregion

        #region DeleteSubTask
        public bool DeleteSubTask(int subTaskId, int mainTaskId)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_SubTask_DeleteSubTask", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@SubTaskId", subTaskId);
                sqlCommand.Parameters.AddWithValue("@MainTaskId", mainTaskId);

                connection.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        #endregion

        #region transfer
        public bool MoveToCompletedSubTask(int id)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_SubTask_MoveToCompleted", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                sqlCommand.Parameters.AddWithValue("@SubTaskId", id);

                connection.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        #endregion

        #region GetSubTaskCount
        public int GetSubTaskCount(int Id)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand command = new SqlCommand("PR_SubTask_CountByMainTaskId", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@Id", Id);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
        #endregion

    }
}
