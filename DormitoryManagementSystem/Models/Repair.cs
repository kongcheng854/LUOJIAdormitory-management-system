using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class Repair
    {
        public int Id { get; set; }

        public string RepairNo { get; set; }

        public string StudentNo { get; set; }

        public string StudentName { get; set; }

        public string RoomNo { get; set; }

        public string RepairType { get; set; }

        public string Description { get; set; }

        public string ContactPhone { get; set; }

        public string Status { get; set; }

        public string Handler { get; set; }

        public string Result { get; set; }

        public Repair()
        {
            RepairNo = "";
            StudentNo = "";
            StudentName = "";
            RoomNo = "";
            RepairType = "";
            Description = "";
            ContactPhone = "";
            Status = "待处理";
            Handler = "";
            Result = "";
        }
    }
}