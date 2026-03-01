using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.ObjectModel;
using ContactosApp.Helpers;

namespace ContactosApp.Model
{
    public class ContactoRepository
    {
        public IList<Contacto> Contactos { get; set; }

        public ContactoRepository()
        {
            Task.Run(async () =>
                       Contactos = await App.DataBase.GetItemsAsync()).Wait();
        }

        public IList<Contacto> GetAll()
        {
            return Contactos;
        }

        public IList<Contacto> GetAllByFirstLetter(string letter)
        {
            var query = from q in Contactos
                        where q.Nombre.StartsWith(letter)
                        select q;

            return query.ToList();
        }

        public ObservableCollection<Grouping<string, Contacto>> GetAllGrouped()
        {
            IEnumerable<Grouping<string, Contacto>> sorted = new Grouping<string, Contacto>[0];
            if (Contactos != null)
            {
                sorted =
                    from f in Contactos
                    orderby f.Nombre
                    group f by f.Nombre[0].ToString().ToUpper()
                    into theGroup
                    select
                    new Grouping<string, Contacto>
                        (theGroup.Key, theGroup);
            }


            return new
                ObservableCollection
                <Grouping<string, Contacto>>(sorted);
        }

    }
}
