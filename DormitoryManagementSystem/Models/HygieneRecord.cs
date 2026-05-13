using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class HygieneRecord
    {
        public int Id { get; set; }

        public string RoomNo { get; set; }

        public DateTime CheckDate { get; set; }

        public decimal Score { get; set; }

        public string Inspector { get; set; }

        public string Remark { get; set; }

        public HygieneRecord()
        {
            RoomNo = "";
            CheckDate = DateTime.Now;
            Score = 0;
            Inspector = "";
            Remark = "";
        }
    }
}