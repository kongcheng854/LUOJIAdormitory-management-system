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
    public static class NoticeService
    {
        public static DataTable GetAll()
        {
            return NoticeDAL.GetAll();
        }

        public static DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetNoticesByCurrentRole();
            }

            return NoticeDAL.Search(keyword.Trim());
        }

        public static DataTable GetNoticesByCurrentRole()
        {
            if (UserService.CurrentUser == null)
            {
                return NoticeDAL.GetAll();
            }

            string role = UserService.CurrentUser.Role;

            if (role == "系统管理员")
            {
                return NoticeDAL.GetAll();
            }

            return NoticeDAL.GetByRole(role);
        }

        public static bool Add(Notice notice, out string message)
        {
            message = "";

            if (!CanManageNotice())
            {
                message = "当前用户无权限发布公告";
                return false;
            }

            if (!ValidateNotice(notice, out message))
            {
                return false;
            }

            int rows = NoticeDAL.Add(notice);

            if (rows > 0)
            {
                AddLog("发布公告：" + notice.Title);
                message = "公告发布成功";
                return true;
            }

            message = "公告发布失败";
            return false;
        }

        public static bool Update(Notice notice, out string message)
        {
            message = "";

            if (!CanManageNotice())
            {
                message = "当前用户无权限修改公告";
                return false;
            }

            if (notice.Id <= 0)
            {
                message = "请先选择要修改的公告";
                return false;
            }

            if (!ValidateNotice(notice, out message))
            {
                return false;
            }

            int rows = NoticeDAL.Update(notice);

            if (rows > 0)
            {
                AddLog("修改公告：" + notice.Title);
                message = "公告修改成功";
                return true;
            }

            message = "公告修改失败";
            return false;
        }

        public static bool Delete(int id, string title, out string message)
        {
            message = "";

            if (!CanManageNotice())
            {
                message = "当前用户无权限删除公告";
                return false;
            }

            if (id <= 0)
            {
                message = "请先选择要删除的公告";
                return false;
            }

            int rows = NoticeDAL.Delete(id);

            if (rows > 0)
            {
                AddLog("删除公告：" + title);
                message = "公告删除成功";
                return true;
            }

            message = "公告删除失败";
            return false;
        }

        private static bool ValidateNotice(Notice notice, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(notice.Title))
            {
                message = "公告标题不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(notice.NoticeType))
            {
                message = "请选择公告类型";
                return false;
            }

            if (string.IsNullOrWhiteSpace(notice.TargetScope))
            {
                message = "请选择接收范围";
                return false;
            }

            if (string.IsNullOrWhiteSpace(notice.Content))
            {
                message = "公告内容不能为空";
                return false;
            }

            return true;
        }

        public static bool CanManageNotice()
        {
            if (UserService.CurrentUser == null)
            {
                return false;
            }

            return UserService.CurrentUser.Role == "系统管理员";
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