using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DataAccess.Data;
using DataAccess.DTOs.Attendance;
using DataAccess.DTOs.Commons;
using DataAccess.DTOs.Employee;

namespace BuisnessLogic
{
    public class Attendance
    {
        public AttendanceDTO ADTO
        {
            get
            {
                return new AttendanceDTO
                {
                    AttendanceID = this.AttendanceID,
                    EmployeeID = this.EmployeeID,
                    FullName = this.FullName,
                    AttendanceDate = this.AttendanceDate,
                    CheckIn = this.CheckInTime,
                    CheckOut = this.CheckOutTime,
                    Notes = this.Notes
               };
            }
        }

        public int AttendanceID { get; set; }
        public int EmployeeID { get; set; }
        public string FullName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public TimeSpan CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string? Notes { get; set; }

        public Attendance(AttendanceDTO ADTO)
        {
            AttendanceID = ADTO.AttendanceID;
            EmployeeID = ADTO.EmployeeID;
            FullName = ADTO.FullName;
            AttendanceDate = ADTO.AttendanceDate;
            CheckInTime = ADTO.CheckIn;
            CheckOutTime = ADTO.CheckOut;
            Notes = ADTO.Notes;
        }

        public static PagedResultDTO<AttendanceDTO> GetAllAttendance(SearchDTO search)
        {
            return AttendanceData.GetAllAttendance(search);
        }

        public static Attendance? Find(int attendanceID)
        {
            AttendanceDTO? ADTO =
                AttendanceData.GetAttendanceById(attendanceID);

            if (ADTO != null)
                return new Attendance(ADTO);

            return null;
        }

        public static TodayAttendanceStatisticsDTO GetTodayAttendanceStatistics()
        {
            return AttendanceData.GetTodayAttendanceStatistics();
        }

        public static List<ActiveEmployeesDropdownDTO> GetAllActiveEmployeesDropdown()
        {
            return AttendanceData.GetAllActiveEmployeesDropdown();
        }

        public static PagedResultDTO<TodayAttendanceRecords> GetTodayAttendanceRecords(SearchDTO search)
        {
            return AttendanceData.GetTodayAttendanceRecords(search);
        }

        public static int GetTodayAttendanceIDByEmpID(int EmployeeID)
        {
            return AttendanceData.GetTodayAttendanceIDByEmpID(EmployeeID);
        }

        public static List<AttendanceDTO> GetByEmployee(int employeeID)
        {
            return AttendanceData.GetAttendanceByEmployee(employeeID);
        }

        public static int CheckIn(int employeeID, string? notes = null)
        {
            return AttendanceData.CheckIn(employeeID, notes);
        }

        public static bool CheckOut(int attendanceID)
        {
            return AttendanceData.CheckOut(attendanceID);
        }
    }
}
