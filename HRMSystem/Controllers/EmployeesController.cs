
using BuisnessLogic;
using DataAccess.DTOs.Commons;
using DataAccess.DTOs.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMSystem.Controllers
{
    [Authorize]
    [Route("api/Employees")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

        // GET: api/Employees/All
        [Authorize(Roles = "Super Admin")]
        [HttpGet("Search", Name = "GetAllEmployees")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<IEnumerable<PagedResultDTO<EmployeeDTO>>> GetAllEmployees([FromQuery]SearchDTO search)
        {
            if (search.PageNumber <= 0 || search.PageSize <= 0)
                return BadRequest("Invalied pageNumber or pagePerNumber");
            try
            {
                PagedResultDTO<EmployeeDTO> employees = Employee.GetAllEmployees(search);

                return Ok(employees);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred."
                );
            }
        }

        // POST: api/Employees/AddNew
        [Authorize(Roles = "Super Admin")]
        [HttpPost("AddNew", Name = "AddNewEmployee")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<EmployeeDTO> AddNewEmployee(EmployeeDTO newEmployee)
        {
            if (string.IsNullOrWhiteSpace(newEmployee.EmployeeCode) ||
                string.IsNullOrWhiteSpace(newEmployee.FullName) ||
                newEmployee.DepartmentID <= 0)
            {
                return BadRequest("Invalid employee data.");
            }

            try
            {
                Employee employee = new Employee(newEmployee);

                if (!employee.Save())
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Failed to add employee."
                    );
                }

                newEmployee.EmployeeID = employee.EmployeeID;

                return CreatedAtRoute(
                    "FindEmployeeById",
                    new { id = newEmployee.EmployeeID },
                    newEmployee
                );
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred."
                );
            }
        }

        // PUT: api/Employees/Update?employeeId=1
        [Authorize(Roles = "Super Admin")]
        [HttpPut("Update", Name = "UpdateEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<EmployeeDTO> UpdateEmployee(
            int employeeId,
            EmployeeDTO updateEmployee)
        {
            if (employeeId <= 0 ||
                updateEmployee == null ||
                string.IsNullOrWhiteSpace(updateEmployee.EmployeeCode) ||
                string.IsNullOrWhiteSpace(updateEmployee.FullName) ||
                updateEmployee.DepartmentID <= 0)
            {
                return BadRequest("Invalid employee data.");
            }

            try
            {
                Employee employee = Employee.Find(employeeId);

                if (employee == null)
                {
                    return NotFound(
                        $"Employee with ID {employeeId} was not found."
                    );
                }

                employee.EmployeeCode = updateEmployee.EmployeeCode;
                employee.FullName = updateEmployee.FullName;
                employee.Phone = updateEmployee.Phone;
                employee.DepartmentID = updateEmployee.DepartmentID;
                employee.JobTitle = updateEmployee.JobTitle;

                if (!employee.Save())
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Failed to update employee."
                    );
                }

                return Ok(employee.EDTO);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred."
                );
            }
        }

        // GET: api/Employees/ById/1
        [Authorize(Roles = "Employee")]
        [HttpGet("ById/{id}", Name = "FindEmployeeById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EmployeeDTO>> FindById(int id,
            // IAuthorizationService is injected directly into the action.
            // It allows the controller to ask the authorization system
            // whether the current user is allowed to access a specific resource.
            [FromServices] IAuthorizationService authorizationService)
        {
            if (id <= 0)
            {
                return BadRequest($"The ID {id} is not valid.");
            }

            try
            {


                var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                "EmployeeOwnerOrAdmin");

                //_logger.LogWarning("login attempt failed for email: {authResult}", authResult.Succeeded);

                if (!authResult.Succeeded)
                    return Forbid(); // 403

                Employee employee = Employee.Find(id);

                if (employee == null)
                {
                    return NotFound(
                        $"Employee with ID {id} was not found."
                    );
                }

                return Ok(employee.EDTO);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred."
                );
            }
        }

        // PUT: api/Employees/1/Status?isActive=false
        [Authorize(Roles = "Super Admin")]
        [HttpPut("{id:int}/Status", Name = "SetEmployeeActiveStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<string> SetActiveStatus(
            int id,
            bool isActive)
        {
            if (id <= 0)
            {
                return BadRequest($"The ID {id} is not valid.");
            }

            try
            {
                Employee employee = Employee.Find(id);

                if (employee == null)
                {
                    return NotFound(
                        $"Employee with ID {id} was not found."
                    );
                }

                if (employee.IsActive == isActive)
                {
                    return Ok(
                        isActive
                            ? "Employee is already active."
                            : "Employee is already deactivated."
                    );
                }

                bool isSuccess =
                    Employee.SetEmployeeActiveStatus(id, isActive);

                if (!isSuccess)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Failed to change employee status."
                    );
                }

                return Ok(
                    isActive
                        ? "Employee activated successfully."
                        : "Employee deactivated successfully."
                );
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred."
                );
            }
        }

        // DELETE: api/Employees/Delete/1
        [Authorize(Roles = "Super Admin")]
        [HttpDelete("Delete/{employeeId}", Name = "DeleteEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult DeleteEmployee(int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }

            try
            {
                bool isDeleted = Employee.DeleteEmployee(employeeId);

                if (!isDeleted)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Failed to delete employee."
                    );
                }

                return Ok("Employee deleted successfully.");
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred."
                );
            }
        }


        // GET: api/Attendance/Employees
        [Authorize(Roles = "Super Admin")]
        [HttpGet("Active", Name = "GetActiveEmployees")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<ActiveEmployeesDropdownDTO>> GetActiveEmployees()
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
    }
}
