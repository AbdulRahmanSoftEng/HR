using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMSystemFrontend.forms.Commons.Filters
{
    public class Filters
    {
        public static string[] Employees = { "All", "EmployeeID", "EmployeeCode", "FullName", "Phone", "DepartmentID", "JobTitle" };

        public static string[] Attendances = { "All", "EmployeeID", "FullName", "DepartmentName", "Status"};
        public static string[] Departments = { "All", "DepartmentID", "DepartmentName", "Description", "Status"};
        public static string[] Users = { "All", "Username", "FullName", "EmployeeCode", "RoleName", "IsActive", "EmployeeIsActive" };
    }
}
