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
using System.Windows.Shapes;
using static KiddEsports.MainWindow;

namespace KiddEsports
{
    /// <summary>
    /// Interaction logic for TeamResultsWindow.xaml
    /// </summary>
    public partial class TeamResultsWindow : Window
    {
        DataAccess data = new DataAccess();
        List<Team> teamList = new List<Team>();
        List<Event> eventList = new List<Event>();
        List<GameView> gameList = new List<GameView>();
        List<ResultView> resultsList = new List<ResultView>();


        public TeamResultsWindow()
        {
            InitializeComponent();
            SetupTeamComboBox();
            SetupOppositionComboBox();
            SetupEventComboBox();
            SetupGameComboBox();
        }

        private void SetupTeamComboBox()
        {
            teamList = data.GetAllTeams();
            cboTeam.ItemsSource = teamList;
            cboTeam.DisplayMemberPath = "TeamName";
            cboTeam.SelectedValuePath = "Id";
        }
        private void SetupOppositionComboBox()
        {
            teamList = data.GetAllTeams();
            cboOpposition.ItemsSource = teamList;
            cboOpposition.DisplayMemberPath = "TeamName";
            cboOpposition.SelectedValuePath = "Id";
        }
        private void SetupEventComboBox()
        {
            eventList = data.GetAllEvents();
            cboEvent.ItemsSource = eventList;
            cboEvent.DisplayMemberPath = "EventName";
            cboEvent.SelectedValuePath = "Id";
        }
        private void SetupGameComboBox()
        {
            gameList = data.GetAllGames();
            cboGame.ItemsSource = gameList;
            cboGame.DisplayMemberPath = "GameName";
            cboGame.SelectedValuePath = "Id";
        }

        private void btnWin1_Checked(object sender, RoutedEventArgs e)
        {

        }
        private void btnDraw_Checked(object sender, RoutedEventArgs e)
        {

        }
        private void btnWin2_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (AreFieldsSelectedCorrectly() == false)
            {
                MessageBox.Show("Please ensure all form fields are filled correctly.");
                return;
            }
            try
            {
                Team team = cboTeam.SelectedItem as Team;
                Team opposition = cboOpposition.SelectedItem as Team;
                Event selectedEvent = cboEvent.SelectedItem as Event;
                Game selectedGame = cboGame.SelectedItem as Game;

                // Determine the result ID based on radio button selections
                int gameResultId = DetermineGameResultId(btnWin1.IsChecked, btnWin2.IsChecked, btnDraw.IsChecked);
                // Create a Result object to be saved to the database
                Result resultDetails = new Result();
                {
                    resultDetails.TeamId = (int)cboTeam.SelectedValue;
                    resultDetails.OppositionId = (int)cboOpposition.SelectedValue;
                    resultDetails.GameId = (int)cboGame.SelectedValue;
                    resultDetails.EventId = (int)cboEvent.SelectedValue;
                    resultDetails.GameResultId = gameResultId;
                };
                // Save the result using DataAccess
                data.SaveResult(resultDetails);

                if (btnWin1.IsChecked == true)
                {
                    data.PerformTeamTransaction(team, 2);
                }
                if (btnWin2.IsChecked == true)
                {
                    data.PerformTeamTransaction(opposition, 2);
                }
                if (btnDraw.IsChecked == true)
                {
                    data.PerformTeamTransaction(team, 1);
                    data.PerformTeamTransaction(opposition, 1);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Oops something went wrong. Please try again.\n " +
                                "If this continues to fail, please contact your administrator.");
            }
            //Sets DialogResult and closes window.
            DialogResult = true;
            GlobalEvents.NotifyDataSaved();  
            MessageBox.Show("Details Saved");
            Close();
        }

        private bool AreFieldsSelectedCorrectly()
        {
            if (cboTeam.SelectedIndex == -1)
            {
                return false;
            }
            if (cboOpposition.SelectedIndex == -1)
            {
                return false;
            }
            if (cboGame.SelectedIndex == -1)
            {
                return false;
            }
            if (cboEvent.SelectedIndex == -1)
            {
                return false;
            }
            return true;
        }

        private int DetermineGameResultId(bool? win1, bool? win2, bool? draw)
        {
            // Assuming IDs are predefined  for Win, Lose, Draw
            return win1 == true ? 1 : win2 == true ? 3 : draw == true ? 2 : 0;
        }
    }
}
