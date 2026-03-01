using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using calculadoraSalarial.Model;
using Xamarin.Forms;

namespace calculadoraSalarial.ViewModel
{
    public class MainPageViewModel
    {
        public SalarioData Salario { get; set; }
        public Command ComandoCalcular { get; set; }

        private Page currentPage;

        public MainPageViewModel(Page currentPage)
        {
            Salario = new SalarioData();
            this.currentPage = currentPage;
            ComandoCalcular = new Command(Calcular);
        }

        private void Calcular()
        {
            CalcTotalIngresos();
            calcEnfermedadYMaternidad();
            calcInvalidezYMuerte();
            calcAporteTrabajadorBancoPopular();
            calcAporteAsociacionSolidarista();
            calcSalarioGravable();
            calcImpuestoRentaEmpleados();
            calcTotalDeducciones();
            calcTotalIngresosNetos();


            if (currentPage == null)
            {
                currentPage.DisplayAlert("Error", "Los valores deben ser mayores que 0 y no nulos.", "Aceptar");
                return;
            }

            
        }

        

        public void CalcTotalIngresos()
        {
            Salario.TotalIngresos = Salario.SalarioBrutoComision + Salario.IngresoSalarialOcasional + Salario.ReembolsoGastosNoSalarialGravable;
        }

        public void calcEnfermedadYMaternidad()
        {
            Salario.EnfermedadYMaternidad = Salario.TotalIngresos * 0.055;
        }

        public void calcInvalidezYMuerte()
        {
            Salario.InvalidezYMuerte = Salario.TotalIngresos * 0.0384;
        }

        public void calcAporteTrabajadorBancoPopular()
        {
            Salario.AporteTrabajadorBancoPopular = Salario.TotalIngresos * 0.01;
        }

        
        public void calcAporteAsociacionSolidarista()
        {
            Salario.AporteAsociacionSolidarista = (Salario.PorcAporteAsociacionSolidarista / 100) * Salario.TotalIngresos ;
        }

        public void calcSalarioGravable()
        {
            Salario.SalarioGravable = Salario.TotalIngresos - (Salario.TotalDeducciones + Salario.PlanPensionesComplementarias);
        }

        public void calcImpuestoRentaEmpleados()
        {
            Salario.ImpuestoRentaEmpleados = OperationImpuestoRentaEmpleados();
        }

        private double OperationImpuestoRentaEmpleados()
        {
            double salarioGravable = Salario.SalarioGravable;

            if (salarioGravable > 0 && salarioGravable <= 840000)
            {
                return 0;
            }
            else if (salarioGravable >= 840001 && salarioGravable <= 1233000)
            {
                return salarioGravable * 0.1;
            }
            else if (salarioGravable >= 1233001 && salarioGravable <= 2163000)
            {
                return salarioGravable * 0.15;
            }
            else if (salarioGravable >= 2163001 && salarioGravable <= 4325000)
            {
                return salarioGravable * 0.2;
            }
            else if (salarioGravable >= 4325001)
            {
                return salarioGravable * 0.25;
            }

            return 0;
        }


        public void calcTotalDeducciones()
        {
            Salario.TotalDeducciones = Salario.EnfermedadYMaternidad
                + Salario.InvalidezYMuerte
                + Salario.AporteTrabajadorBancoPopular
                + Salario.AporteAsociacionSolidarista
                + Salario.PlanPensionesComplementarias;
        }

        public void calcTotalIngresosNetos()
        {
            Salario.TotalIngresosNetos = Salario.TotalIngresos - (Salario.TotalDeducciones + Salario.ImpuestoRentaEmpleados);
        }
    
    }
}
