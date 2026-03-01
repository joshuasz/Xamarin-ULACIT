using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace XamarinFirebaseApp.Model
{
    public class TareaModel : INotifyPropertyChanged
    {
        private string id;
        private string tarea;
        private string descripcion;
        private string fechaven;
        public bool isCompleted;

        public string Id
        {
            get => id;
            set
            {
                id = value;
                OnPropertyChanged();
            }
        }
        public string Tarea 
        {
            get => tarea;
            set
            {
                tarea = value;
                OnPropertyChanged();
            }
        }
        public string Descripcion
        { 
            get => descripcion;
            set
            {
                descripcion = value;
                OnPropertyChanged();
            }
        }
        public string Fechaven
        {
            get => fechaven;
            set
            {
                fechaven = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                isCompleted = value;
                OnPropertyChanged();
            }
        }

        /***** NOTIFICAR LA decimalERFAZ ****/
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
