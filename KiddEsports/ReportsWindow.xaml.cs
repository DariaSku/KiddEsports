using DataManagement;
using DataManagement.Models;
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
    /// Interaction logic for ReportsWindow.xaml
    /// </summary>
    public partial class ReportsWindow : UserControl
    {
        DataAccess data = new DataAccess();

        List<Team> fullTeamsList;
        List<Team> displayTeamsList;

        List<Event> ullEventsList;
        List<Event> displayEventsList;

        List<ResultView> fullResultsList;
        List<ResultView> displayResultsList;

        bool isPageLoaded = false;
        public ReportsWindow()
        {
            InitializeComponent();
            isPageLoaded = true;
            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            if (isPageLoaded == false)
            {
                return;
            }

            if (readTeamDetailsByCompetitionPoints.IsChecked == true)
            {
                fullTeamsList = data.GetAllTeams();
                displayTeamsList = fullTeamsList.OrderBy(team => team.Points).ToList();
                dgvReport.ItemsSource = displayTeamsList;
                dgvReport.Items.Refresh();
            }
            if (readTeamResultsByEvents.IsChecked == true)
            {
                fullResultsList = data.GetAllResults();
                displayResultsList = fullResultsList.OrderBy(result => result.Event).ToList();
                dgvReport.ItemsSource = displayResultsList;
                dgvReport.Items.Refresh();
            }
            if (readTeamResultsByTeam.IsChecked == true)
            {
                fullResultsList = data.GetAllResults();
                displayResultsList = fullResultsList.OrderBy(result => result.Team).ToList();
                dgvReport.ItemsSource = displayResultsList;
                dgvReport.Items.Refresh();
            }

            txtSearch.Text = string.Empty;
        }

        private void readTeamDetailsByCompetitionPoints_Checked(object sender, RoutedEventArgs e)
        {
            RefreshDataGrid();
        }

        private void readTeamResultsByEvents_Checked(object sender, RoutedEventArgs e)
        {
            RefreshDataGrid();
        }

        private void readTeamResultsByTeam_Checked(object sender, RoutedEventArgs e)
        {
            RefreshDataGrid();
        }

        private void ApplySearchFilter()
        {
            string searchTerm = txtSearch.Text.ToLower();

            if (readTeamDetailsByCompetitionPoints.IsChecked == true)
            {
                displayTeamsList = fullTeamsList.OrderBy(team => team.Points).ToList();
                displayTeamsList = displayTeamsList.Where(team => team.TeamName.ToLower().Contains(searchTerm) ||
                                                                  team.Points.ToString().Contains(searchTerm)).ToList();

                dgvReport.ItemsSource = displayTeamsList;
                dgvReport.Items.Refresh();

            }
            if (readTeamResultsByEvents.IsChecked == true)
            {
                displayResultsList = fullResultsList.OrderBy(result => result.Event).ToList();
                displayResultsList = displayResultsList.Where(result => result.Team.ToLower().Contains(searchTerm) ||
                                                                        result.Event.ToLower().Contains(searchTerm)).ToList();
                dgvReport.ItemsSource = displayResultsList;
                dgvReport.Items.Refresh();
            }
            if (readTeamResultsByTeam.IsChecked == true)
            {
                displayResultsList = fullResultsList.OrderBy(result => result.Team).ToList();
                displayResultsList = displayResultsList.Where(result => //result.Opposition.ToLower().Contains(searchTerm) ||
                                                                        result.Team.ToLower().Contains(searchTerm)).ToList();
                dgvReport.ItemsSource = displayResultsList;
                dgvReport.Items.Refresh();
            }
        }
        
        private void txtSearch_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            ApplySearchFilter();
        }

        private void btnExport_Click_1(object sender, RoutedEventArgs e)
        {
            //Create an instance of the file manager in our method
            CSVFileManager fileManager = new CSVFileManager();

            bool isSavedSuccessfully = false;
            
            if (readTeamDetailsByCompetitionPoints.IsChecked == true)
            {
                isSavedSuccessfully = fileManager.ProcessSaveFile<Team>(displayTeamsList);
            }
            else if (readTeamResultsByEvents.IsChecked == true || readTeamResultsByTeam.IsChecked == true)
            {
                //Call the procces save file method and pass it the components to
                //work for a list of display objects.
                isSavedSuccessfully = fileManager.ProcessSaveFile<ResultView>(displayResultsList);
            }
            //Print a message depending on the success/failure of the save process.
            if (isSavedSuccessfully == true)
            {
                MessageBox.Show("Exported Sucessfully!");
            }
            else
            {
                MessageBox.Show("Export Cancelled");
            }
        }
    }
}
