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
    public static class HygieneService
    {
        public static DataTable GetAll()
        {
            return HygieneDAL.GetAll();
        }

        public static DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return HygieneDAL.GetAll();
            }

            return HygieneDAL.Search(keyword.Trim());
        }

        public static bool Add(HygieneRecord record, out string message)
        {
            message = "";

            if (!ValidateRecord(record, out message))
            {
                return false;
            }

            int rows = HygieneDAL.Add(record);

            if (rows > 0)
            {
                AddLog("新增卫生检查记录：" + record.RoomNo + "，分数：" + record.Score);
                message = "新增卫生检查记录成功";
                return true;
            }

            message = "新增卫生检查记录失败";
            return false;
        }

        public static bool Update(HygieneRecord record, out string message)
        {
            message = "";

            if (record.Id <= 0)
            {
                message = "请先选择要修改的卫生检查记录";
                return false;
            }

            if (!ValidateRecord(record, out message))
            {
                return false;
            }

            int rows = HygieneDAL.Update(record);

            if (rows > 0)
            {
                AddLog("修改卫生检查记录：" + record.RoomNo + "，分数：" + record.Score);
                message = "修改卫生检查记录成功";
                return true;
            }

            message = "修改卫生检查记录失败";
            return false;
        }

        public static bool Delete(int id, string roomNo, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的卫生检查记录";
                return false;
            }

            int rows = HygieneDAL.Delete(id);

            if (rows > 0)
            {
                AddLog("删除卫生检查记录：" + roomNo);
                message = "删除卫生检查记录成功";
                return true;
            }

            message = "删除卫生检查记录失败";
            return false;
        }

        public static DataTable GetStatistics()
        {
            return HygieneDAL.GetStatistics();
        }

        private static bool ValidateRecord(HygieneRecord record, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(record.RoomNo))
            {
                message = "宿舍号不能为空";
                return false;
            }

            if (record.Score < 0 || record.Score > 100)
            {
                message = "卫生评分必须在 0 到 100 之间";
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