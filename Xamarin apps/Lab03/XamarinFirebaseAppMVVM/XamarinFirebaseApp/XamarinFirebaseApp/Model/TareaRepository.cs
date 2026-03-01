using Firebase.Database;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace XamarinFirebaseApp.Model
{
    public class TareaRepository
    {
        FirebaseClient firebaseClient = new FirebaseClient("https://tareasapp-219e2-default-rtdb.firebaseio.com/");

        public async Task<bool> Save(TareaModel task)
        {
            var data = await firebaseClient.Child(nameof(TareaModel)).PostAsync(JsonConvert.SerializeObject(task));

            if (!string.IsNullOrEmpty(data.Key)) return true;

            return false;
        }

        public async Task<List<TareaModel>> GetAll()
        {
            return (await firebaseClient.Child(nameof(TareaModel)).OnceAsync<TareaModel>()).Select(item => new TareaModel
            {
                Descripcion = item.Object.Descripcion,
                Tarea = item.Object.Tarea,
                Fechaven = item.Object.Fechaven,
                IsCompleted = item.Object.IsCompleted, 
                Id = item.Key
            }).ToList();
        }

        public async Task<List<TareaModel>> GetAllByName(string tarea)
        {
            return (await firebaseClient.Child(nameof(TareaModel)).OnceAsync<TareaModel>()).Select(item => new TareaModel
            {
                Descripcion = item.Object.Descripcion,
                Tarea = item.Object.Tarea,
                Fechaven = item.Object.Fechaven,
                IsCompleted = item.Object.IsCompleted, 
                Id = item.Key
            }).Where(c => c.Tarea.ToLower().Contains(tarea.ToLower())).ToList();
        }

        public async Task<TareaModel> GetById(string id)
        {
            return (await firebaseClient.Child(nameof(TareaModel) + "/" + id).OnceSingleAsync<TareaModel>());
        }

        public async Task<bool> Update(TareaModel task)
        {
            await firebaseClient.Child(nameof(TareaModel) + "/" + task.Id).PutAsync(JsonConvert.SerializeObject(task));
            return true;
        }

        public async Task<bool> Delete(string id)
        {
            await firebaseClient.Child(nameof(TareaModel) + "/" + id).DeleteAsync();
            return true;
        }
    }
}
