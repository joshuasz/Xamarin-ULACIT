using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;
using XamarinFirebaseApp.Model;
using static Xamarin.Essentials.Permissions;

namespace XamarinFirebaseApp.ViewModel
{

    public class StudentDetailsViewModel
    {
        
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        
        public StudentDetailsViewModel()
        {
            
        }

        
        public void SetStudent(StudentModel student)
        {
            
            Name = student.Name;
            Email = student.Email;
            Phone = student.Phone;
        }
    }
}
