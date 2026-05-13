using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using DormitoryManagementSystem.Models;
using System.Data;
using System.Text.RegularExpressions;

namespace DormitoryManagementSystem.BLL
{
    public static class RepairService
    {
        public static DataTable GetAll()
        {
            return RepairDAL.GetAll();
        }

        public static DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RepairDAL.GetAll();
            }

            return RepairDAL.Search(keyword.Trim());
        }

        public static bool Add(Repair repair, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(repair.RepairNo))
            {
                repair.RepairNo = GenerateRepairNo();
            }

            if (!ValidateRepair(repair, out message))
            {
                return false;
            }

            while (RepairDAL.ExistsRepairNo(repair.RepairNo))
            {
                repair.RepairNo = GenerateRepairNo();
            }

            int rows = RepairDAL.Add(repair);

            if (rows > 0)
            {
                AddLog("新增报修单：" + repair.RepairNo);
                message = "新增报修成功";
                return true;
            }

            message = "新增报修失败";
            return false;
        }

        public static bool Update(Repair repair, out string message)
        {
            message = "";

            if (repair.Id <= 0)
            {
                message = "请先选择要修改的报修记录";
                return false;
            }

            if (!ValidateRepair(repair, out message))
            {
                return false;
            }

            int rows = RepairDAL.Update(repair);

            if (rows > 0)
            {
                AddLog("修改报修单：" + repair.RepairNo);
                message = "修改报修成功";
                return true;
            }

            message = "修改报修失败";
            return false;
        }

        public static bool Delete(int id, string repairNo, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的报修记录";
                return false;
            }

            int rows = RepairDAL.Delete(id);

            if (rows > 0)
            {
                AddLog("删除报修单：" + repairNo);
                message = "删除报修成功";
                return true;
            }

            message = "删除报修失败";
            return false;
        }

        private static bool ValidateRepair(Repair repair, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(repair.RoomNo))
            {
                message = "宿舍号不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(repair.RepairType))
            {
                message = "请选择报修类型";
                return false;
            }

            if (string.IsNullOrWhiteSpace(repair.Description))
            {
                message = "报修问题描述不能为空";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(repair.ContactPhone))
            {
                Regex regex = new Regex(@"^\d{11}$");

                if (!regex.IsMatch(repair.ContactPhone))
                {
                    message = "联系电话必须是 11 位数字";
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(repair.Status))
            {
                message = "请选择报修状态";
                return false;
            }

            return true;
        }

        private static string GenerateRepairNo()
        {
            return "BX" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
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
