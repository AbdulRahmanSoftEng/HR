using BuisnessLogic;
using DataAccess.DTOs.Dashbord;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMSystem.Controllers
{
    [Authorize]
    [Route("api/Dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        // GET: api/Dashboard/Statistics
        [Authorize(Roles = "Super Admin")]
        [HttpGet("Statistics", Name = "GetStatistics")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<DashboardDTO> GetStatistics()
        {
            try
            {
                Dashboard dashboard = Dashboard.GetStatistics();

                if (dashboard == null)
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "Internale server error to featch data");

                return Ok(dashboard.DDTO);

            }catch(Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An axexception error failed");
            }
        }

        // GET: api/Dashboard/RecentAttendances
        [Authorize(Roles = "Super Admin")]
        [HttpGet("RecentAttendances", Name = "GetRecentAttendances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<RecentAttendanceDTO> GetRecentAttendances()
        {
            try
            {
                List<RecentAttendanceDTO> attendances = Dashboard.GetRecentAttendances();

                
                return Ok(attendances);

            }catch(Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An axexception error failed");
            }
        }
    }
}
