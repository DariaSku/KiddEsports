using DataManagement.Models;
using DataManagement;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using static KiddEsports.MainWindow;

namespace KiddEsports
{
    /// <summary>
    /// Interaction logic for ResultsWindow.xaml
    /// </summary>
    public partial class ResultsWindow : UserControl
    {
        DataAccess data = new DataAccess();
        List<Team> teamList = new List<Team>();
        List<GameView> gameList = new List<GameView>();
        List<Event> eventList = new List<Event>();
        List<ResultType> resultTypeList = new List<ResultType>();
        List<ResultView> resultsList = new List<ResultView>();

        Result resultDetails = new Result();
        bool isNewEntry = true;

        public ResultsWindow()
        {
            InitializeComponent();

            SetupTeamComboBox();
            SetupOppositionComboBox();
            SetupGameComboBox();
            SetupEventComboBox();
            SetupResultTypeComboBox();

            RefreshDataGrid();

            GlobalEvents.OnDataSaved += RefreshDataGrid;
        }
        private void SetupTeamComboBox()
        {
            //Get all the categories from the database
            teamList = data.GetAllTeams();
            //Assign the list to the combobox.
            cboTeam.ItemsSource = teamList;
            //Sets which property of the models get assigned to the combo box options.
            cboTeam.DisplayMemberPath = "TeamName";
            //Sets the field which is considered the value associated with each selection.
            //Normally this is the primary key value or some kind of other identifier.
            cboTeam.SelectedValuePath = "Id";
        }
        private void SetupOppositionComboBox()
        {
            //Get all the categories from the database
            teamList = data.GetAllTeams();
            //Assign the list to the combobox.
            cboOpposition.ItemsSource = teamList;
            //Sets which property of the models get assigned to the combo box options.
            cboOpposition.DisplayMemberPath = "TeamName";
            //Sets the field which is considered the value associated with each selection.
            //Normally this is the primary key value or some kind of other identifier.
            cboOpposition.SelectedValuePath = "Id";
        }
        private void SetupEventComboBox()
        {
            //Get all the categories from the database
            eventList = data.GetAllEvents();
            //Assign the list to the combobox.
            cboEvent.ItemsSource = eventList;
            //Sets which property of the models get assigned to the combo box options.
            cboEvent.DisplayMemberPath = "EventName";
            //Sets the field which is considered the value associated with each selection.
            //Normally this is the primary key value or some kind of other identifier.
            cboEvent.SelectedValuePath = "Id";
        }
        private void SetupGameComboBox()
        {
            //Get all the categories from the database
            gameList = data.GetAllGames();
            //Assign the list to the combobox.
            cboGame.ItemsSource = gameList;
            //Sets which property of the models get assigned to the combo box options.
            cboGame.DisplayMemberPath = "GameName";
            //Sets the field which is considered the value associated with each selection.
            //Normally this is the primary key value or some kind of other identifier.
            cboGame.SelectedValuePath = "Id";
        }
        private void SetupResultTypeComboBox()
        {
            //Get all the categories from the database
            resultTypeList = data.GetAllResultTypes();
            //Assign the list to the combobox.
            cboResult.ItemsSource = resultTypeList;
            //Sets which property of the models get assigned to the combo box options.
            cboResult.DisplayMemberPath = "ResultTypeName";
            //Sets the field which is considered the value associated with each selection.
            //Normally this is the primary key value or some kind of other identifier.
            cboResult.SelectedValuePath = "Id";
        }

        private void RefreshDataGrid()
        {
           resultsList = data.GetAllResults();
           dgvResults.ItemsSource = resultsList;
           dgvResults.Items.Refresh();
        }
        private void ResetForm()
        {
            txtId.Text = string.Empty;
            cboTeam.SelectedIndex = -1;
            cboOpposition.SelectedIndex = -1;
            cboGame.SelectedIndex = -1;
            cboEvent.SelectedIndex = -1;
            cboResult.SelectedIndex = -1;

            isNewEntry = true;
        }

        private void dgvResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = dgvResults.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            resultDetails = data.GetResultById(resultsList[index].Id);

            txtId.Text = resultDetails.Id.ToString();
            cboTeam.SelectedValue = resultDetails.TeamId;
            cboOpposition.SelectedValue = resultDetails.OppositionId;
            cboGame.SelectedValue = resultDetails.GameId;
            cboEvent.SelectedValue = resultDetails.EventId;
            cboResult.SelectedValue = resultDetails.GameResultId;

            isNewEntry = false;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            resultDetails.TeamId = (int)cboTeam.SelectedValue;
            resultDetails.OppositionId = (int)cboOpposition.SelectedValue;
            resultDetails.GameId = (int)cboGame.SelectedValue;
            resultDetails.EventId = (int)cboEvent.SelectedValue;
            resultDetails.GameResultId = (int)cboResult.SelectedValue;

            if (isNewEntry == true)
            {
                data.SaveResult(resultDetails);
            }
            else
            {
                data.UpdateResult(resultDetails);
            }
            RefreshDataGrid();
            ResetForm();
            MessageBox.Show("Details Saved!");

        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int index = dgvResults.SelectedIndex;

            if (index < 0)
            {
                MessageBox.Show("No Record Selected");
                return;
            }
            MessageBoxResult choice = MessageBox.Show("Delete this Entry?", "Delete Confirmation", MessageBoxButton.YesNo);
            if (choice == MessageBoxResult.Yes)
            {
                data.DeleteResult(resultsList[index].Id);

                RefreshDataGrid();
                ResetForm();
                MessageBox.Show("Record Deleted!");
            }
        }
        private void btnTeamResult_Click(object sender, RoutedEventArgs e)
        {
            TeamResultsWindow teamResultWindow = new TeamResultsWindow();

            teamResultWindow.ShowDialog();
        }

    }
}
