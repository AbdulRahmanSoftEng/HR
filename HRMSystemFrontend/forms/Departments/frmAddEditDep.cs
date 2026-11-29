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

namespace HRMSystemFrontend.forms.Departments
{
    public partial class frmAddEditDep : Form
    {
        private int DepID = -1;

        public delegate void DepartementSavedEventHandler(object sender, EventArgs e);
        public event DepartementSavedEventHandler Dep_Saved;

        public frmAddEditDep()
        {
            InitializeComponent();
        }

        public frmAddEditDep(int depId)
        {
            InitializeComponent();
            DepID = depId;
        }

        

        public DepartmentDTO Dep
        {
            
            get
            {
                return new DepartmentDTO
                {
                    DepartmentName = txtDepartmentName.Text,
                    Description = txtDesc.Text,
                    IsActive = GetStatus()
                };
            }

            set
            {
                txtDepartmentName.Text = value.DepartmentName;
                txtDesc.Text = value.Description;
                if (value.IsActive)
                {
                    rbActive.Checked = true;
                }
                else
                {
                    rbUnActive.Checked = true;
                }
            }
        }

        private bool GetStatus()
        {
            if (rbActive.Checked)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (DepID == -1)
            {
                bool isSaved = await AddNewDep(Dep);
                

                if(isSaved)
                    Dep_Saved?.Invoke(Dep, EventArgs.Empty);
            }
            else
            {
                // mode is Edit
                bool isUpdated = await UpdateDep(DepID, Dep);

                if(isUpdated)
                    Dep_Saved?.Invoke(Dep, EventArgs.Empty);
            }
        }

        private async Task<bool> UpdateDep(int depId, DepartmentDTO departmentDTO)
        {
            try
            {
                string departmentUrl = ConfigurationManager.AppSettings["DepartmentsUrl"];
                string requestUrl = $"{departmentUrl.Trim('/')}/Update?departmentId={depId}";
                var response = await Globle.httpClient.PutAsJsonAsync(requestUrl, Dep);
                if (response.IsSuccessStatusCode)
                {
                    var departmentUpdated = response.Content.ReadFromJsonAsync<EmployeeDTO>();
                    if (departmentUpdated != null)
                    {
                        Msg.Show("Updated department successfully!");
                        return true;
                    }
                }


                Msg.Show("Exception " + response.Content, enTypeIcon.Error);

                return false;

            }
            catch (Exception ex)
            {
                Msg.Show("Exception " + ex.Message, enTypeIcon.Error);
                return false;
            }
        }

        public async Task<bool> AddNewDep(DepartmentDTO departmentDTO)
        {
            try
            {
                string departmentUrl = ConfigurationManager.AppSettings["DepartmentsUrl"];

                string requestUrl = $"{departmentUrl.Trim('/')}/AddNew";

                var response = await Globle.httpClient.PostAsJsonAsync(requestUrl, Dep);

                if (response.IsSuccessStatusCode)
                {
                    var departmentSaved = response.Content.ReadFromJsonAsync<EmployeeDTO>();

                    if (departmentSaved != null)
                    {
                        Msg.Show("Added new department successfully!");

                        return true;
                    }


                }
                
                   
                Msg.Show("Exception " + response.Content, enTypeIcon.Error);
                    
                return false;
                
            }
            catch (Exception ex)
            {
                Msg.Show("Exception " + ex.Message, enTypeIcon.Error);
                return false;
            }
        }

        private async void frmAddEditDep_Load(object sender, EventArgs e)
        {
            await LoadDepartmentDetails();
        }

        private async Task LoadDepartmentDetails()
        {
            if (DepID != -1)
            {
                lblTitle.Text = "Edit Department";
                try
                {
                    string departmentUrl = ConfigurationManager.AppSettings["DepartmentsUrl"];
                    string requestUrl = $"{departmentUrl.Trim('/')}/ById/{DepID}";
                    var response = await Globle.httpClient.GetAsync(requestUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var department = await response.Content.ReadFromJsonAsync<DepartmentDTO>();
                        if (department != null)
                        {
                            this.Dep = department;
                        }
                    }
                    else
                    {
                        Msg.Show("Failed to retrieve department details.", enTypeIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Msg.Show($"An error occurred: {ex.Message}", enTypeIcon.Error);
                }
            }
        }


    }
}
