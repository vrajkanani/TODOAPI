using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TODOAPI.Data;

namespace TODOAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompleteSubTaskController : ControllerBase
    {
        #region Configuration
        private readonly CompleteSubTaskRepository _completeSubTaskRepository;

        public CompleteSubTaskController(CompleteSubTaskRepository completeSubTaskRepository)
        {
            _completeSubTaskRepository = completeSubTaskRepository;
        }
        #endregion

        #region GetAll
        [Authorize]
        [HttpGet]
        public IActionResult GetAllCompleteSubTasks()
        {
            var completeSubTasks = _completeSubTaskRepository.GetAll();
            return Ok(completeSubTasks);
        }
        #endregion

        #region Clear
        [Authorize]
        [HttpDelete("ClearAll")]
        public IActionResult ClearAllCompleteSubTasks()
        {
            _completeSubTaskRepository.ClearAllCompleteSubTasks();
            return Ok(new { message = "All complete subtasks cleared successfully." });
        }
        #endregion
    }
}
