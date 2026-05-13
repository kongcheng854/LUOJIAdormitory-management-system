using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class Building
    {
        public int Id { get; set; }

        public string BuildingNo { get; set; }

        public string BuildingName { get; set; }

        public int Floors { get; set; }

        public string Area { get; set; }

        public string Status { get; set; }

        public Building()
        {
            BuildingNo = "";
            BuildingName = "";
            Area = "";
            Status = "启用";
        }
    }
}
