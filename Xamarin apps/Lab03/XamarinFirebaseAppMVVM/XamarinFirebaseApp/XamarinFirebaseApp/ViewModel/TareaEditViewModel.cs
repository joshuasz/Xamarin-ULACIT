using Acr.UserDialogs;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using XamarinFirebaseApp.Model;

namespace XamarinFirebaseApp.ViewModel
{
    public class TareaEditViewModel
    {
        private readonly TareaRepository _tareaRepository = new TareaRepository();

        public TareaModel Task { get; set; }
        public Command CommandUpdate { get; set; }

        public TareaEditViewModel(TareaModel task)
        {
            Task = task;
            CommandUpdate = new Command(UpdateTarea);
        }

        private async void UpdateTarea()
        {
            

            bool isUpdated = await _tareaRepository.Update(Task);

            if (isUpdated)
            {
                await Application.Current.MainPage.Navigation.PopModalAsync();
                UserDialogs.Instance.Alert("Tarea actualizada", "Importante", "Ok");
            }
            else
            {
                UserDialogs.Instance.Alert("Tarea no actualizada", "Importante", "Ok");
            }
        }
    }
}
