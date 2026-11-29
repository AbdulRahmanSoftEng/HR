using HRMSystemFrontend.DTOs.Commons;
using HRMSystemFrontend.DTOs.Department;
using HRMSystemFrontend.forms.Commons;
using HRMSystemFrontend.forms.Commons.DefaultValues;
using HRMSystemFrontend.forms.Commons.Filters;
using HRMSystemFrontend.Settings;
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
namespace HRMSystemFrontend.forms.Departments
{
    public partial class frmDepartmentManagements : Commons.frmHeader
    {
        public frmDepartmentManagements(string title, string description)
            : base(title, description)
        {
            InitializeComponent();
        }

        private async Task LoadData()
        {
            await GetAllDepartments(new SearchDTO
            {
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text),
            });
        }
        private async void Refrash(object sender, EventArgs e)
        {
            LoadData();
        }
        private async void frmDepartmentManagements_Load(object sender, EventArgs e)
        {
            await LoadData();

            FillFilterBy(Filters.Departments);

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

        private async Task GetAllDepartments(SearchDTO searchDTO)
        {
            try
            {
                string baseUrl = ConfigurationManager.AppSettings["Url"];
                string departmentsUrl = ConfigurationManager.AppSettings["DepartmentsUrl"];
                string requestUrl = $"{departmentsUrl.Trim('/')}/All?SearchBy={searchDTO.SearchBy}&SearchText={searchDTO.SearchText}&PageNumber={searchDTO.PageNumber}&PageSize={searchDTO.PageSize}";

                var response = await Globle.httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    var departments = await response.Content.ReadFromJsonAsync<PagedResultDTO<DepartmentDTO>>();
                    ShowAllDepartments(departments.Data);
                    ShowCount(departments.TotalCount);

                    ShowDetailsPagination(
                      departments.TotalPages,
                      departments.PageNumber,
                      departments.PageSize);
                }
                else
                {
                    Msg.Show("Error Occurred while fetching departments.");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Exception " + ex.Message);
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

        private int GetSelectedDepartmentId()
        {
            if (dgvDepartements.SelectedCells.Count > 0)
            {
                return (int)dgvDepartements.CurrentRow.Cells[0].Value;
            }
            else
            {
                Msg.ShowDialog("Please select a department.", Shared.enTypeIcon.Information);
                return -1; // Return -1 to indicate no selection
            }
        }

        private void ShowAllDepartments(List<DepartmentDTO> departments)
        {
            dgvDepartements.DataSource = null;

            if (departments == null || departments.Count == 0)
            {
                //Msg.Show("No departments found.", Shared.enTypeIcon.Information);
                return;
            }
            dgvDepartements.DataSource = departments;
        }

        private void ShowCount(int count)
        {
            lblCount.Text = $"Total Departments: {count}";
        }

        private void btnAddNewDepartment_Click(object sender, EventArgs e)
        {
            frmAddEditDep frmAddEditDep = new frmAddEditDep();
            frmAddEditDep.Dep_Saved += Refrash;
            frmAddEditDep.ShowDialog();
        }

        private void updateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int departmentId = GetSelectedDepartmentId();
            if (departmentId != -1)
            {
                frmAddEditDep frmAddEditDep = new frmAddEditDep(departmentId);
                frmAddEditDep.Dep_Saved += Refrash;
                frmAddEditDep.ShowDialog();
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch_TextChanged(sender, e);

        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await GetAllDepartments(new SearchDTO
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

            await GetAllDepartments(new SearchDTO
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

            await GetAllDepartments(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = PageNumber,
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            await GetAllDepartments(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbSizePages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPages.Items.Count > 0) cbPages.SelectedIndex = 0;
            await GetAllDepartments(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }
    }
}
