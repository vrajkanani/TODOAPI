using System.Data;
using TODOAPI.Models;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TODOAPI.Data
{
    public class ToDoListRepository
    {
        #region configration
        private readonly string _configuration;
        public ToDoListRepository(IConfiguration configuration)
        {
            _configuration = configuration.GetConnectionString("ConnectionString");
        }
        #endregion

        #region getall
        public IEnumerable<ToDoListModel> GetAll()
        {
            var toDoList = new List<ToDoListModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_SelectAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    toDoList.Add(new ToDoListModel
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
            return toDoList;
        }
		#endregion

		//#region getall_userid
		//public IEnumerable<ToDoListModel> GetAll_UserID(int UserID)
		//{
		//	var toDoList = new List<ToDoListModel>();
		//	using (SqlConnection connection = new SqlConnection(_configuration))
		//	{
		//		SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_SelectAll_By_LoginId", connection)
		//		{
		//			CommandType = CommandType.StoredProcedure
		//		};
		//		sqlCommand.Parameters.AddWithValue("@UserID", UserID);

		//		connection.Open();
		//		SqlDataReader reader = sqlCommand.ExecuteReader();
		//		while (reader.Read())
		//		{
		//			toDoList.Add(new ToDoListModel
		//			{
		//				Id = Convert.ToInt32(reader["Id"]),
		//				Title = reader["Title"].ToString(),
		//				Description = reader["Description"].ToString(),
		//				DueDate = Convert.ToDateTime(reader["DueDate"]),
		//				Priority = Convert.ToInt32(reader["Priority"]),
		//				CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
		//				UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]),
		//				IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
  //                      UserID = Convert.ToInt32(reader["UserID"])
		//			});
		//		}
		//	};
		//	return toDoList;
		//}
		//#endregion

		#region Getbyid
		public ToDoListModel GetById(int id)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand command = new SqlCommand("PR_ToDoList_GetById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new ToDoListModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        DueDate = reader["DueDate"] as DateTime?,
                        Priority = Convert.ToInt32(reader["Priority"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"])
                    };
                }
                return null;
            }
        }

        #endregion

        #region insert
        public bool Insert(ToDoListModel toDoList)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_Insert", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@Title", toDoList.Title);
                sqlCommand.Parameters.AddWithValue("@Description", toDoList.Description);
                sqlCommand.Parameters.AddWithValue("@DueDate", toDoList.DueDate);
                sqlCommand.Parameters.AddWithValue("@Priority", toDoList.Priority);
                //sqlCommand.Parameters.AddWithValue("@CreatedAt", toDoList.CreatedAt);
                //sqlCommand.Parameters.AddWithValue("@UpdatedAt", toDoList.UpdatedAt);
                //sqlCommand.Parameters.AddWithValue("@IsCompleted", toDoList.IsCompleted);

                connection.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            };
        }
        #endregion

        #region update
        public bool Update(ToDoListModel toDoList)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@Id", toDoList.Id);
                sqlCommand.Parameters.AddWithValue("@Title", toDoList.Title);
                sqlCommand.Parameters.AddWithValue("@Description", toDoList.Description);
                sqlCommand.Parameters.AddWithValue("@DueDate", toDoList.DueDate);
                sqlCommand.Parameters.AddWithValue("@Priority", toDoList.Priority);
                //sqlCommand.Parameters.AddWithValue("@CreatedAt", toDoList.CreatedAt);
                //sqlCommand.Parameters.AddWithValue("@UpdatedAt", toDoList.UpdatedAt);
                //sqlCommand.Parameters.AddWithValue("@IsCompleted", toDoList.IsCompleted);

                connection.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            };
        }
        #endregion

        #region Delete
        public bool Delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@Id", id);

                connection.Open();

                int rowsAffected = sqlCommand.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }
        #endregion

        #region transfer
        public bool MoveToCompleted(int id)
        {
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_MoveToCompleted", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                sqlCommand.Parameters.AddWithValue("@Id", id);

                connection.Open();
                int rowsAffected = sqlCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        #endregion

        #region maintaskdropdown
        public IEnumerable<ToDoListModel> GetMainTasks()
        {
            var mainTasks = new List<ToDoListModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_ToDoList_SelectMainTasks", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    mainTasks.Add(new ToDoListModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                    });
                }
            }
            return mainTasks;
        }
        #endregion

        #region subtaskcount
        public IEnumerable<SubTaskModel> TaskWiseSubtask(int Id)
        {
            var subTaskList = new List<SubTaskModel>();
            using (SqlConnection connection = new SqlConnection(_configuration))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_Task_Wise_Subtask", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@Id", Id);
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    subTaskList.Add(new SubTaskModel
                    {
                        SubTaskId = Convert.ToInt32(reader["SubTaskId"]),
                        Title = reader["Title"].ToString()
                    });
                }
            };
            return subTaskList;
        }

        #endregion
    }
}
