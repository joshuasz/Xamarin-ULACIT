using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using XamarinFirebaseApp.Model;
using XamarinFirebaseApp.ViewModel;
using static Xamarin.Essentials.Permissions;

namespace XamarinFirebaseApp.View
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class StudentEntry : ContentPage
    {
        public StudentEntry()
        {
            InitializeComponent();
            this.BindingContext = new StudentEntryViewModel();
        }


    }
}