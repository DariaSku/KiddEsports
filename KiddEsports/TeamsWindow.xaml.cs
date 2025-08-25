using DataManagement.Models;
using DataManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KiddEsports
{
    /// <summary>
    /// Interaction logic for TeamsWindow.xaml
    /// </summary>
    public partial class TeamsWindow : UserControl
    {
        DataAccess data = new DataAccess();
        List<Team> teamList = new List<Team>();
        Team teamDetails = new Team();
        bool isNewEntry = true;


        public TeamsWindow()
        {
            InitializeComponent();
            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            teamList = data.GetAllTeams();
            dgvTeams.ItemsSource = teamList;
            dgvTeams.Items.Refresh();
        }

        private void ResetForm()
        {
            txtId.Text = string.Empty;
            txtTeamName.Text = string.Empty;
            txtPrimaryContact.Text = string.Empty;
            txtContactPhone.Text = string.Empty;
            txtContactEmail.Text = string.Empty;
            txtPoints.Text = "0";
            isNewEntry = true;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CheckTeamForm() == false)
            {
                MessageBox.Show("Both form fields must be filled before saving.");
                return;
            }

            teamDetails.TeamName = txtTeamName.Text;
            teamDetails.PrimaryContact = txtPrimaryContact.Text;
            teamDetails.ContactPhone = txtContactPhone.Text;
            teamDetails.ContactEmail = txtContactEmail.Text;
            teamDetails.Points = int.Parse(txtPoints.Text);

            if (isNewEntry == true)
            {
                data.SaveTeam(teamDetails);
            }
            else
            {
                teamDetails.Id = int.Parse(txtId.Text);
                data.UpdateTeam(teamDetails);
            }
            RefreshDataGrid();
            ResetForm();
            MessageBox.Show("Details Saved");
        }
        private void dgvTeams_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = dgvTeams.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            txtId.Text = teamList[index].Id.ToString();
            txtTeamName.Text = teamList[index].TeamName;
            txtPrimaryContact.Text = teamList[index].PrimaryContact;
            txtContactPhone.Text = teamList[index].ContactPhone;
            txtContactEmail.Text = teamList[index].ContactEmail;
            txtPoints.Text = teamList[index].Points.ToString();

            isNewEntry = false;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgvTeams.SelectedIndex < 0)
            {
                return;
            }

            MessageBoxResult choice = MessageBox.Show("Delete this Entry?", "Delete Confirmation", MessageBoxButton.YesNo);
            if (choice == MessageBoxResult.Yes)
            {
                int id = teamList[dgvTeams.SelectedIndex].Id;
                data.DeleteTeam(id);

                ResetForm();
                RefreshDataGrid();
                MessageBox.Show("Record Deleted!");
            }
        }
        private bool CheckTeamForm()
        {
            if (string.IsNullOrWhiteSpace(txtTeamName.Text))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPrimaryContact.Text))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContactPhone.Text))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContactEmail.Text))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPoints.Text))
            {
                return false;
            }
            // Проверка на числовое значение поля Points
            if (!int.TryParse(txtPoints.Text, out _))
            {
                MessageBox.Show("Please enter a valid number for Points.");
                return false;
            }

            return true;
        }
    }
}
