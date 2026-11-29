using HRMSystemFrontend.DTOs;
using HRMSystemFrontend.forms.Commons;
using HRMSystemFrontend.Settings;
using HRMSystemFrontend.UserControle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Net.Http.Json;
using HRMSystemFrontend.DTOs.Attendance;
using HRMSystemFrontend.forms.Attendances.UserControls;
using System.Windows.Forms.VisualStyles;
using Microsoft.VisualBasic;
using HRMSystemFrontend.DTOs.Commons;
using HRMSystemFrontend.forms.Commons.Filters;
using HRMSystemFrontend.forms.Commons.DefaultValues;
using HRMSystemFrontend.DTOs.Employee;

namespace HRMSystemFrontend.forms.Attendances
{
    public partial class frmAttendanceManagements : frmHeader
    {
        private Dictionary<string, int> employeesForAttendance;
        public frmAttendanceManagements(string title, string desc)
            : base(title, desc)
        {
            InitializeComponent();
        }

        private async void frmAttendanceManagements_Load(object sender, EventArgs e)
        {

            await LoadAttendanceStatistics();
            await LoadEmployeesForAttendance();
            await LoadTodayAttendanceRecords(
                new SearchDTO { PageNumber = DefaultValues.PageNumber, PageSize = DefaultValues.PageSize });

            FillFilterBy(Filters.Attendances);
        }

        private void FillFilterBy(string[] filters)
        {
            cbFilter.Items.Clear();
            foreach (var filter in filters)
            {
                cbFilter.Items.Add(filter);
            }
            if (cbFilter.Items.Count > 0)
                cbFilter.SelectedIndex = 0;
        }

        private void ColeringOfAbsentOrPersent(DataGridView dataGridView, string columnName, string presentValue, Color presentColor, Color absentColor)
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells[columnName].Value != null && row.Cells[columnName].Value.ToString() == presentValue)
                {
                    row.Cells[columnName].Style.BackColor = presentColor;
                }
                else
                {
                    row.Cells[columnName].Style.BackColor = absentColor;
                }
            }
        }

        private async Task LoadEmployeesForAttendance()
        {
            employeesForAttendance = new Dictionary<string, int>();
            try
            {
                string attendancesUrl = ConfigurationManager.AppSettings["AttendancesUrl"];
                string requestUrl = $"{attendancesUrl.Trim('/')}/EmpForAtt";
                var response = await Globle.httpClient.GetAsync(requestUrl);
                var employees = await response.Content.ReadFromJsonAsync<List<ActiveEmployeesDropdownDTO>>();
                if (employees != null)
                {
                    foreach (var employee in employees)
                    {
                        employeesForAttendance.Add(employee.Name, employee.EmployeeID);
                    }

                    await FillComboBoxEmployeesForAttendance(employeesForAttendance);
                }
            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Error" + ex.Message, Shared.enTypeIcon.Error);
            }
        }

        private async Task FillComboBoxEmployeesForAttendance(Dictionary<string, int> employees)
        {
            foreach (var employee in employees)
            {
                cbAttendanceForAttendance.Items.Add(employee.Key);
            }

            if (cbAttendanceForAttendance.Items.Count > 0)
                cbAttendanceForAttendance.SelectedIndex = 0;
        }

        private async Task LoadAttendanceStatistics()
        {
            try
            {
                string attendancesUrl = ConfigurationManager.AppSettings["AttendancesUrl"];

                string requestUrl = $"{attendancesUrl.Trim('/')}/Statistics";

                var response = await Globle.httpClient.GetAsync(requestUrl);

                var statistics = await response.Content.ReadFromJsonAsync<TodayAttendanceStatisticsDTO>();

                if (statistics != null)
                {
                    ctrlTodayAttendanceStatistices1.SetAttendanceStatistics("Total Employees", statistics.TotalEmployees, Properties.Resources.current_user);
                    ctrlTodayAttendanceStatistices2.SetAttendanceStatistics("Present Today", statistics.PresentToday, Properties.Resources.current_user);
                    ctrlTodayAttendanceStatistices3.SetAttendanceStatistics("Absent Today", statistics.AbsentToday, Properties.Resources.current_user);
                }
            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Error" + ex.Message, Shared.enTypeIcon.Error);
            }
        }

        private async Task LoadTodayAttendanceRecords(SearchDTO searchDTO)
        {
            try
            {
                string attendancesUrl = ConfigurationManager.AppSettings["AttendancesUrl"];
                string requestUrl = $"{attendancesUrl.Trim('/')}/Today?SearchBy={searchDTO.SearchBy}&SearchText={searchDTO.SearchText}&PageNumber={searchDTO.PageNumber}&PageSize={searchDTO.PageSize}";

                var response = await Globle.httpClient.GetAsync(requestUrl);
                var attendanceRecords = await response.Content.ReadFromJsonAsync<PagedResultDTO<TodayAttendanceRecords>>();

                if (attendanceRecords != null)
                {
                    ShowTodayAttendanceRecords(attendanceRecords.Data);
                    ShowTotalAttendanceRecords(attendanceRecords.TotalCount);

                    ShowDetailsPagination(
                       attendanceRecords.TotalPages,
                       attendanceRecords.PageNumber,
                       attendanceRecords.PageSize);
                }
            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Error" + ex.Message, Shared.enTypeIcon.Error);
            }

            ColeringOfAbsentOrPersent(dgvAttendances, "Status", "Present", Color.LightGreen, Color.LightCoral);

        }

        private void ShowDetailsPagination(int totalPages, int currentPage, int pageSize)
        {
            cbPages.Items.Clear();
            cbSizePages.Items.Clear();

            lblPageNumber.Text = currentPage.ToString();
            lblTotalPages.Text = totalPages.ToString();

            for (int i = 1; i <= totalPages; i++)
            {
                if (!cbPages.Items.Contains(i))
                {
                    cbPages.Items.Add(i);
                }
            }

            for (int i = 1; i <= DefaultValues.PageSize * 3; i++)
            {
                if (!cbSizePages.Items.Contains(i))
                {
                    cbSizePages.Items.Add(i);
                }
            }
        }

        private void ShowTodayAttendanceRecords(List<TodayAttendanceRecords> attendanceRecords)
        {
            dgvAttendances.DataSource = null;

            if (attendanceRecords == null || attendanceRecords.Count == 0)
            {
                //Msg.ShowDialog("No attendance records found.", Shared.enTypeIcon.Information);
                return;
            }
            dgvAttendances.DataSource = attendanceRecords;
        }

        private void ShowTotalAttendanceRecords(int count)
        {
            if (count == 0)
            {
                lblCount.Text = "Total Records: 0";
                return;
            }
            lblCount.Text = $"Total Records: {count}";
        }

        private void btnMakAttendance_Click(object sender, EventArgs e)
        {
            MarkAttendance(
                GetEmployeeID(),
                GetSelectedAttendanceType());
        }

        private int GetEmployeeID()
        {
            if (cbAttendanceForAttendance.SelectedItem != null)
            {
                string selectedEmployeeName = cbAttendanceForAttendance.SelectedItem.ToString();
                return employeesForAttendance.ContainsKey(selectedEmployeeName) ? employeesForAttendance[selectedEmployeeName] : -1;
            }
            return -1; // Return -1 or handle the case when no employee is selected
        }

        private string GetSelectedAttendanceType()
        {
            if (rbCheckIn.Checked)
                return "CheckIn";
            else if (rbCheckOut.Checked)
                return "CheckOut";
            else
                return string.Empty; // Return empty or handle the case when no attendance type is selected
        }

        private async void MarkAttendance(int employeeId, string attendanceType)
        {
            if (employeeId == -1 || string.IsNullOrEmpty(attendanceType))
            {
                Msg.ShowDialog("Please select an employee and attendance type.", Shared.enTypeIcon.Warring);
                return;
            }
            try
            {

                if (attendanceType == "CheckIn")
                {
                    CheckIn(employeeId);
                }
                else if (attendanceType == "CheckOut")
                {
                    if (await GetAttendanceIdByEmployeeId(employeeId) is int attendanceId && attendanceId != -1)
                    {
                        CheckOut(attendanceId);
                    }
                    else
                    {
                        Msg.ShowDialog("No check-in record found for this employee today.", Shared.enTypeIcon.Warring);
                    }
                }
                else
                {
                    Msg.ShowDialog("Invalid attendance type.", Shared.enTypeIcon.Error);
                    return;
                }

            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Exception: " + ex.Message, Shared.enTypeIcon.Error);
            }
        }

        private async void CheckIn(int employeeId)
        {
            try
            {
                string attendancesUrl = ConfigurationManager.AppSettings["AttendancesUrl"];
                string requestUrl = $"{attendancesUrl.TrimEnd('/')}/CheckIn?employeeId={employeeId}";
                var response = await Globle.httpClient.PostAsync(requestUrl, null);
                if (response.IsSuccessStatusCode)
                {
                    Msg.ShowDialog("Check-in successfully.", Shared.enTypeIcon.Success);
                    await LoadTodayAttendanceRecords(new SearchDTO 
                    { 
                        PageNumber = cbPages.Text == ""? DefaultValues.PageNumber: Convert.ToInt32(cbPages.Text),
                        PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text),
                    });
                    await LoadAttendanceStatistics();
                }
                else
                {
                    Msg.ShowDialog("Error occurred during check-in.", Shared.enTypeIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Exception: " + ex.Message, Shared.enTypeIcon.Error);
            }
        }

        private async void CheckOut(int attendanceId)
        {
            try
            {
                string attendancesUrl = ConfigurationManager.AppSettings["AttendancesUrl"];
                string requestUrl = $"{attendancesUrl.TrimEnd('/')}/CheckOut?attendanceId={attendanceId}";
                var response = await Globle.httpClient.PostAsync(requestUrl, null);
                if (response.IsSuccessStatusCode)
                {
                    Msg.ShowDialog("Check-out successfully.", Shared.enTypeIcon.Success);
                    await LoadTodayAttendanceRecords(new SearchDTO
                    {
                        PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                        PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text),
                    });
                    await LoadAttendanceStatistics();
                }
                else
                {
                    Msg.ShowDialog("Error occurred during check-out.", Shared.enTypeIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Exception: " + ex.Message, Shared.enTypeIcon.Error);
            }
        }

        private async Task<int> GetAttendanceIdByEmployeeId(int employeeId)
        {
            int attendanceId = -1; // Default value if not found
            try
            {
                string attendancesUrl = ConfigurationManager.AppSettings["AttendancesUrl"];
                string requestUrl = $"{attendancesUrl.TrimEnd('/')}/EmployeeID/{employeeId}";
                var response = await Globle.httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    attendanceId = await response.Content.ReadFromJsonAsync<int>();
                    return attendanceId;
                }
                else
                {
                    Msg.ShowDialog("Error occurred while retrieving attendance ID.", Shared.enTypeIcon.Error);
                    return attendanceId; // Return -1 or handle the error case
                }
            }
            catch (Exception ex)
            {
                Msg.ShowDialog("Exception: " + ex.Message, Shared.enTypeIcon.Error);
                return attendanceId; // Return -1 or handle the exception case
            }

            return attendanceId; // Return -1 or handle the case when no attendance ID is found
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //txtSearch.Clear();

            txtSearch_TextChanged(sender, e);

        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await LoadTodayAttendanceRecords(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = lblPageNumber.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(lblPageNumber.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            int PageNumber = Convert.ToInt32(lblPageNumber.Text);

            if (PageNumber >= Convert.ToInt32(lblTotalPages.Text))
            {
                Msg.Show("You are on the last page.", Shared.enTypeIcon.Information);
                return;
            }

            PageNumber++;

            lblPageNumber.Text = PageNumber.ToString();

            await LoadTodayAttendanceRecords(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = PageNumber,
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void btnPrevious_Click(object sender, EventArgs e)
        {
            int PageNumber = Convert.ToInt32(lblPageNumber.Text);

            if (PageNumber <= 1)
            {
                Msg.Show("You are on the first page.", Shared.enTypeIcon.Information);
                return;
            }

            PageNumber--;

            await LoadTodayAttendanceRecords(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = PageNumber,
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadTodayAttendanceRecords(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbSizePages_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadTodayAttendanceRecords(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }
    }
}
