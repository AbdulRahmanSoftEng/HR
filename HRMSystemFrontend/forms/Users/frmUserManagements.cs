using HRMSystemFrontend.DTOs.Commons;
using HRMSystemFrontend.DTOs.User;
using HRMSystemFrontend.forms.Commons;
using HRMSystemFrontend.forms.Commons.DefaultValues;
using HRMSystemFrontend.forms.Commons.Filters;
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
    public partial class frmUserManagements : Commons.frmHeader
    {
        public enModeCRUD Mode;
        private string Url = string.Empty;
        public frmUserManagements(string title, string description) :
            base(title, description)
        {
            InitializeComponent();
        }

        private async Task LoadData()
        {
            await GetAllUsers(new SearchDTO
            {
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text),
            });

        }
        private async void frmUserManagements_Load(object sender, EventArgs e)
        {
            await LoadData();

            FillFilterBy(Filters.Users);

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


        private async Task GetAllUsers(SearchDTO searchDTO)
        {
            try
            {
                string usersUrl = ConfigurationManager.AppSettings["UsersUrl"];

                string requestUrl = $"{usersUrl.Trim('/')}/All?SearchBy={searchDTO.SearchBy}&SearchText={searchDTO.SearchText}&PageNumber={searchDTO.PageNumber}&PageSize={searchDTO.PageSize}";

                var response = await Globle.httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    var users = await response.Content.ReadFromJsonAsync<PagedResultDTO<FullUserDTO>>();
                    ShowAllUsers(users.Data);
                    ShowCount(users.TotalCount);

                    ShowDetailsPagination(
                    users.TotalPages,
                    users.PageNumber,
                    users.PageSize);
                }
                else
                {
                    Msg.Show("Failed to retrieve users.", Shared.enTypeIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Msg.Show($"An error occurred: {ex.Message}", Shared.enTypeIcon.Error);
            }
        }



        private void ShowAllUsers(List<FullUserDTO> users)
        {
            dgvUsers.DataSource = null;
            if (users == null || users.Count == 0)
            {
                //Msg.Show("No users found.", Shared.enTypeIcon.Information);
                return;
            }
            dgvUsers.DataSource = users;
        }

        private void ShowCount(int count)
        {
            lblCount.Text = $"Total Users: {count}";
        }

        private void AddUser()
        {
            frmAddEditUser user = new frmAddEditUser();
            user.UserSaved += User_Saved;
            user.ShowDialog();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            AddUser();
        }

        public async void User_Saved(object s, EventArgs e)
        {
            await LoadData();
        }

        private int GetSelectedEmployeeId()
        {
            if (dgvUsers.SelectedCells.Count > 0)
            {
                return (int)dgvUsers.CurrentRow.Cells[0].Value;
            }
            else
            {
                Msg.ShowDialog("Please select an users.", enTypeIcon.Information);
                return -1; // Return -1 to indicate no selection
            }
        }
        private void updateInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser user = new frmAddEditUser(GetSelectedEmployeeId());
            user.UserSaved += User_Saved;
            user.ShowDialog();
        }

        private void addUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddUser();
        }

        private void showInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedCells.Count > 0)
            {
                int employeeId = (int)dgvUsers.CurrentRow.Cells[1].Value;
                frmShowUserInfo showInfoForm = new frmShowUserInfo();
                showInfoForm.ShowUserInfo(employeeId);
                showInfoForm.ShowDialog();

            }
            else
            {
                Msg.ShowDialog("قم بتحديد الموظف المراد تعديل بياناته", enTypeIcon.Information);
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

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch_TextChanged(sender, e);

        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await GetAllUsers(new SearchDTO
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

            await GetAllUsers(new SearchDTO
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

            await GetAllUsers(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = PageNumber,
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }

        private async void cbPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            await GetAllUsers(new SearchDTO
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
            await GetAllUsers(new SearchDTO
            {
                SearchBy = cbFilter.Text,
                SearchText = txtSearch.Text,
                PageNumber = cbPages.Text == "" ? DefaultValues.PageNumber : Convert.ToInt32(cbPages.Text),
                PageSize = cbSizePages.Text == "" ? DefaultValues.PageSize : Convert.ToInt32(cbSizePages.Text)
            });
        }
    }
}
