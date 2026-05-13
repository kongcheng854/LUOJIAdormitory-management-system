using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using DormitoryManagementSystem.Models;
using DormitoryManagementSystem.Utils;
using System;
using System.Data;

namespace DormitoryManagementSystem.BLL
{
    public static class UserAccountService
    {
        public static DataTable GetAll()
        {
            return UserAccountDAL.GetAll();
        }

        public static DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return UserAccountDAL.GetAll();
            }

            return UserAccountDAL.Search(keyword.Trim());
        }

        public static bool Add(UserAccount account, out string message)
        {
            message = "";

            if (!CanManageUsers())
            {
                message = "当前用户无权限管理账号";
                return false;
            }

            if (!ValidateAccount(account, out message))
            {
                return false;
            }

            if (UserAccountDAL.ExistsUsername(account.Username, 0))
            {
                message = "账号名已经存在";
                return false;
            }

            string passwordHash = PasswordHelper.ToSha256("123456");

            int rows = UserAccountDAL.Add(account, passwordHash);

            if (rows > 0)
            {
                AddLog("新增用户账号：" + account.Username + "，角色：" + account.Role);
                message = "新增账号成功，初始密码为：123456";
                return true;
            }

            message = "新增账号失败";
            return false;
        }

        public static bool Update(UserAccount account, out string message)
        {
            message = "";

            if (!CanManageUsers())
            {
                message = "当前用户无权限管理账号";
                return false;
            }

            if (account.Id <= 0)
            {
                message = "请先选择要修改的账号";
                return false;
            }

            if (!ValidateAccount(account, out message))
            {
                return false;
            }

            if (UserAccountDAL.ExistsUsername(account.Username, account.Id))
            {
                message = "账号名已经被其他用户使用";
                return false;
            }

            int rows = UserAccountDAL.Update(account);

            if (rows > 0)
            {
                AddLog("修改用户账号：" + account.Username);
                message = "修改账号成功";
                return true;
            }

            message = "修改账号失败";
            return false;
        }

        public static bool Delete(int id, string username, out string message)
        {
            message = "";

            if (!CanManageUsers())
            {
                message = "当前用户无权限管理账号";
                return false;
            }

            if (id <= 0)
            {
                message = "请先选择要删除的账号";
                return false;
            }

            if (username == "admin")
            {
                message = "系统管理员 admin 账号不允许删除";
                return false;
            }

            if (UserService.CurrentUser != null && UserService.CurrentUser.Id == id)
            {
                message = "不能删除当前正在登录的账号";
                return false;
            }

            int rows = UserAccountDAL.Delete(id);

            if (rows > 0)
            {
                AddLog("删除用户账号：" + username);
                message = "删除账号成功";
                return true;
            }

            message = "删除账号失败";
            return false;
        }

        public static bool ResetPassword(int id, string username, out string message)
        {
            message = "";

            if (!CanManageUsers())
            {
                message = "当前用户无权限管理账号";
                return false;
            }

            if (id <= 0)
            {
                message = "请先选择要重置密码的账号";
                return false;
            }

            string passwordHash = PasswordHelper.ToSha256("123456");

            int rows = UserAccountDAL.ResetPassword(id, passwordHash);

            if (rows > 0)
            {
                AddLog("重置用户密码：" + username);
                message = "密码重置成功，新密码为：123456";
                return true;
            }

            message = "密码重置失败";
            return false;
        }

        public static bool ChangeCurrentPassword(string oldPassword, string newPassword, string confirmPassword, out string message)
        {
            message = "";

            if (UserService.CurrentUser == null)
            {
                message = "当前未登录";
                return false;
            }

            if (string.IsNullOrWhiteSpace(oldPassword))
            {
                message = "请输入原密码";
                return false;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                message = "请输入新密码";
                return false;
            }

            if (newPassword.Length < 6)
            {
                message = "新密码长度不能少于 6 位";
                return false;
            }

            if (newPassword != confirmPassword)
            {
                message = "两次输入的新密码不一致";
                return false;
            }

            object dbHashObj = UserAccountDAL.GetPasswordHash(UserService.CurrentUser.Id);

            if (dbHashObj == null || dbHashObj == DBNull.Value)
            {
                message = "账号不存在";
                return false;
            }

            string dbHash = dbHashObj.ToString();
            string oldHash = PasswordHelper.ToSha256(oldPassword);

            if (dbHash != oldHash)
            {
                message = "原密码错误";
                return false;
            }

            string newHash = PasswordHelper.ToSha256(newPassword);

            int rows = UserAccountDAL.ChangePassword(UserService.CurrentUser.Id, newHash);

            if (rows > 0)
            {
                AddLog("用户修改自己的密码：" + UserService.CurrentUser.Username);
                message = "密码修改成功，请下次使用新密码登录";
                return true;
            }

            message = "密码修改失败";
            return false;
        }

        public static DataTable GetCurrentStudentInfo()
        {
            if (UserService.CurrentUser == null)
            {
                return new DataTable();
            }

            return UserAccountDAL.GetStudentInfoByName(UserService.CurrentUser.RealName);
        }

        public static bool CanManageUsers()
        {
            if (UserService.CurrentUser == null)
            {
                return false;
            }

            return UserService.CurrentUser.Role == "系统管理员";
        }

        private static bool ValidateAccount(UserAccount account, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(account.Username))
            {
                message = "账号名不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(account.RealName))
            {
                message = "真实姓名不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(account.Role))
            {
                message = "请选择角色";
                return false;
            }

            if (string.IsNullOrWhiteSpace(account.Status))
            {
                message = "请选择账号状态";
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
