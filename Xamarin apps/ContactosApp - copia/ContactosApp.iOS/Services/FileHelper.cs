using ContactoApp.iOS.Services;
using ContactosApp.Services;
using Foundation;
using System;
using System.IO;
using Xamarin.Forms;

[assembly: Dependency(typeof(IFileHelper))]
namespace ContactoApp.iOS.Services
{
    public class FileHelper : IFileHelper
    {

        public string GetLocalFilePath(string fileName)
        {
            string docFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

            string libFolder = Path.Combine(docFolder, "..", "DataBase");

            if (File.Exists(libFolder))
            {
                Directory.CreateDirectory(libFolder);
            }

            return Path.Combine(libFolder, fileName);
        }
    }
}