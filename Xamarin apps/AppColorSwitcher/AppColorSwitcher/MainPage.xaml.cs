using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace AppColorSwitcher
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void ChangeColor(object sender, ValueChangedEventArgs ev)
        {
            //1. Capturar el valor de los sliders en variables
            var red = redSlider.Value;
            var green = greenSlider.Value;
            var blue = blueSlider.Value;

            Color bgColor = new Color(red, green, blue);

            boxColor.BackgroundColor = bgColor;

            lblHexa.Text = ColorToHex(bgColor);
            lblRGB.Text = ColorRGB(bgColor);
        }

        private string ColorToHex(Color color)
        {  
            int red = ((int)(color.R * 255));
            int green = ((int)(color.G * 255));
            int blue = ((int)(color.B * 255));


            return $"Valor Hexadecimal: #{red:X2}{green:X2}{blue:X2}";
        }

        private string ColorRGB(Color color)
        {
            int red = ((int)(color.R * 255));
            int green = ((int)(color.G * 255));
            int blue = ((int)(color.B * 255));


            return $"Valor RGB: R({red}), G({green}), B({blue})";
        }
    }
}
