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
    /// Interaction logic for GamesWindow.xaml
    /// </summary>
    public partial class GamesWindow : UserControl
    {
        DataAccess data = new DataAccess();
        List<Game> gameLists = new List<Game>();
        List<GameView> gameList = new List<GameView>();
        List<GameType> gameTypeList = new List<GameType>();

        Game gameDetails = new Game();
        bool isNewEntry = true;

        public GamesWindow()
        {
            InitializeComponent();
            SetupGameTypeComboBox();
            RefreshDataGrid();
        }

        private void SetupGameTypeComboBox()
        {
            gameTypeList = data.GetAllGameTypes();
            cboGameType.ItemsSource = gameTypeList;
            cboGameType.DisplayMemberPath = "GameTypeName";
            cboGameType.SelectedValuePath = "Id";
        }

        private void RefreshDataGrid()
        {
            gameList = data.GetAllGames();
            dgvGames.ItemsSource = gameList;
            dgvGames.Items.Refresh();
        }

        private void ResetForm()
        {
            txtGameId.Text = string.Empty;
            txtGameName.Text = string.Empty;
            cboGameType.SelectedIndex = -1;
            isNewEntry = true;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CheckFormFields() == false)
            {
                MessageBox.Show("All Form fields must be filled/selected");

                return;
            }

            gameDetails.GameName = txtGameName.Text;
            gameDetails.GameTypeId = (int)cboGameType.SelectedValue;

            if (isNewEntry == true)
            {
                data.SaveGame(gameDetails);
            }
            else
            {
                data.UpdateGame(gameDetails);
            }
            RefreshDataGrid();
            ResetForm();
            MessageBox.Show("Details Saved!");
        }
        private bool CheckFormFields()
        {
            if (string.IsNullOrWhiteSpace(txtGameName.Text))
            {
                return false;
            }
            if (cboGameType.SelectedIndex < 0)
            {
                return false;
            }
            return true;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int index = dgvGames.SelectedIndex;

            if (index < 0)
            {
                MessageBox.Show("No Record Selected");
                return;
            }
            MessageBoxResult choice = MessageBox.Show("Delete this Entry?", "Delete Confirmation", MessageBoxButton.YesNo);
            if (choice == MessageBoxResult.Yes)
            {
                data.DeleteGame(gameList[index].Id);

                RefreshDataGrid();
                ResetForm();
                MessageBox.Show("Record Deleted!");
            }
        }

        private void dgvGames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = dgvGames.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            gameDetails = data.GetGameById(gameList[index].Id);
            txtGameId.Text = gameDetails.Id.ToString();
            txtGameName.Text = gameDetails.GameName;
            cboGameType.SelectedValue = gameDetails.GameTypeId;

            isNewEntry = false;
        }
    }
}
