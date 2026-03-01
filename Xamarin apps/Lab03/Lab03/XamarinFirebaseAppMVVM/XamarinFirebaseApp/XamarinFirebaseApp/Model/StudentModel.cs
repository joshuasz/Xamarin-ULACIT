using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace XamarinFirebaseApp.Model
{
    public class StudentModel : INotifyPropertyChanged
    {
        private string id;
        private string name;
        private string email;
        private string phone;

        public string Id
        {
            get => id;
            set
            {
                id = value;
                OnPropertyChanged();
            }
        }
        public string Name 
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }
        public string Email 
        { 
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }
        public string Phone 
        {
            get => phone;
            set
            { 
                phone = value;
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
