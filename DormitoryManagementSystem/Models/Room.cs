using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class Room
    {
        public int Id { get; set; }

        public int BuildingId { get; set; }

        public string RoomNo { get; set; }

        public int FloorNo { get; set; }

        public int Capacity { get; set; }

        public string RoomStatus { get; set; }

        public Room()
        {
            RoomNo = "";
            RoomStatus = "空房";
        }
    }
}
