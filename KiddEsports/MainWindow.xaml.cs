using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataManagement;
using DataManagement.Models;

namespace KiddEsports
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DataAccess data = new DataAccess();
        List<Team> teamList = new List<Team>();

        public MainWindow()
        {
            InitializeComponent();

           LogoWindow logoWindow = new LogoWindow();
           conMain.Content = logoWindow;

           //teamList = data.GetAllTeams();
           //dgvTeams.ItemsSource = teamList;
           //dgvTeams.Items.Refresh();
        }

        private void btnTeams_Click_1(object sender, RoutedEventArgs e)
        {
            TeamsWindow teamWindow = new TeamsWindow();
            conMain.Content = teamWindow;
        }

        private void btnEvents_Click_1(object sender, RoutedEventArgs e)
        {
            EventsWindow eventsWindow = new EventsWindow();
            conMain.Content = eventsWindow;
        }

        private void btnGamesPlayed_Click_1(object sender, RoutedEventArgs e)
        {
            GamesWindow gamesWindow = new GamesWindow();
            conMain.Content = gamesWindow;
        }

        private void btnResults_Click_1(object sender, RoutedEventArgs e)
        {
            ResultsWindow resultsWindow = new ResultsWindow();
            conMain.Content = resultsWindow;
        }

        private void btnReports_Click_1(object sender, RoutedEventArgs e)
        {
            ReportsWindow reportsWindow = new ReportsWindow();
            conMain.Content = reportsWindow;
        }

        private void btnExit_Click_1(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        public static class GlobalEvents
        {
            public static event Action OnDataSaved;

            public static void NotifyDataSaved()
            {
                OnDataSaved?.Invoke();
            }
        }
    }
}