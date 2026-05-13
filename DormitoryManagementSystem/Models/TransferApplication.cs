using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class TransferApplication
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string StudentNo { get; set; }

        public string StudentName { get; set; }

        public int? CurrentBedId { get; set; }

        public int TargetBedId { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }

        public string Reviewer { get; set; }

        public string ReviewRemark { get; set; }

        public TransferApplication()
        {
            StudentNo = "";
            StudentName = "";
            Reason = "";
            Status = "待审核";
            Reviewer = "";
            ReviewRemark = "";
        }
    }
}