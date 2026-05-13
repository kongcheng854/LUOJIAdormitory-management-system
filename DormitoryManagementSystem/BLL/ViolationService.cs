using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using DormitoryManagementSystem.Models;
using System.Data;

namespace DormitoryManagementSystem.BLL
{
    public static class ViolationService
    {
        public static DataTable GetAll()
        {
            return ViolationDAL.GetAll();
        }

        public static DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return ViolationDAL.GetAll();
            }

            return ViolationDAL.Search(keyword.Trim());
        }

        public static bool Add(ViolationRecord record, out string message)
        {
            message = "";

            if (!ValidateRecord(record, out message))
            {
                return false;
            }

            int rows = ViolationDAL.Add(record);

            if (rows > 0)
            {
                AddLog("新增违纪记录：" + record.StudentNo + " " + record.StudentName + "，类型：" + record.ViolationType);
                message = "新增违纪记录成功";
                return true;
            }

            message = "新增违纪记录失败";
            return false;
        }

        public static bool Update(ViolationRecord record, out string message)
        {
            message = "";

            if (record.Id <= 0)
            {
                message = "请先选择要修改的违纪记录";
                return false;
            }

            if (!ValidateRecord(record, out message))
            {
                return false;
            }

            int rows = ViolationDAL.Update(record);

            if (rows > 0)
            {
                AddLog("修改违纪记录：" + record.StudentNo + " " + record.StudentName + "，类型：" + record.ViolationType);
                message = "修改违纪记录成功";
                return true;
            }

            message = "修改违纪记录失败";
            return false;
        }

        public static bool Delete(int id, string studentNo, string studentName, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的违纪记录";
                return false;
            }

            int rows = ViolationDAL.Delete(id);

            if (rows > 0)
            {
                AddLog("删除违纪记录：" + studentNo + " " + studentName);
                message = "删除违纪记录成功";
                return true;
            }

            message = "删除违纪记录失败";
            return false;
        }

        public static DataTable GetStatistics()
        {
            return ViolationDAL.GetStatistics();
        }

        private static bool ValidateRecord(ViolationRecord record, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(record.StudentNo))
            {
                message = "学号不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.StudentName))
            {
                message = "姓名不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.RoomNo))
            {
                message = "宿舍号不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.ViolationType))
            {
                message = "请选择违纪类型";
                return false;
            }

            if (record.ScoreDeduct < 0)
            {
                message = "扣分值不能小于 0";
                return false;
            }

            return true;
        }

        private static void AddLog(string operation)
        {
            UserService.AddLog(
                UserService.CurrentUser == null ? 0 : UserService.CurrentUser.Id,
                UserService.CurrentUser == null ? "未知用户" : UserService.CurrentUser.Username,
                operation
            );
        }
    }
}
