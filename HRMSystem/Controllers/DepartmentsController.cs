using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BuisnessLogic;
using Microsoft.AspNetCore.Http.HttpResults;
using DataAccess.DTOs.Department;
using DataAccess.DTOs.Commons;
using Microsoft.AspNetCore.Authorization;
namespace HRMSystem.Controllers
{
    //[Route("api/[controller]")]
    [Authorize]
    [Route("api/Departements")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        // GET: api/Departements/All
        [Authorize(Roles = "Super Admin")]
        [HttpGet("All", Name = "GetAllDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<PagedResultDTO<DepartmentDTO>> GetAllDepartment([FromQuery] SearchDTO search)
        {
            if (search.PageNumber <= 0 || search.PageSize <= 0)
                return BadRequest("Invalied pageNumber or pagePerNumber");
            try
            {
                PagedResultDTO<DepartmentDTO> departments = Department.GetAllDepartments(search);
                return Ok(departments);
            }catch(Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // GET: api/Departements/All/1 ?? 1 = Active or 0 = unactive
        [Authorize(Roles = "Super Admin")]
        [HttpGet("All/{status}", Name = "GetAllDepartmentByStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<SimpleDepartmentDTO>> GetAllDepartmentByStatus(bool status)
        {
            try
            {
                List<SimpleDepartmentDTO> departments = Department.GetAllDepartmentsByStatus(status);
                return Ok(departments);
            }catch(Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // POST: api/Departements/AddNew
        [Authorize(Roles = "Super Admin")]
        [HttpPost("AddNew", Name = "AddNewDepartment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<DepartmentDTO> AddNewDepartment(DepartmentDTO newDepartment)
        {
            if (newDepartment == null ||
                string.IsNullOrWhiteSpace(newDepartment.DepartmentName))
            {
                return BadRequest("ERROR: nvalid data of department");
            }

            try
            {
                
                Department departmentInserted = new Department(newDepartment);
                if (!departmentInserted.Save())
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Failed to add department");
                }

                newDepartment.DepartmentID = departmentInserted.DepartmentID;

                return CreatedAtRoute(
                       "FindDepartmentById",
                       new { id = newDepartment.DepartmentID },
                       newDepartment
                   );

            }
            catch(Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError, 
                    "An unexpected error occurred."+ex.Message
                    );
            }
        }

        // PUT: api/Departements/Update
        [Authorize(Roles = "Super Admin")]
        [HttpPut("Update", Name = "UpdateDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<DepartmentDTO> UpdateDepartment(int departmentId, DepartmentDTO updateDepartment)
        {
            if (departmentId <= 0 ||
                updateDepartment == null ||
                string.IsNullOrWhiteSpace(updateDepartment.DepartmentName))
            {
                return BadRequest("ERROR: nvalid data of department");
            }

            try
            {

                Department? department = Department.Find(departmentId);

                if (department == null)
                    return NotFound("ERROR: Department dose not exists!!.");

                department.DepartmentName = updateDepartment.DepartmentName;
                department.Description = updateDepartment.Description;
                department.IsActive = updateDepartment.IsActive;


                if (!department.Save())
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "Failed to update department."
                        );

                return Ok(department.DDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // GET: api/Departements/ById
        [Authorize(Roles = "Super Admin")]
        [HttpGet("ById/{id}", Name = "FindDepartmentById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<DepartmentDTO> FindById(int id)
        {
            if (id <= 0)
                return BadRequest($"The value {id} is not valid");

            try
            {
               
                Department?  department = Department.Find(id);

                if (department == null)
                    return NotFound($"Department with ID {id} was not found");

                return Ok(department.DDTO);

            } catch (Exception ex) {

                // Log exception error
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
            }
        }

        // PUT: api/Departements/DeActivate
        [Authorize(Roles = "Super Admin")]
        [HttpPut("DeActivate", Name = "DeActivateDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<string> DeActivateDepartment(int id)
        {
            if (id <= 0)
                return BadRequest($"The ID {id} is not valid");

            try
            {
                Department? department = Department.Find(id);

                if (department == null)
                    return NotFound($"Department with ID {id} was not found.");

                if (!department.IsActive)
                    return Ok($"department Is already deActivated");

                bool isSuccess = Department.DeactivateDepartment(id);

                if (!isSuccess)
                    return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "Failed to deactivate department");
                else
                    return BadRequest($"Department deactviated successfully.");
            }catch(Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occoured."
                    );
            }
        }
    }
}
