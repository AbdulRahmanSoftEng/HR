using BuisnessLogic;
using BuisnessLogic.Utilities;
using DataAccess.DTOs.Commons;
using DataAccess.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace HRMSystem.Controllers
{
    [Authorize]
    [Route("api/Users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // GET: api/User/All

        [Authorize(Roles = "Super Admin")]
        [HttpGet("All", Name = "GetAllUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<PagedResultDTO<FullUserDTO>> GetAllUser([FromQuery] SearchDTO search)
        {

            if (search.PageNumber <= 0 || search.PageSize <= 0)
                return BadRequest("Invalied pageNumber or pagePerNumber");
            try
            {

                PagedResultDTO<FullUserDTO> users = clsUser.GetAllUsers(search);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // POST: api/User/AddNew
        [Authorize(Roles = "Super Admin")]
        [HttpPost("AddNew", Name = "AddNewUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<FullUserDTO> AddNewUser(UserDTO newUser)
        {
            if(newUser == null ||
                newUser.EmployeeID <= 0 ||
                string.IsNullOrWhiteSpace(newUser.Username) ||
                string.IsNullOrWhiteSpace(newUser.Password) ||
                newUser.RoleID <= 0)
            {
                return BadRequest("Data is invalid");
            }

            try
            {
                newUser.Password = BuisnessLogic.clsUser.HashPassword(newUser.Password); 

                clsUser user = new clsUser(newUser);
                if (!user.Save())
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "internal server error");

                user = BuisnessLogic.clsUser.FindById(user.UserID);

                return Ok(user.FUDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."+ex.Message
                    );
            }
        }

        // GET: api/User/Find by user id
        [Authorize(Roles = "Employee,Super Admin")]
        [HttpGet("{userID}", Name = "FindByUserID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async  Task<ActionResult<FullUserDTO>> FindByUserID(int userID,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (userID <= 0 )
            {
                return BadRequest("Data is invalid");
            }

            try
            {

                var authResult = await authorizationService.AuthorizeAsync(
               User,
               userID,
               "UserOwnerOrAdmin");

                if (!authResult.Succeeded)
                    return Forbid(); // 403

                clsUser? user = BuisnessLogic.clsUser.FindById(userID);
                if (user == null)
                    return NotFound($"dose not exists user by id {userID}");


                return Ok(user.FUDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred." + ex.Message
                    );
            }
        }

        // GET: api/User/Find by emp id
        [Authorize(Roles = "Employee,Super Admin")]
        [HttpGet("ByEmpID/{empId}", Name = "FindByEmpID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<FullUserDTO>> FindByEmpID(int empId,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (empId <= 0 )
            {
                return BadRequest("Data is invalid");
            }

            try
            {

                var authResult = await authorizationService.AuthorizeAsync(
                User,
                empId,
                "EmployeeOwnerOrAdmin");

                if (!authResult.Succeeded)
                    return Forbid(); // 403

                clsUser? user = BuisnessLogic.clsUser.FindByEmpID(empId);
                if (user == null)
                    return NotFound($"dose not exists user by emp id {empId}");


                return Ok(user.URDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred." + ex.Message
                    );
            }
        }

        // PUT: api/User/UpdateStatus
        [Authorize(Roles = "Super Admin")]
        [HttpPut("UpdateStatus", Name = "SetUserActiveStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<UserDTO> SetUserActiveStatus(int userID, bool status)
        {
            if (userID <= 0)
            {
                return BadRequest("Data is invalid");
            }

            try
            {
                clsUser clsUser = clsUser.FindById(userID);
                if (clsUser == null)
                    return NotFound($"dose not exists user by id {userID}");

                bool Result = BuisnessLogic.clsUser.SetUserActiveStatus(userID, status);

                if(!Result)
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "internal server error");
                return Ok("Update Status successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred." + ex.Message
                    );
            }
        }
    }
}
