using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DormitoryManagementSystem.Models
{
    public class UserAccount
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string RealName { get; set; }

        public string Role { get; set; }

        public string Status { get; set; }

        public int? ManageBuildingId { get; set; }

        public UserAccount()
        {
            Username = "";
            RealName = "";
            Role = "";
            Status = "启用";
            ManageBuildingId = null;
        }
    }
}