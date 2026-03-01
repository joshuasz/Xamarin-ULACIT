using Acr.UserDialogs;
using System.Threading.Tasks;
using Xamarin.Forms;
using XamarinFirebaseApp.Model;

namespace XamarinFirebaseApp.ViewModel
{
    public class TareaEntryViewModel
    {

        TareaRepository repository = new TareaRepository();

        public TareaModel task { get; set; }
        public Command commandSave { get; set; }


        public TareaEntryViewModel()
        {
            task = new TareaModel();

            commandSave = new Command(saveTarea);
        }

        private async void saveTarea()
        {
            /*string name = txtName.Text;
            string email = txtEmail.Text;
            string phone = txtPhone.Text;*/

            if (Validar(task))
            {
                var isSaved = await repository.Save(task);

                if (isSaved)
                {
                    //await DisplayAlert("Información", "Registro ha sido almacenado", "Ok");
                    UserDialogs.Instance.Alert("Tarea ha sido almacenada", "Información", "Ok");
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
            task.Tarea = string.Empty;
            task.Descripcion = string.Empty;
            task.Fechaven = string.Empty;
            task.IsCompleted = false;
        }

        private bool Validar(TareaModel task)
        {
            bool respuesta = true;
            string mensaje = "";

            if (string.IsNullOrEmpty(task.Tarea))
            {
                mensaje += "El nombre es requerido.\n";
            }
            if (string.IsNullOrEmpty(task.Descripcion))
            {
                mensaje += "La descripción es requerida.\n";
            }
            if (string.IsNullOrEmpty(task.Fechaven))
            {
                mensaje += "La fecha de vencimiento es requerida.\n";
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
