using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace calculadoraSalarial.Model
{
    public class SalarioData : INotifyPropertyChanged
    {
        private double totalIngresos;
        private double enfermedadYMaternidad;
        private double invalidezYMuerte;
        private double aporteTrabajadorBancoPopular;
        private double aporteAsociacionSolidarista;
        private double salarioGravable;
        private double impuestoRentaEmpleados;
        private double totalDeducciones;
        private double totalIngresosNetos;

        public double SalarioBrutoComision { get; set; }
        public double IngresoSalarialOcasional { get; set; }
        public double ReembolsoGastosNoSalarialGravable { get; set; }
        public double PorcAporteAsociacionSolidarista { get; set; }
        public double PlanPensionesComplementarias { get; set; }


        public double TotalIngresos
        {
            get => totalIngresos;
            set
            {
                totalIngresos = value;
                OnPropertyChanged();
            }
        }
        public double EnfermedadYMaternidad
        {
            get => enfermedadYMaternidad;
            set
            {
                enfermedadYMaternidad = value;
                OnPropertyChanged();
            }
        }

        public double InvalidezYMuerte
        {
            get => invalidezYMuerte;
            set
            {
                invalidezYMuerte = value;
                OnPropertyChanged();
            }
        }

        public double AporteTrabajadorBancoPopular
        {
            get => aporteTrabajadorBancoPopular;
            set
            {
                aporteTrabajadorBancoPopular = value;
                OnPropertyChanged();
            }
        }

        public double AporteAsociacionSolidarista
        {
            get => aporteAsociacionSolidarista;
            set
            {
                aporteAsociacionSolidarista = value;
                OnPropertyChanged();
            }
        }

        public double SalarioGravable
        {
            get => salarioGravable;
            set
            {
                salarioGravable = value;
                OnPropertyChanged();
            }
        }

        public double ImpuestoRentaEmpleados
        {
            get => impuestoRentaEmpleados;
            set
            {
                impuestoRentaEmpleados = value;
                OnPropertyChanged();
            }
        }

        public double TotalDeducciones
        {
            get => totalDeducciones;
            set
            {
                totalDeducciones = value;
                OnPropertyChanged();
            }
        }

        public double TotalIngresosNetos
        {
            get => totalIngresosNetos;
            set
            {
                totalIngresosNetos = value;
                OnPropertyChanged();
            }
        }




        /*** Notificar la interfaz ***/
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
