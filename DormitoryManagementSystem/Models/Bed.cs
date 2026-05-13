using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class Bed
    {
        public int Id { get; set; }

        public int RoomId { get; set; }

        public string BedNo { get; set; }

        public string Status { get; set; }

        public int? StudentId { get; set; }

        public Bed()
        {
            BedNo = "";
            Status = "空闲";
        }
    }
}