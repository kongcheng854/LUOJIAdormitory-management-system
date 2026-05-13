using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string StudentNo { get; set; }

        public string Name { get; set; }

        public string Gender { get; set; }

        public string ClassName { get; set; }

        public string Major { get; set; }

        public string Phone { get; set; }

        public string EmergencyContact { get; set; }

        public string HomeAddress { get; set; }

        public Student()
        {
            StudentNo = "";
            Name = "";
            Gender = "";
            ClassName = "";
            Major = "";
            Phone = "";
            EmergencyContact = "";
            HomeAddress = "";
        }
    }
}
