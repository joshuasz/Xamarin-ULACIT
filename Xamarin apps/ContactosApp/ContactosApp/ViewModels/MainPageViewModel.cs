using ContactosApp.Helpers;
using ContactosApp.Model;
using ContactosApp.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace ContactosApp.ViewModel
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Grouping<string, Contacto>> Contactos { get; set; }
        public Command AgregarContactoCommand { get; set; }
        public Command ItemTappedCommand { get; set; }
        public Contacto Contacto 
        {
            get => contacto;
            set
            {
                contacto = value;
                OnPropertyChanged();
            }
        }

        public INavigation Navigation;
        private Contacto contacto;

        public MainPageViewModel(INavigation navigation)
        {
            ContactoRepository repository = new ContactoRepository();

            Contactos = repository.GetAllGrouped();

            Navigation = navigation;

            AgregarContactoCommand = new Command(async () => await NavigateToContactoView());

            //ItemTappedCommand = new Command(async () => await NavigateToEditContacto());
            ItemTappedCommand = new Command<Contacto>(async (contacto) => await NavigateToEditContacto(contacto));

        }

        public async Task NavigateToEditContacto()
        {
            await Navigation.PushAsync(new ContactoView(Contacto));
        }

        public async Task NavigateToContactoView()
        {
            await Navigation.PushAsync(new ContactoView());
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task NavigateToEditContacto(Contacto selectedContacto)
        {
            Debug.WriteLine($"NavigateToEditContacto called for {selectedContacto.Nombre}");
            Contacto = selectedContacto;  // Asigna el Contacto seleccionado
            await Navigation.PushAsync(new ContactoView(Contacto));
        }


    }
}
