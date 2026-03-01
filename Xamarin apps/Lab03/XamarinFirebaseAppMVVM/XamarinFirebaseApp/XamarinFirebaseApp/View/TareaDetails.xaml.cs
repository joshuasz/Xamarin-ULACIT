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
    public partial class TareaDetails : ContentPage
    {
        private readonly TareaDetailsViewModel viewModel;

        public TareaDetails(TareaModel task)
        {
            InitializeComponent();
            viewModel = new TareaDetailsViewModel();
            viewModel.SetTarea(task);
            BindingContext = viewModel;
        }


    }
}