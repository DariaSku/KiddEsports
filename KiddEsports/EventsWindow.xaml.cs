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
using DataManagement.Models;
using DataManagement;

namespace KiddEsports
{
    /// <summary>
    /// Interaction logic for EventsWindow.xaml
    /// </summary>
    public partial class EventsWindow : UserControl
    {
        DataAccess data = new DataAccess();
        List<Event> eventList = new List<Event>();
        Event eventDetails = new Event();
        bool isNewEntry = true;

        public EventsWindow()
        {
            InitializeComponent();
            RefreshDataGrid();
        }
        private void RefreshDataGrid()
        {
            eventList = data.GetAllEvents();
            dgvEvents.ItemsSource = eventList;
            dgvEvents.Items.Refresh();
        }
        private void ResetForm()
        {
            txtId.Text = string.Empty;
            txtEventName.Text = string.Empty;
            txtEventLocation.Text = string.Empty;
            pkrEventDate.SelectedDate = null;
            isNewEntry = true;

        }

        private void btnClear_Click_1(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void btnSave_Click_1(object sender, RoutedEventArgs e)
        {
            if (CheckEventForm() == false)
            {
                MessageBox.Show("Both form fields must be filled before saving.");
                return;
            }

            eventDetails.EventName = txtEventName.Text;
            eventDetails.EventLocation = txtEventLocation.Text;
            eventDetails.EventDate = pkrEventDate.SelectedDate.Value;

            if (isNewEntry == true)
            {
                data.SaveEvent(eventDetails);
            }
            else
            {
                eventDetails.Id = int.Parse(txtId.Text);
                data.UpdateEvent(eventDetails);
            }
            RefreshDataGrid();
            ResetForm();
            MessageBox.Show("Details Saved!");
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgvEvents.SelectedIndex < 0)
            {
                return;
            }
            MessageBoxResult choice = MessageBox.Show("Delete this Entry?", "Delete Confirmation", MessageBoxButton.YesNo);
            if (choice == MessageBoxResult.Yes)
            {
                int id = eventList[dgvEvents.SelectedIndex].Id;
                data.DeleteEvent(id);

                ResetForm();
                RefreshDataGrid();
                MessageBox.Show("Record Deleted!");
            }
        }
        private void dgvEvents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = dgvEvents.SelectedIndex;

            if (index < 0)
            {
                return;
            }

            txtId.Text = eventList[index].Id.ToString();
            txtEventName.Text = eventList[index].EventName;
            txtEventLocation.Text = eventList[index].EventLocation;
            pkrEventDate.SelectedDate = eventList[index].EventDate;

            isNewEntry = false;
        }
        private bool CheckEventForm()
        {
            if (string.IsNullOrWhiteSpace(txtEventName.Text))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEventLocation.Text))
            {
                return false;
            }
            if (!pkrEventDate.SelectedDate.HasValue) // Not sure about that one!!!
            {
                return false;
            }

            return true;
        }
    }
}
