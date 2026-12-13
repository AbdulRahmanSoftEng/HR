using BuisnessLogic;
using DataAccess.DTOs.Attendance;
using DataAccess.DTOs.Commons;
using DataAccess.DTOs.Dashbord;
using DataAccess.DTOs.Employee;
using HRMSystem.Controllers.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace HRMSystem.Controllers
{
    [Authorize] // this means: Every endpoints inside this controller, requered a valid JWT Token

    [ApiController]

    [Route("api/Attendances")]
    public class AttendanceController : ControllerBase
    {
        private readonly ILogger<AttendanceController> _logger;
        private readonly IConfiguration _configuration;

        public AttendanceController(ILogger<AttendanceController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        // GET: api/Attendance/All
        [Authorize(Roles = "Super Admin")]
        [HttpGet("All", Name = "GetAllAttendance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<PagedResultDTO<AttendanceDTO>> GetAllAttendance([FromQuery] SearchDTO search)
        {
            if (search.PageNumber <= 0 || search.PageSize <= 0)
                return BadRequest("Invalied pageNumber or pagePerNumber");

            try
            {
                PagedResultDTO<AttendanceDTO> attendances = Attendance.GetAllAttendance(search);
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // GET: api/Attendance/Employees
        [Authorize(Roles = "Super Admin")]
        [HttpGet("EmpForAtt", Name = "GetAllActiveEmployeesDropdown")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<ActiveEmployeesDropdownDTO>> GetAllActiveEmployeesDropdown()
        {
            try
            {
                List<ActiveEmployeesDropdownDTO> employeeForAttendances = Attendance.GetAllActiveEmployeesDropdown();
                return Ok(employeeForAttendances);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // POST: api/Attendance/CheckIn
        [Authorize(Roles = "Super Admin")]
        [HttpPost("CheckIn", Name = "CheckInAttencance")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<AttendanceDTO> CheckInAttencance(
            int employeeId,
            string? notes = null)
        {
            if (employeeId <= 0)
                return BadRequest("Invalied Employee ID");

            try
            {
                int attendanceId = Attendance.CheckIn(employeeId, notes);

                if (attendanceId > 0)
                    return Ok("Employee attendance successfully");
                
                else
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "Failed to attendance employee"
                        );
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred. "
                    );
            }
        }


        // POST: api/Attendance/CheckOut
        [Authorize(Roles = "Super Admin")]
        [HttpPost("CheckOut", Name = "CheckOutAttencance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<AttendanceDTO> CheckOutAttencance(int attendanceId)
        {
            if (attendanceId <= 0)
                return BadRequest("Invalied Attendance ID");

            try
            {
                bool IsChecked = Attendance.CheckOut(attendanceId);

                if (IsChecked)
                    return Ok("Employee attendance successfully");
                else
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "Failed to attendance employee"
                        );
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred. "
                    );
            }
        }

        // GET: api/Attendance/ById
        [Authorize(Roles = "Super Admin")]
        [HttpGet("ById/{attendanceID}", Name = "FindById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<AttendanceDTO> FindById(int attendanceID)
        {
            if (attendanceID <= 0)
                return BadRequest("Invalied Attendance ID");

            try
            {
                Attendance attendance = Attendance.Find(attendanceID);
                if (attendance == null)
                    return NotFound($"Attendance with ID {attendanceID} was not found");

                return Ok(attendance.ADTO);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred. "
                    );
            }
        }

        // GET: api/Attendance/SearchByEmpId
        [Authorize(Roles = "Employee,Super Admin")]
        [HttpGet("SearchByEmpId/{employeeId}", Name = "SearchAllAttendanceByEmpId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<EmployeeDTO>>> SearchAllAttendanceByEmpId(
            int employeeId,
            // IAuthorizationService is injected directly into the action.
            // It allows the controller to ask the authorization system
            // whether the current user is allowed to access a specific resource.
            [FromServices] IAuthorizationService authorizationService)
        {
            if (employeeId <= 0)
                return BadRequest("Invalied Employee ID");

            try
            {

                var authResult = await authorizationService.AuthorizeAsync(
                User,
                employeeId,
                "EmployeeOwnerOrAdmin");

                //_logger.LogWarning("login attempt failed for email: {authResult}", authResult.Succeeded);

                if (!authResult.Succeeded)
                    return Forbid(); // 403

                var attendances = Attendance.GetByEmployee(employeeId);
                if (attendances == null)
                    return NotFound($"Employee Attendances with ID {employeeId} was not found");

                return Ok(attendances);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred. "+ex.Message
                    );
            }
        }

        // GET: api/Attendance/Pagination
        [Authorize(Roles = "Super Admin")]
        [HttpGet("Today", Name = "GetTodayAttendanceRecords")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<TodayAttendanceRecords>> GetTodayAttendanceRecords([FromQuery] SearchDTO search)
        {
            if (search.PageNumber <= 0 || search.PageSize <= 0)
                return BadRequest("Invalied pageNumber or pagePerNumber");

            try
            {
                PagedResultDTO<TodayAttendanceRecords> attendanceRecords = Attendance.GetTodayAttendanceRecords(search);

                return Ok(attendanceRecords);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred. "+ex.Message
                    );
            }
        }

        //  api/Attendance/Statistics
        [Authorize(Roles = "Super Admin")]
        [HttpGet("Statistics", Name = "GetTodayAttendanceStatistics")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<DashboardDTO> GetTodayAttendanceStatistics()
        {
            try
            {
                TodayAttendanceStatisticsDTO statisticsDTO = Attendance.GetTodayAttendanceStatistics();

                if (statisticsDTO == null)
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "Internale server error to featch data");

                return Ok(statisticsDTO);

            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An axexception error failed");
            }
        }



        // GET: api/Attendance/get Attendance id by employee id
        // while return -1 where dose not hase any employee check in attendance for today
        [Authorize(Roles = "Super Admin")]
        [HttpGet("EmployeeID/{employeeId}", Name = "GetTodayAttendanceIDByEmpID")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<int> GetTodayAttendanceIDByEmpID(int employeeId)
        {
            if (employeeId <= 0)
                return BadRequest("Invalied employeeId");

            try
            {
                int AttendanceId = Attendance.GetTodayAttendanceIDByEmpID(employeeId);

                return Ok(AttendanceId);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred. " + ex.Message
                    );
            }
        }

    }
}
