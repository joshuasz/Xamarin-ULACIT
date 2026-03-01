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
    public partial class StudentDetails : ContentPage
    {
        private readonly StudentDetailsViewModel viewModel;

        public StudentDetails(StudentModel student)
        {
            InitializeComponent();
            viewModel = new StudentDetailsViewModel();
            viewModel.SetStudent(student);
            BindingContext = viewModel;
        }


    }
}