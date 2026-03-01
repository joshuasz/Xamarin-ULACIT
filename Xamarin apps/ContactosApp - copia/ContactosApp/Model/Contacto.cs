using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ContactosApp.Model
{
    public class Contacto : INotifyPropertyChanged
    {
        private string nombre;
        private string telefono;
        private string correo;
        private string ruta;

        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string Nombre 
        { 
            get => nombre;
            set 
            {
                nombre = value;
                OnPropertyChanged();
            } 
        }
        public string Telefono 
        { 
            get => telefono;
            set
            {
                telefono = value;
                OnPropertyChanged();
            }
        }
        public string Correo 
        { 
            get => correo;
            set
            {
                correo = value;
                OnPropertyChanged();
            }
        }

        public string Ruta
        {
            get => ruta;
            set
            {
                ruta = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
