using HRMSystemFrontend.Settings;
using HRMSystemFrontend.Shared;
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
using HRMSystemFrontend.forms.Commons;
using HRMSystemFrontend.DTOs.Department;
using HRMSystemFrontend.DTOs.Employee;
using HRMSystemFrontend.DTOs.User;

namespace HRMSystemFrontend.forms.Employees
{
    public partial class frmAddEditEmployee : Form
    {
        private int EmployeeID = -1;

        private List<SimpleDepartmentDTO> simpleDepartmentDTOs;
        public delegate void EmployeeSavedEventHandler(object sender, EventArgs e);
        public event EmployeeSavedEventHandler EmployeeSaved;

        public frmAddEditEmployee()
        {
            InitializeComponent();
        }

        public frmAddEditEmployee(int employeeId)
        {
            InitializeComponent();
            EmployeeID = employeeId;
        }

        private EmployeeDTO Employee
        {
            
            get
            {
                return new EmployeeDTO
                {   
                    FullName = txtFullName.Text,
                    EmployeeCode = txtEmpCode.Text,
                    Phone = txtPhone.Text,
                    JobTitle = txtJobTitle.Text,
                    DepartmentID = Convert.ToInt32(simpleDepartmentDTOs.FirstOrDefault(ob => ob.DepartmentName == cbDepartment.Text).DepartmentID),
                };
            }

            set
            {
                txtFullName.Text = value.FullName;
                txtEmpCode.Text = value.EmployeeCode;
                txtPhone.Text = value.Phone;
                txtJobTitle.Text = value.JobTitle;
                var department = simpleDepartmentDTOs.FirstOrDefault(d => d.DepartmentID == value.DepartmentID);
                if (department != null)
                {
                    cbDepartment.SelectedItem = department.DepartmentName;
                }
            }
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (EmployeeID == -1)
            {
                // mode is Add
                bool isSaved = await AddNewEmployee(Employee);
                

                if(isSaved)
                    EmployeeSaved?.Invoke(Employee, EventArgs.Empty);
            }
            else
            {
                // mode is Edit
                bool isUpdated = await UpdateEmployee(EmployeeID, Employee);
                if (isUpdated)
                    EmployeeSaved?.Invoke(Employee, EventArgs.Empty);
            }
        }

        private void FillComboBoxDepartments(List<SimpleDepartmentDTO> simpleDepartments)
        {
            this.simpleDepartmentDTOs = simpleDepartments;
            foreach (var department in simpleDepartments)
            {
                cbDepartment.Items.Add(department.DepartmentName);
            }
        }

        private async Task GetAllActiveDepartments(bool status)
        {
            try
            {
                string departmentsUrl = ConfigurationManager.AppSettings["DepartmentsUrl"];

                string requestUrl = $"{departmentsUrl.Trim('/')}/All/{status}";

                var response = await Globle.httpClient.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    simpleDepartmentDTOs = await response.Content
                        .ReadFromJsonAsync<List<SimpleDepartmentDTO>>();

                    if (simpleDepartmentDTOs == null || simpleDepartmentDTOs.Count == 0)
                    {
                        Msg.Show("No departments found.");
                        return;
                    }

                    FillComboBoxDepartments(simpleDepartmentDTOs);
                }
                else
                {
                    Msg.Show($"Failed to get departments. Status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Exception: " + ex.Message);
            }
        }

        public async Task<bool> AddNewEmployee(EmployeeDTO newEmployee)
        {
            try
            {
                string employeesUrl = ConfigurationManager.AppSettings["EmployeesUrl"];

                string requestUrl = $"{employeesUrl.Trim('/')}/AddNew";

                var response = await Globle.httpClient.PostAsJsonAsync(requestUrl, newEmployee);

                if (response.IsSuccessStatusCode)
                {
                    var employee = response.Content.ReadFromJsonAsync<EmployeeDTO>();

                    if (employee != null)
                    {
                        Msg.Show("Added new employee successfully!");

                        return true;
                    }


                }
                
                   
                Msg.Show("Exception " + response.Content);
                    
                return false;
                
            }
            catch (Exception ex)
            {
                Msg.Show("Exception " + ex.Message);
                return false;
            }
        }

        private async Task<bool> UpdateEmployee(int employeeId, EmployeeDTO updatedEmployee)
        {
            try
            {
                string employeesUrl = ConfigurationManager.AppSettings["EmployeesUrl"];
                string requestUrl = $"{employeesUrl.Trim('/')}/Update?employeeId={employeeId}";
                var response = await Globle.httpClient.PutAsJsonAsync(requestUrl, updatedEmployee);
                if (response.IsSuccessStatusCode)
                {
                    var employee = response.Content.ReadFromJsonAsync<EmployeeDTO>();
                    if (employee != null)
                    {
                        Msg.Show("Updated employee successfully!");
                        return true;
                    }
                }
                Msg.Show("Failed to update employee.");
                return false;
            }
            catch (Exception ex)
            {
                Msg.Show("Exception: " + ex.Message);
                return false;
            }
        }

        private async void frmAddEditEmployee_Load(object sender, EventArgs e)
        {
            await GetAllActiveDepartments(true);

            if(EmployeeID != -1)
            {
                await LoadEmployeeData(EmployeeID);
            }
        }

        private async Task LoadEmployeeData(int employeeId)
        {
            try
            {
                string employeesUrl = ConfigurationManager.AppSettings["EmployeesUrl"];
                string requestUrl = $"{employeesUrl.Trim('/')}/ById/{employeeId}";
                var response = await Globle.httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    var employee = await response.Content.ReadFromJsonAsync<EmployeeDTO>();
                    if (employee != null)
                    {
                        Employee = employee;
                    }
                    else
                    {
                        Msg.Show("Employee not found.");
                    }
                }
                else
                {
                    Msg.Show($"Failed to get employee data. Status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Exception: " + ex.Message);
            }
        }

    }
}
