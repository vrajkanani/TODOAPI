using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TODOAPI.Data;
using TODOAPI.Models;

namespace TODOAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubTaskController : ControllerBase
    {
        #region configration
        private readonly SubTaskRepository _subTaskRepository;
        public SubTaskController(SubTaskRepository subTaskRepository)
        {
            _subTaskRepository = subTaskRepository;
        }
        #endregion

        #region getall
        [Authorize]
        [HttpGet]
        public IActionResult GetAllSubTask()
        {
            var subtasks = _subTaskRepository.GetAll();
            return Ok(subtasks);
        }
        #endregion

        #region getbyid
        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetSubTaskById(int id)
        {
            var subTask = _subTaskRepository.GetSubTaskById(id);
            if (subTask == null)
            {
                return NotFound(new { Message = "SubTask not found." });
            }
            return Ok(subTask);
        }
		#endregion

		//#region getbyid_UserID
		//[Authorize]
		//[HttpGet("User/{UserID}")]
		//public IActionResult GetSubTaskById_UserID(int UserID)
		//{
		//	var subTask = _subTaskRepository.GetAll_UserID(UserID);
		//	if (subTask == null)
		//	{
		//		return NotFound(new { Message = "SubTask not found." });
		//	}
		//	return Ok(subTask);
		//}
		//#endregion

		#region GetByMainTaskId
		[Authorize]
        [HttpGet("GetByMainTaskId/{mainTaskId}")]
        public IActionResult GetSubTasksByMainTaskId(int mainTaskId)
        {
            var subtasks = _subTaskRepository.GetByMainTaskId(mainTaskId);
            if (subtasks == null || !subtasks.Any())
            {
                return NotFound($"No subtasks found for MainTaskId {mainTaskId}.");
            }
            return Ok(subtasks);
        }
        #endregion

        #region AddSubTask
        [Authorize]
        [HttpPost]
        public IActionResult AddSubTask([FromBody] SubTaskModel subTask)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int newSubTaskId = _subTaskRepository.AddSubTask(subTask);
            return CreatedAtAction(nameof(GetAllSubTask), new { id = newSubTaskId }, subTask);
        }
        #endregion

        #region EditSubTask
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult EditSubTask(int id, [FromBody] SubTaskModel subTask)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != subTask.SubTaskId)
            {
                return BadRequest("SubTask ID mismatch.");
            }

            bool isUpdated = _subTaskRepository.EditSubTask(subTask);
            if (isUpdated)
            {
                return NoContent();
            }

            return NotFound("SubTask not found or could not be updated.");
        }
        #endregion

        #region DeleteSubTask
        [Authorize]
        [HttpDelete("{subTaskId}/mainTask/{mainTaskId}")]
        public IActionResult DeleteSubTask(int subTaskId, int mainTaskId)
        {
            bool isDeleted = _subTaskRepository.DeleteSubTask(subTaskId, mainTaskId);
            if (isDeleted)
            {
                return NoContent();
            }

            return NotFound("SubTask or MainTask not found.");
        }
        #endregion

        #region transfer
        [Authorize]
        [HttpPost("MoveToCompletedSubTask/{id}")]
        public IActionResult MoveToCompleted(int id)
        {
            bool result = _subTaskRepository.MoveToCompletedSubTask(id);
            if (result)
            {
                return Ok(new { Message = "SubTask moved to Completed successfully." });
            }
            else
            {
                return NotFound(new { Message = "SubTask not found or could not be moved." });
            }
        }
        #endregion

        #region count
        [Authorize]
        [HttpGet("Count/{Id}")]
        public IActionResult GetSubTaskCount(int Id)
        {
            int count = _subTaskRepository.GetSubTaskCount(Id);
            return Ok(count);
        }
        #endregion
    }
}
