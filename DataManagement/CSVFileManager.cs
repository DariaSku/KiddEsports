using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace DataManagement
{
    public class CSVFileManager
    {
        public string SelectSaveFileLocation()
        {
            var dialog = new SaveFileDialog();
            dialog.FileName = "Export";
            dialog.DefaultExt = ".csv";
            dialog.Filter = "Comma-Delimited-Values(.csv)|*.csv";

            if (dialog.ShowDialog() == true)
            {
                return dialog.FileName;
            }
            return null;
        }

        public bool ProcessSaveFile<T>(List<T> fileData)
        {
            string filePath = SelectSaveFileLocation();

            if (filePath == null)
            {
                return false;
            }

            return SaveToFile<T>(filePath, fileData);
        }

        private bool SaveToFile<T>(string filePath, List<T> fileData)
        {
            //Run our file writin in a try catc and retrun true if is succeeded without errors.
            try
            {
                //Create a using statement to manage our stream writer for wringin out our data.
                //This will close the conneciton and dispose of the writer once it is finished.
                using (var writer = new StreamWriter(filePath))
                {
                    //Cycle through our firl data and write each object out using their ToString methods.
                    foreach (var item in fileData)
                    {
                        writer.WriteLine(item.ToString());
                    }
                }

                return true;
            }
            //If an error occurs return false.
            catch (Exception)
            {
                return false;
            }
        }
    }
}
