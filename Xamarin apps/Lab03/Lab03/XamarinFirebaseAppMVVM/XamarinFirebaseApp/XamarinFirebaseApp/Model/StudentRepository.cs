using Firebase.Database;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace XamarinFirebaseApp.Model
{
    public class StudentRepository
    {
        FirebaseClient firebaseClient = new FirebaseClient("https://xamarin-firebase-12743-default-rtdb.firebaseio.com/");

        public async Task<bool> Save(StudentModel student)
        {
            var data = await firebaseClient.Child(nameof(StudentModel)).PostAsync(JsonConvert.SerializeObject(student));
            
            if (!string.IsNullOrEmpty(data.Key)) return true;
            
            return false;
        }

        public async Task<List<StudentModel>> GetAll()
        {
            return (await firebaseClient.Child(nameof(StudentModel)).OnceAsync<StudentModel>()).Select(item => new StudentModel
            {
                Email = item.Object.Email,
                Name = item.Object.Name,
                Phone = item.Object.Phone,
                Id = item.Key
            }).ToList();
        }

        public async Task<List<StudentModel>> GetAllByName(string name)
        {
            return (await firebaseClient.Child(nameof(StudentModel)).OnceAsync<StudentModel>()).Select(item => new StudentModel
            {
                Email = item.Object.Email,
                Name = item.Object.Name,
                Phone = item.Object.Phone,
                Id = item.Key
            }).Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();
        }

        public async Task<StudentModel> GetById(string id)
        {
            return (await firebaseClient.Child(nameof(StudentModel) + "/" + id).OnceSingleAsync<StudentModel>());
        }

        public async Task<bool> Update(StudentModel student)
        {
            await firebaseClient.Child(nameof(StudentModel) + "/" + student.Id).PutAsync(JsonConvert.SerializeObject(student));
            return true;
        }

        public async Task<bool> Delete(string id)
        {
            await firebaseClient.Child(nameof(StudentModel) + "/" + id).DeleteAsync();
            return true;
        }
    }
}
