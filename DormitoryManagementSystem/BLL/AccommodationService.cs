using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using System;
using System.Data;

namespace DormitoryManagementSystem.BLL
{
    public static class AccommodationService
    {
        public static DataTable GetCurrentStudentAccommodation()
        {
            if (UserService.CurrentUser == null)
            {
                return new DataTable();
            }

            DataTable studentTable = AccommodationDAL.GetStudentByRealName(UserService.CurrentUser.RealName);

            if (studentTable.Rows.Count == 0)
            {
                return new DataTable();
            }

            int studentId = Convert.ToInt32(studentTable.Rows[0]["id"]);

            return AccommodationDAL.GetAccommodationByStudentId(studentId);
        }

        public static DataTable QueryAllAccommodation(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                keyword = "";
            }

            return AccommodationDAL.QueryAllAccommodation(keyword.Trim());
        }

        public static DataTable GetFreeBeds()
        {
            return AccommodationDAL.GetFreeBeds();
        }

        public static bool GetCurrentStudentBasicInfo(out int studentId, out string studentNo, out string studentName, out string message)
        {
            studentId = 0;
            studentNo = "";
            studentName = "";
            message = "";

            if (UserService.CurrentUser == null)
            {
                message = "当前未登录";
                return false;
            }

            DataTable table = AccommodationDAL.GetStudentByRealName(UserService.CurrentUser.RealName);

            if (table.Rows.Count == 0)
            {
                message = "未找到当前账号对应的学生信息，请确认 users.real_name 与 students.name 是否一致";
                return false;
            }

            studentId = Convert.ToInt32(table.Rows[0]["id"]);
            studentNo = table.Rows[0]["student_no"].ToString();
            studentName = table.Rows[0]["name"].ToString();

            return true;
        }

        public static int? GetCurrentBedId(int studentId)
        {
            object result = AccommodationDAL.GetCurrentBedIdByStudentId(studentId);

            if (result == null || result == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(result);
        }
    }
}