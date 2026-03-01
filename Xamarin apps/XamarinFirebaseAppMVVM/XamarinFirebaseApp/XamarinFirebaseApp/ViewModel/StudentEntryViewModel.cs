using Acr.UserDialogs;
using Xamarin.Forms;
using XamarinFirebaseApp.Model;

namespace XamarinFirebaseApp.ViewModel
{
    public class StudentEntryViewModel
    {

        StudentRepository repository = new StudentRepository();

        public StudentModel student { get; set; }
        public Command commandSave { get; set; }


        public StudentEntryViewModel()
        {
            student = new StudentModel();

            commandSave = new Command(saveStudent);
        }

        private async void saveStudent()
        {
            /*string name = txtName.Text;
            string email = txtEmail.Text;
            string phone = txtPhone.Text;*/

            if (Validar(student))
            {
                var isSaved = await repository.Save(student);

                if (isSaved)
                {
                    //await DisplayAlert("Información", "Registro ha sido almacenado", "Ok");
                    UserDialogs.Instance.Alert("Registro ha sido almacenado", "Información", "Ok");
                    Clear();
                }
                else
                {
                    //await DisplayAlert("Erro", "Error al almacenar", "Ok");
                }

            }
        }

        private void Clear()
        {
            /*txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;*/
            student.Name = string.Empty;
            student.Email = string.Empty;
            student.Phone = string.Empty;
        }

        private bool Validar(StudentModel student)
        {
            bool respuesta = true;
            string mensaje = "";

            if (string.IsNullOrEmpty(student.Name))
            {
                mensaje += "El nombre es requerido.\n";
            }
            if (string.IsNullOrEmpty(student.Email))
            {
                mensaje += "El correo es requerido.\n";
            }
            if (string.IsNullOrEmpty(student.Phone))
            {
                mensaje += "El télefono es requerido.\n";
            }

            if (mensaje.Length > 0)
            {
                //DisplayAlert("Alerta", mensaje, "Ok");
                respuesta = false;

            }

            return respuesta;
        }
    }
}
