using BuisnessLogic;
using DataAccess.DTOs.Role;
using DataAccess.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMSystem.Controllers
{
    [Authorize]
    [Route("api/Roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        // GET: api/Roles/All
        [Authorize(Roles = "Super Admin")]
        [HttpGet("All", Name = "GetAllRoles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<RoleDTO>> GetAllUser()
        {

            try
            {

                List<RoleDTO> roles = Role.GetAllRoles();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // POST: api/Roles/AddNew
        [Authorize(Roles = "Super Admin")]
        [HttpPost("AddNew", Name = "AddNewRole")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<RoleDTO> AddNewRole(RoleDTO newRole)
        {
            if (newRole == null ||
               string.IsNullOrWhiteSpace(newRole.RoleName))
            {
                return BadRequest("Data is invalid");
            }
            try
            {

                Role role = new Role(newRole);

                if (!role.Save())
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "internal server error");

                newRole.RoleID = role.RoleID;

                return CreatedAtRoute("FindByRoleID", new { roleID = newRole.RoleID }, newRole);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."+ex.Message
                    );
            }
        }

        // PUT: api/Roles/Update
        [Authorize(Roles = "Super Admin")]
        [HttpPut("Update", Name = "UpdateRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<RoleDTO> UpdateRole(int roleID, RoleDTO updateRole)
        {
            if (roleID <= 0 ||
               updateRole == null ||
               string.IsNullOrWhiteSpace(updateRole.RoleName))
            {
                return BadRequest("Data is invalid");
            }
            try
            {

                Role? role = Role.FindByRoleID(roleID);

               role.RoleName = updateRole.RoleName;
               role.Description = updateRole.Description;

                if (!role.Save())
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "internal server error");

                return Ok(role.RDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // GET: api/Roles/Find/1
        [Authorize(Roles = "Super Admin")]
        [HttpGet("Find/{roleID}", Name = "FindByRoleID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<UserDTO> FindByRoleID(int roleID)
        {
            if (roleID <= 0)
            {
                return BadRequest("Data is invalid");
            }

            try
            {
                Role? role = Role.FindByRoleID(roleID);
                if (role == null)
                    return NotFound($"dose not exists role by id {roleID}");


                return Ok(role.RDTO);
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
