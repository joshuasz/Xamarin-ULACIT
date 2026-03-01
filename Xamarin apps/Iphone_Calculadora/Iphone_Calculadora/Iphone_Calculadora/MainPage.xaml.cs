using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Iphone_Calculadora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Manejador de eventos para los botones de número
        private void OnNumberButtonClicked(object sender, EventArgs e)
        {
            // Obtén el botón que se presionó
            var button = (Button)sender;

            // Obtén el número del botón
            var number = button.Text;

            // Obtén el texto actual en la pantalla
            string currentText = Display.Text;

            // Concatena el número presionado al texto actual
            string newText = currentText + number;

            // Asigna el nuevo texto a la pantalla
            Display.Text = newText;
        }

        // Manejador de eventos para los botones de operación (+, -, *, /)
        private void OnOperationButtonClicked(object sender, EventArgs e)
        {
            // Lógica para operaciones
            var button = (Button)sender;
            var operation = button.Text;
            // Realiza la lógica para manejar la operación (puede ser almacenarla temporalmente hasta que se haga clic en "=").
        }

        // Manejador de eventos para el botón de borrar (C)
        private void OnClearButtonClicked(object sender, EventArgs e)
        {
            // Lógica para borrar
            Display.Text = ""; // Borra el contenido en la pantalla
        }

        // Manejador de eventos para el botón de igual (=)
        private void OnEqualsButtonClicked(object sender, EventArgs e)
        {
            // Lógica para calcular
            // Realiza el cálculo basado en las operaciones y números ingresados.
        }

        // Manejador de eventos para el botón de porcentaje (%)
        private void OnPercentageButtonClicked(object sender, EventArgs e)
        {
            // Lógica para el botón de porcentaje (%)
            // Realiza la lógica para calcular un porcentaje, si es aplicable.
        }

        // Manejador de eventos para el botón de multiplicación (X)
        private void OnMultiplicationButtonClicked(object sender, EventArgs e)
        {
            // Lógica para el botón de multiplicación (X)
            // Realiza la lógica para manejar la operación de multiplicación.
        }

        // Manejador de eventos para el botón de resta (-)
        private void OnSubtractionButtonClicked(object sender, EventArgs e)
        {
            // Lógica para el botón de resta (-)
            // Realiza la lógica para manejar la operación de resta.
        }

        // Manejador de eventos para el botón de suma (+)
        private void OnAdditionButtonClicked(object sender, EventArgs e)
        {
            // Lógica para el botón de suma (+)
            // Realiza la lógica para manejar la operación de suma.
        }

        // Manejador de eventos para el botón de coma (,)
        private void OnCommaButtonClicked(object sender, EventArgs e)
        {
            // Lógica para el botón de coma (,)
            // Realiza la lógica para agregar una coma al número actual, si es aplicable.
        }
    }
}