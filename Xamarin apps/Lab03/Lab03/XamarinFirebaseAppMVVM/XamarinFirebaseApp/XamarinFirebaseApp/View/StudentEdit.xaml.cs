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
    public partial class StudentEdit : ContentPage
    {
        StudentRepository studentRepository = new StudentRepository();

        public StudentEdit(StudentModel student)
        {
            InitializeComponent();
            BindingContext = new StudentEditViewModel(student);
        }

        
    }
}