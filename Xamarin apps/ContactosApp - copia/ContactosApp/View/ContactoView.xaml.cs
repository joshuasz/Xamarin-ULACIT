using ContactosApp.ViewModel;
using ContactosApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace ContactosApp.View
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ContactoView : ContentPage
    {
        public ContactoView(Contacto contacto = null)
        {
            InitializeComponent();
            if (contacto == null)
            {
                BindingContext = new ContactoViewViewModel(Navigation);
            }
            else
            {
                BindingContext = new ContactoViewViewModel(Navigation, contacto);
            }
        }
    }
}