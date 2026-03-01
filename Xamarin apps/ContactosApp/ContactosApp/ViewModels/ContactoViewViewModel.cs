using ContactosApp.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace ContactosApp.ViewModel
{
    public class ContactoViewViewModel
    {
        public Command salvarContactoCommand { get; set; }
        public Contacto nuevoContacto { get; set; }

        private INavigation Navigation;

        public ContactoViewViewModel(INavigation navigation)
        {
            nuevoContacto = new Contacto();
            salvarContactoCommand = new Command(async ()=> await SalvarContacto());
            Navigation = navigation;
        }

        public ContactoViewViewModel(INavigation navigation, Contacto contacto)
        {
            nuevoContacto = contacto;
            salvarContactoCommand = new Command(async () => await SalvarContacto());
            Navigation = navigation;
        }

        public async Task SalvarContacto()
        {
            await App.DataBase.SaveItemAsync(nuevoContacto);
            await Navigation.PopToRootAsync();
        }
    }
}
