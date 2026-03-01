using ContactosApp.Droid.Services;
using ContactosApp.Services;
using System.IO;
//using System.IO;
using Xamarin.Forms;

[assembly: Dependency(typeof(FileHelper))]

namespace ContactosApp.Droid.Services
{
    public class FileHelper : IFileHelper
    {
        public string GetLocalFilePath(string fileName)
        {
            string path = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);

            return Path.Combine(path, fileName);
        }
    }
}