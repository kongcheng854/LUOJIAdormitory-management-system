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
    public static class TransferService
    {
        public static DataTable Search(string keyword)
        {
            if (UserService.CurrentUser == null)
            {
                return new DataTable();
            }

            if (UserService.CurrentUser.Role == "学生")
            {
                int studentId;
                string studentNo;
                string studentName;
                string message;

                bool ok = AccommodationService.GetCurrentStudentBasicInfo(
                    out studentId,
                    out studentNo,
                    out studentName,
                    out message
                );

                if (!ok)
                {
                    return new DataTable();
                }

                return TransferDAL.GetByStudentId(studentId);
            }

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return TransferDAL.GetAll();
            }

            return TransferDAL.Search(keyword.Trim());
        }

        public static bool AddApplication(int targetBedId, string reason, out string message)
        {
            message = "";

            if (UserService.CurrentUser == null)
            {
                message = "当前未登录";
                return false;
            }

            if (UserService.CurrentUser.Role != "学生")
            {
                message = "只有学生可以提交调宿申请";
                return false;
            }

            int studentId;
            string studentNo;
            string studentName;

            bool ok = AccommodationService.GetCurrentStudentBasicInfo(
                out studentId,
                out studentNo,
                out studentName,
                out message
            );

            if (!ok)
            {
                return false;
            }

            if (targetBedId <= 0)
            {
                message = "请选择目标床位";
                return false;
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                message = "请填写调宿原因";
                return false;
            }

            if (TransferDAL.HasPendingApplication(studentId))
            {
                message = "你已经有一条待审核调宿申请，不能重复提交";
                return false;
            }

            TransferApplication app = new TransferApplication();
            app.StudentId = studentId;
            app.StudentNo = studentNo;
            app.StudentName = studentName;
            app.CurrentBedId = AccommodationService.GetCurrentBedId(studentId);
            app.TargetBedId = targetBedId;
            app.Reason = reason.Trim();

            int rows = TransferDAL.Add(app);

            if (rows > 0)
            {
                AddLog("提交调宿申请：" + studentNo + " " + studentName);
                message = "调宿申请提交成功，等待审核";
                return true;
            }

            message = "调宿申请提交失败";
            return false;
        }

        public static bool ReviewApplication(int applicationId, string status, string reviewRemark, out string message)
        {
            message = "";

            if (UserService.CurrentUser == null)
            {
                message = "当前未登录";
                return false;
            }

            if (
                UserService.CurrentUser.Role != "系统管理员" &&
                UserService.CurrentUser.Role != "宿管人员" &&
                UserService.CurrentUser.Role != "辅导员"
            )
            {
                message = "当前用户无权限审核调宿申请";
                return false;
            }

            if (applicationId <= 0)
            {
                message = "请先选择要审核的调宿申请";
                return false;
            }

            if (status != "已通过" && status != "已驳回")
            {
                message = "审核状态只能选择已通过或已驳回";
                return false;
            }

            string reviewer = UserService.CurrentUser.RealName;

            int result = TransferDAL.Review(applicationId, status, reviewer, reviewRemark);

            if (result == 1)
            {
                AddLog("审核调宿申请，编号：" + applicationId + "，结果：" + status);
                message = "调宿申请审核成功";
                return true;
            }

            if (result == -1)
            {
                message = "目标床位已经被占用或不可用，无法通过申请";
                return false;
            }

            message = "审核失败：申请不存在或已经审核过";
            return false;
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