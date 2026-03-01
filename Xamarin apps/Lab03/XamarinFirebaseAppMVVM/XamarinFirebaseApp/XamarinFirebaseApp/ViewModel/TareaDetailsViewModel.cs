using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using XamarinFirebaseApp.Model;
using static Xamarin.Essentials.Permissions;

namespace XamarinFirebaseApp.ViewModel
{

    public class TareaDetailsViewModel
    {
        
        public string Tarea { get; set; }
        public string Descripcion { get; set; }
        public string Fechaven { get; set; }
        public bool IsCompleted { get; set; }
        
        public TareaDetailsViewModel()
        {
            
        }

        
        public void SetTarea(TareaModel task)
        {

            Tarea = task.Tarea;
            Descripcion = task.Descripcion;
            Fechaven = task.Fechaven;
            IsCompleted = task.IsCompleted;
        }
    }
}
