using DataManagement;
using System.Configuration;
using System.Data;
using System.Windows;

namespace KiddEsports
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            DatabaseBuilder builder = new DatabaseBuilder();

            if (builder.CheckDatabaseExists() == false)
            {
                builder.CreateDatabase();
                builder.GenerateDatabaseTablesAndData();
            }
        }


    }

}
