using HRMSystemFrontend.DTOs.Department;
using HRMSystemFrontend.DTOs.Employee;
using HRMSystemFrontend.DTOs.Role;
using HRMSystemFrontend.DTOs.User;
using HRMSystemFrontend.forms.Commons;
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
namespace HRMSystemFrontend.forms.Users
{
    public partial class frmAddEditUser : Form
    {
        private int EmpID = -1;
        private List<ActiveEmployeesDropdownDTO> employees;
        private List<RoleDTO> roles;
        public delegate void UserSavedEventHandler(object sender, EventArgs e);
        public event UserSavedEventHandler UserSaved;

        public frmAddEditUser(int userID = 0)
        {
            InitializeComponent();
            EmpID = userID;
        }

        public UserDTO User
        {
            get
            {
                return new UserDTO
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                    EmployeeID = Convert.ToInt32(employees.FirstOrDefault(ob => ob.Name == cbEmployees.Text).EmployeeID),
                    RoleID = Convert.ToInt32(roles.FirstOrDefault(ob => ob.RoleName == cbRoles.Text).RoleID),
                    IsActive = true
                };
            }
        }

        private void SetUserData(UserWithRoleDTO userWithRoleDTO)
        {
           
                txtPassword.Enabled = false;
                cbEmployees.Enabled = false;

                txtUsername.Text = userWithRoleDTO.Username;

                var role = roles.FirstOrDefault(obj => obj.RoleID == userWithRoleDTO.RoleID);
                if (role != null)
                {
                    cbRoles.SelectedItem = role.RoleName;
                }

                if (userWithRoleDTO.UserIsActive)
                    rdActive.Checked = true;
                else
                    rdUnActive.Checked = true;

            
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (EmpID == -1)
            {
                // mode added
                bool isAdded = await AddNewUser(User);
                if (isAdded)
                {
                    UserSaved?.Invoke(User, EventArgs.Empty);
                }
            }
            else
            {
                //mode edit
                //bool isEdit = await UpdateUser(EmpID, User);
                //if (isEdit)
                //{
                //    UserSaved?.Invoke(User, EventArgs.Empty);
                //}
            }
        }

        private async Task<bool> UpdateUser(int employeeId, UserDTO updatedEmployee)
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


        private void FillComboBoxRoles(List<RoleDTO> roles)
        {
            this.roles = roles;
            foreach (var role in roles)
            {
                cbRoles.Items.Add(role.RoleName);
            }
        }

        private async Task GetAllRoles()
        {
            try
            {    
                string rolesUrl = ConfigurationManager.AppSettings["RolesUrl"];

                string requestUrl = $"{rolesUrl.Trim('/')}/All";

                var response = await Globle.httpClient.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    roles = await response.Content
                        .ReadFromJsonAsync<List<RoleDTO>>();

                    if (roles == null || roles.Count == 0)
                    {
                        Msg.Show("No roles found.");
                        return;
                    }

                    FillComboBoxRoles(roles);
                }
                else
                {
                    Msg.Show($"Failed to get roles. Status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Exception: " + ex.Message);
            }
        }

        private void FillComboBoxEmployees(List<ActiveEmployeesDropdownDTO> employees)
        {
            this.employees = employees;
            foreach (var employee in employees)
            {
                cbEmployees.Items.Add(employee.Name);
            }
        }

        private async Task GetAllEmployees()
        {
            try
            {
                string employeesUrl = ConfigurationManager.AppSettings["EmployeesUrl"];

                string requestUrl = $"{employeesUrl.Trim('/')}/Active";

                var response = await Globle.httpClient.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    employees = await response.Content
                        .ReadFromJsonAsync<List<ActiveEmployeesDropdownDTO>>();

                    if (employees == null || employees.Count == 0)
                    {
                        Msg.Show("No employees found.");
                        return;
                    }

                    FillComboBoxEmployees(employees);
                }
                else
                {
                    Msg.Show($"Failed to get employees. Status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Exception: " + ex.Message);
            }
        }

        public async Task<bool> AddNewUser(UserDTO user)
        {
            try
            {
                string usersUrl = ConfigurationManager.AppSettings["UsersUrl"];

                string requestUrl = $"{usersUrl.Trim('/')}/AddNew";
                
                var response = await Globle.httpClient.PostAsJsonAsync(requestUrl, user);

                if (response.IsSuccessStatusCode)
                {
                    var addedUser = await response.Content.ReadFromJsonAsync<UserDTO>();

                    if (addedUser != null)
                    {
                        Msg.Show("Added new user successfully!");
                        return true;
                    }
                }

                Msg.Show("Error Occurred", Shared.enTypeIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                Msg.Show("Exception " + ex.Message, Shared.enTypeIcon.Error);
                return false;
            }
        }

        private async void frmAddEditUser_Load(object sender, EventArgs e)
        { 
            await GetAllEmployees();
            await GetAllRoles();

            if(EmpID != -1)
            {
                // mode edit
               await LoadUserData(EmpID);
            }
        }

        private async Task LoadUserData(int empId)
        {
            try
            {
                string userUrl = ConfigurationManager.AppSettings["UsersUrl"];
                string requestUrl = $"{userUrl.Trim('/')}/ByEmpID/{empId}";
                var response = await Globle.httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    var user = await response.Content.ReadFromJsonAsync<UserWithRoleDTO>();
                    if (user != null)
                    {
                        SetUserData(user);
                    }
                    else
                    {
                        Msg.Show("User not found.");
                    }
                }
                else
                {
                    Msg.Show($"Failed to get User data. Status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Exception: " + ex.Message);
            }
        }

    }
}
