using Lab01Views.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace Lab01Views.ViewModel
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private CalcSalarialModel calcSalarialModel;

        public Command OperationsCommand { get; set; }
        private Page currentPage;

        public CalcSalarialModel CalcSalarialModel
        {
            get => calcSalarialModel;
            set
            {
                calcSalarialModel = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MainPageViewModel(Page currentPage)
        {
            this.currentPage = currentPage;
            calcSalarialModel = new CalcSalarialModel();
            OperationsCommand = new Command(Calcular);
        }

        private void Calcular()
        {
            calcTotalIngresos();
            calcEnfermedadYMaternidad();
            calcInvalidezYMuerte();
            calcAporteTrabajadorBancoPopular();
            calcAporteAsociacionSolidarista();
            calcPlanDePensionesComplementarias();
            calcSalarioGravable();
            calcImpuestoRentaEmpleados();
            calcTotalDeducciones();
            calcTotalIngresosNetos();
        }

        public void calcTotalIngresos()
        {
            calcSalarialModel.TotalIngresos = calcSalarialModel.SalarioBrutoComision +
                                              calcSalarialModel.IngresoSalarialOcasional +
                                              calcSalarialModel.ReembolsoGastosNoSalarialGravable;
        }

        public void calcEnfermedadYMaternidad()
        {
            calcSalarialModel.EnfermedadYMaternidad = calcSalarialModel.TotalIngresos * 0.055;
        }

        public void calcInvalidezYMuerte()
        {
            calcSalarialModel.InvalidezYMuerte = calcSalarialModel.TotalIngresos * 0.0384;
        }

        public void calcAporteTrabajadorBancoPopular()
        {
            calcSalarialModel.AporteTrabajadorBancoPopular = calcSalarialModel.TotalIngresos * 0.01;
        }

        public void calcAporteAsociacionSolidarista()
        {
            //aqui el porcentaje no estoy seguro, revisar calculo
            calcSalarialModel.AporteAsociacionSolidarista = (0.05 * calcSalarialModel.TotalIngresos) / 100;
        }

        public void calcPlanDePensionesComplementarias()
        {
            //ver calculo
            if (calcSalarialModel.PlanDePensionesComplementarias !=0)
            {
                //calcSalarialModel.PlanDePensionesComplementarias;
            }
        }

        public void calcSalarioGravable()
        {
            //ver calculo
            calcSalarialModel.SalarioGravable = calcSalarialModel.TotalIngresos;

        }

        public void calcImpuestoRentaEmpleados()
        {
            calcSalarialModel.ImpuestoRentaEmpleados = operImpuestoRentaEmpleados(calcSalarialModel.TotalIngresos);
        }

        private double operImpuestoRentaEmpleados(double ingreso)
        {
            double totalIngresos = calcSalarialModel.TotalIngresos;

            if (totalIngresos > 0 && totalIngresos <= 840000)
            {
                return 0;
            }
            else if (ingreso >= 840001 && ingreso <= 1233000)
            {
                return ingreso * 0.1;
            }
            else if (ingreso >= 1233001 && ingreso <= 2163000)
            {
                return ingreso * 0.15;
            }
            else if (ingreso >= 2163001 && ingreso <= 4325000)
            {
                return ingreso * 0.2;
            }
            else if (ingreso >= 4325001)
            {
                return ingreso * 0.25;
            }

            return 0;
        }


        public void calcTotalDeducciones()
        {
            calcSalarialModel.TotalDeducciones = calcSalarialModel.EnfermedadYMaternidad
                + calcSalarialModel.InvalidezYMuerte
                + calcSalarialModel.AporteTrabajadorBancoPopular
                + calcSalarialModel.AporteAsociacionSolidarista
                + calcSalarialModel.PlanDePensionesComplementarias
                + calcSalarialModel.SalarioGravable
                + calcSalarialModel.ImpuestoRentaEmpleados;
        }


        public void calcTotalIngresosNetos()
        {
            calcSalarialModel.TotalIngresosNetos = calcSalarialModel.TotalIngresos - calcSalarialModel.TotalDeducciones;
        }
    }
}
