using Acr.UserDialogs;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using XamarinFirebaseApp.Model;

namespace XamarinFirebaseApp.ViewModel
{
    public class StudentEditViewModel
    {
        private readonly StudentRepository _studentRepository = new StudentRepository();

        public StudentModel Student { get; set; }
        public Command CommandUpdate { get; set; }

        public StudentEditViewModel(StudentModel student)
        {
            Student = student;
            CommandUpdate = new Command(UpdateStudent);
        }

        private async void UpdateStudent()
        {
            

            bool isUpdated = await _studentRepository.Update(Student);

            if (isUpdated)
            {
                await Application.Current.MainPage.Navigation.PopModalAsync();
                UserDialogs.Instance.Alert("Estudiante actualizado", "Importante", "Ok");
            }
            else
            {
                UserDialogs.Instance.Alert("Estudiante no actualizado", "Importante", "Ok");
            }
        }
    }
}
