using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TODOAPI.Data;

namespace TODOAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompletedTaskController : ControllerBase
    {
        #region confi
        private readonly CompletedTaskRepository _completedTaskRepository;
        public CompletedTaskController(CompletedTaskRepository completedTaskRepository)
        {
            _completedTaskRepository = completedTaskRepository;
        }
        #endregion

        #region getall
        [Authorize]
        [HttpGet]
        public IActionResult GetAllToDoList()
        {
            var competetasks = _completedTaskRepository.GetAll();
            return Ok(competetasks);
        }
        #endregion

        #region clear
        [Authorize]
        [HttpDelete("ClearAll")]
        public IActionResult ClearAllCompletedTasks()
        {
            _completedTaskRepository.ClearAllCompletedTasks();
            return Ok(new { message = "All completed tasks cleared successfully." });
        }
        #endregion
    }
}
