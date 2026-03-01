using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace AppPropina.Model
{
    public class PropinaData : INotifyPropertyChanged
    {
        private decimal montoPropina;
        private decimal totalGeneral;
        private decimal totalPorPersona;
        private decimal propinaPorPersona;

        public decimal Total { get; set; }
        public decimal Propina { get; set; }
        public decimal NoPersonas { get; set; }

        public decimal MontoPropina 
        { 
            get => montoPropina;
            set
            {
                montoPropina = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalGeneral 
        { 
            get => totalGeneral;
            set 
            { 
                totalGeneral = value; 
                OnPropertyChanged();
            }
        }

        public decimal PropinaPorPersona 
        { 
            get => propinaPorPersona;
            set
            { propinaPorPersona = value; 
                OnPropertyChanged();
            }
        }

        public decimal TotalPorPersona 
        { 
            get => totalPorPersona;
            set { 
                totalPorPersona = value;
                OnPropertyChanged();
            }
        }


        /******* NOTIFICAR LA decimalERFAZ******/
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
