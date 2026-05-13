using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class Notice
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string NoticeType { get; set; }

        public string TargetScope { get; set; }

        public string Content { get; set; }

        public string Publisher { get; set; }

        public string Status { get; set; }

        public Notice()
        {
            Title = "";
            NoticeType = "";
            TargetScope = "";
            Content = "";
            Publisher = "";
            Status = "已发布";
        }
    }
}