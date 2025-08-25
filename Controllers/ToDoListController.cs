using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TODOAPI.Data;
using TODOAPI.Models;

namespace TODOAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoListController : ControllerBase
    {
        #region configration
        private readonly ToDoListRepository _toDoListRepository;
        public ToDoListController(ToDoListRepository toDoListRepository)
        {
            _toDoListRepository = toDoListRepository;
        }
        #endregion

        #region getall
        [Authorize]
        [HttpGet]
        public IActionResult GetAllToDoList()
        {
            var todos = _toDoListRepository.GetAll();
            return Ok(todos);
        }
        #endregion

        #region getbyid
        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            var task = _toDoListRepository.GetById(id);
            if (task != null)
            {
                return Ok(task);
            }
            return NotFound();
        }

		#endregion

		//#region getbyid_UserID
		//[Authorize]
		//[HttpGet("User/{UserID}")]
		//public IActionResult GetTaskById_UserID(int UserID)
		//{
		//	var task = _toDoListRepository.GetAll_UserID(UserID);
		//	if (task != null)
		//	{
		//		return Ok(task);
		//	}
		//	return NotFound();
		//}

		//#endregion

		//#region insert
		//[Authorize]
		//      [HttpPost]
		//      public IActionResult InsertToDoList([FromBody] ToDoListModel toDoList)
		//      {
		//          if (toDoList == null)
		//          {
		//              return BadRequest();
		//          }
		//          bool IsInserted = _toDoListRepository.Insert(toDoList);
		//          if (IsInserted)
		//          {
		//              return Ok(new { Message = "task inserted successfuly!" });
		//          }

		//          return StatusCode(500, "An error occurred while inserting task");
		//      }
		//      #endregion

		#region insert
		[Authorize]
		[HttpPost]
		public IActionResult InsertToDoList([FromBody] ToDoListModel toDoList)
		{
			if (toDoList == null)
			{
				return BadRequest();
			}
			bool IsInserted = _toDoListRepository.Insert(toDoList);
			if (IsInserted)
			{
				return Ok(new { Message = "task inserted successfuly!" });
			}

			return StatusCode(500, "An error occurred while inserting task");
		}
		#endregion

		#region update
		[Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateToDoList(int id, [FromBody] ToDoListModel toDoList)
        {
            if (toDoList == null || id != toDoList.Id)
            {
                return BadRequest(new { Message = "task data is invalid or ID mismatch." });
            }

            bool isUpdated = _toDoListRepository.Update(toDoList);

            if (!isUpdated)
            {
                return NotFound(new { Message = "task not found." });
            }

            return NoContent();
        }
        #endregion

        #region Delete
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult DeleteToDo(int id)
        {
            bool isDeleted = _toDoListRepository.Delete(id);
            if (!isDeleted)
            {
                return NotFound($"ToDoList with Id {id} not found or already deleted.");
            }

            return NoContent();
        }
        #endregion

        #region transfer
        [Authorize]
        [HttpPost("MoveToCompleted/{id}")]
        public IActionResult MoveToCompleted(int id)
        {
            bool result = _toDoListRepository.MoveToCompleted(id);
            if (result)
            {
                return Ok(new { Message = "Task moved to Completed successfully." });
            }
            else
            {
                return NotFound(new { Message = "Task not found or could not be moved." });
            }
        }
        #endregion

        #region subtaskcount
        [HttpGet("Task/{Id}")]
        public IActionResult GetSubTasks(int Id)
        {
            var subTasks = _toDoListRepository.TaskWiseSubtask(Id);
            if (subTasks == null || !subTasks.Any())
            {
                return NotFound();
            }
            return Ok(subTasks);
        }

        #endregion
    }
}
