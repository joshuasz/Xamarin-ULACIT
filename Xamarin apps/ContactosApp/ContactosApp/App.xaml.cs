using ContactosApp.Data;
using ContactosApp.Services;
using Xamarin.Forms;

namespace ContactosApp
{
    public partial class App : Application
    {
        private static ContactosDataBase dataBase;

        public static ContactosDataBase DataBase
        {
            get {
                if (dataBase == null) 
                {
                    dataBase = 
                        new ContactosDataBase(
                            DependencyService.Get<IFileHelper>().GetLocalFilePath("contactos.db3"));
                }

                return dataBase;
            }
        }

        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MainPage());
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
