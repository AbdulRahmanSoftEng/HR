using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMSystemFrontend.DTOs.Department
{
    public class DepartmentDTO
    {
        
        public int? DepartmentID { get; set; }

        public string DepartmentName { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
