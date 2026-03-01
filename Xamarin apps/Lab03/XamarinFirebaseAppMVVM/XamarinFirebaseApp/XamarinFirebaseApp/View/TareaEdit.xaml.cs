using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using XamarinFirebaseApp.Model;
using XamarinFirebaseApp.ViewModel;

namespace XamarinFirebaseApp.View
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TareaEdit : ContentPage
    {
        TareaRepository tareaRepository = new TareaRepository();

        public TareaEdit(TareaModel task)
        {
            InitializeComponent();
            BindingContext = new TareaEditViewModel(task);
        }

        
    }
}