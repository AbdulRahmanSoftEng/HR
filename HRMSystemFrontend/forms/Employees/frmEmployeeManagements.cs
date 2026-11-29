using HRMSystemFrontend.DTOs.Commons;
using HRMSystemFrontend.DTOs.Employee;
using HRMSystemFrontend.forms.Commons;
using HRMSystemFrontend.forms.Commons.Filters;
using HRMSystemFrontend.forms.Commons.DefaultValues;
using HRMSystemFrontend.forms.Employees;
using HRMSystemFrontend.forms.Users;
using HRMSystemFrontend.Settings;
using HRMSystemFrontend.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HRMSystemFrontend.forms.Employees
{
    public partial class frmEmployeeManagements : Commons.frmHeader
    {
        public frmEmployeeManagements(string title, string description)
            : base(title, description)
        {
            InitializeComponent();
        }

        private int GetSelectedEmployeeId()
        {
            if (dgvEmployees.SelectedCells.Count > 0)
            {
                return (int)dgvEmployees.CurrentRow.Cells[0].Value;
            }
            else
            {
                Msg.ShowDialog("Please select an employee.", enTypeIcon.Information);
                return -1; // Return -1 to indicate no selection
            }
        }
        private void updateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int employeeId = GetSelectedEmployeeId();
            if (employeeId == -1)
            {
                return;
            }
            frmAddEditEmployee showInfoForm = new frmAddEditEmployee(employeeId);
            showInfoForm.EmployeeSaved += Employee_Saved; // Subscribe to the EmployeeSaved event
            showInfoForm.ShowDialog();

        }

        private void ShowAllEmployees(List<EmployeeDTO> employees)
        {
            if (employees == null || employees.Count == 0)
            {
                dgvEmployees.DataSource = null; // Clear the DataGridView
                //Msg.Show("No employees found.", Shared.enTypeIcon.Information);
                return;
            }
            dgvEmployees.DataSource = employees;
        }

        private void ShowCount(int count)
        {
            lblCount.Text = $"Total Employees: {count}";
        }

        private async Task GetAllEmployees(SearchDTO searchDTO)
        {
            try
            {
                string employeesUrl = ConfigurationManager.AppSettings["EmployeesUrl"];

                string requestUrl = $"{employeesUrl.Trim('/')}/Search?SearchBy={searchDTO.SearchBy}&SearchText={searchDTO.SearchText}&PageNumber={searchDTO.PageNumber}&PageSize={searchDTO.PageSize}";

                var response = await Globle.httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    var employees = await response.Content.ReadFromJsonAsync<PagedResultDTO<EmployeeDTO>>();
                    ShowAllEmployees(employees.Data);
                    ShowCount(employees.TotalCount);

                    ShowDetailsPagination(
                        employees.TotalPages,
                        employees.PageNumber,
                        employees.PageSize);
                }
                else
                {
                    Msg.Show("Failed to retrieve employees.", Shared.enTypeIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Msg.Show($"An error occurred: {ex.Message}", Shared.enTypeIcon.Error);
            }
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

        private async void Employee_Saved(object sender, EventArgs e)
        {
            // Refresh the employee list after a new employee is added
            await GetAllEmployees(new SearchDTO
            {
                PageNumber = lblPageNumber.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(lblPageNumber.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }
        private void AddEmployee()
        {
            frmAddEditEmployee employee = new frmAddEditEmployee();
            employee.EmployeeSaved += Employee_Saved;
            employee.ShowDialog();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            AddEmployee();
        }

        private async void frmEmployeeManagements_Load(object sender, EventArgs e)
        {
            await GetAllEmployees(new SearchDTO { PageNumber = DefaultValues.PageNumber, PageSize = DefaultValues.PageSize });

            FillFilterEmployees(Filters.Employees);
        }

        private void FillFilterEmployees(string[] filters)
        {
            cbFilter.Items.Clear();
            cbFilter.Items.AddRange(filters);
            cbFilter.SelectedIndex = 0; // Select the first filter by default
        }

        private async void showInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int employeeId = GetSelectedEmployeeId();
            if (employeeId == -1)
            {
                return;
            }

            frmShowEmployeeInfo showInfoForm = new frmShowEmployeeInfo();
            showInfoForm.ShowEmployeeInfo(employeeId);
            showInfoForm.ShowDialog();


        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await GetAllEmployees(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = lblPageNumber.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(lblPageNumber.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch_TextChanged(sender, e);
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

            await GetAllEmployees(new SearchDTO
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

            await GetAllEmployees(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = PageNumber,
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            await GetAllEmployees(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbSizePages_SelectedIndexChanged(object sender, EventArgs e)
        {
            await GetAllEmployees(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void deleteEmployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedEmployeeId = GetSelectedEmployeeId();

                var confirmResult = MessageBox.Show("Are you sure to delete this employee?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    string employeesUrl = ConfigurationManager.AppSettings["EmployeesUrl"];
                    string requestUrl = $"{employeesUrl.Trim('/')}/Delete/{selectedEmployeeId}";
                    var response = await Globle.httpClient.DeleteAsync(requestUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        Msg.Show("Employee deleted successfully.", Shared.enTypeIcon.Information);
                        await GetAllEmployees(new SearchDTO
                        {
                            SearchBy = cbFilter.Text,
                            SearchText = txtSearch.Text,
                            PageNumber = lblPageNumber.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(lblPageNumber.Text),
                            PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
                        });
                    }
                    else
                    {
                        Msg.Show("Failed to delete employee.", Shared.enTypeIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Msg.Show($"An error occurred: {ex.Message}", Shared.enTypeIcon.Error);
            }
        }

    }
}
