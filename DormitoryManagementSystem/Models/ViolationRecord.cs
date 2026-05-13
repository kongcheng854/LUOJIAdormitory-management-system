using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class ViolationRecord
    {
        public int Id { get; set; }

        public string StudentNo { get; set; }

        public string StudentName { get; set; }

        public string RoomNo { get; set; }

        public string ViolationType { get; set; }

        public DateTime ViolationTime { get; set; }

        public int ScoreDeduct { get; set; }

        public string Handler { get; set; }

        public string Result { get; set; }

        public string Remark { get; set; }

        public ViolationRecord()
        {
            StudentNo = "";
            StudentName = "";
            RoomNo = "";
            ViolationType = "";
            ViolationTime = DateTime.Now;
            ScoreDeduct = 0;
            Handler = "";
            Result = "";
            Remark = "";
        }
    }
}