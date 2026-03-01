using ContactosApp.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ContactosApp.Data
{
    public class ContactosDataBase
    {
        private readonly SQLiteAsyncConnection database;

        public ContactosDataBase(string dbPath) {
            database = new SQLiteAsyncConnection(dbPath);
            database.CreateTableAsync<Contacto>().Wait();
        }

        public async Task<List<Contacto>> GetItemsAsync()
        {
            return await database.Table<Contacto>().ToListAsync();
        }

        public Task<Contacto> GetItemAsync(int id)
        {
            return database.Table<Contacto>()
                           .Where(i => i.ID == id)
                           .FirstOrDefaultAsync();
        }

        public Task<int> SaveItemAsync(Contacto item) {
            if (item.ID != 0)
            {
                return database.UpdateAsync(item);
            }
            else 
            {
                return database.InsertAsync(item);
            }
        }

        public Task<int> DeleteItemAsync(Contacto item)
        {
            return database.DeleteAsync(item);
        }

    }
}
