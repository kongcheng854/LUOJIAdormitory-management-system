using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using DormitoryManagementSystem.Models;
using DormitoryManagementSystem.Utils;
using MySql.Data.MySqlClient;
using System.Data;

namespace DormitoryManagementSystem.BLL
{
    public static class UserService
    {
        public static UserInfo CurrentUser { get; private set; }

        public static bool Login(string username, string password, string selectedRole, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                message = "请输入用户名";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                message = "请输入密码";
                return false;
            }

            if (string.IsNullOrWhiteSpace(selectedRole))
            {
                message = "请选择用户角色";
                return false;
            }

            string sql = @"
                SELECT id, username, password_hash, role, real_name, status, manage_building_id
                FROM users
                WHERE username = @username
                LIMIT 1;
            ";

            DataTable table = DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@username", username)
            );

            if (table.Rows.Count == 0)
            {
                message = "用户名或密码错误";
                return false;
            }

            DataRow row = table.Rows[0];

            string dbPasswordHash = row["password_hash"].ToString();
            string dbRole = row["role"].ToString();
            string dbStatus = row["status"].ToString();

            if (dbStatus != "启用")
            {
                message = "该账号已停用，请联系管理员";
                return false;
            }

            string inputPasswordHash = PasswordHelper.ToSha256(password);

            if (dbPasswordHash != inputPasswordHash)
            {
                message = "用户名或密码错误";
                return false;
            }

            if (dbRole != selectedRole)
            {
                message = "选择的角色与账号角色不匹配";
                return false;
            }

            UserInfo user = new UserInfo();
            user.Id = Convert.ToInt32(row["id"]);
            user.Username = row["username"].ToString();
            user.RealName = row["real_name"].ToString();
            user.Role = dbRole;
            user.Status = dbStatus;

            if (row["manage_building_id"] == DBNull.Value)
            {
                user.ManageBuildingId = null;
            }
            else
            {
                user.ManageBuildingId = Convert.ToInt32(row["manage_building_id"]);
            }

            CurrentUser = user;

            AddLog(CurrentUser.Id, CurrentUser.Username, "用户登录系统");

            message = "登录成功";
            return true;
        }

        public static void Logout()
        {
            if (CurrentUser != null)
            {
                AddLog(CurrentUser.Id, CurrentUser.Username, "用户退出系统");
            }

            CurrentUser = null;
        }

        public static bool ExistsUsername(string username)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM users
        WHERE username = @username;
    ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@username", username)
            );

            int count = Convert.ToInt32(result);

            return count > 0;
        }

        public static bool CreateInitialAccount(string username, string realName, string role, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                message = "账号名不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(realName))
            {
                message = "真实姓名不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(role))
            {
                message = "角色不能为空";
                return false;
            }

            if (ExistsUsername(username))
            {
                message = "账号已存在：" + username;
                return false;
            }

            string defaultPasswordHash = PasswordHelper.ToSha256("123456");

            string sql = @"
        INSERT INTO users(username, password_hash, role, real_name, status)
        VALUES(@username, @password_hash, @role, @real_name, '启用');
    ";

            int rows = DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@username", username),
                new MySqlParameter("@password_hash", defaultPasswordHash),
                new MySqlParameter("@role", role),
                new MySqlParameter("@real_name", realName)
            );

            if (rows > 0)
            {
                message = "初始账号创建成功，账号：" + username + "，初始密码：123456";
                return true;
            }

            message = "初始账号创建失败";
            return false;
        }

        public static bool HasRole(params string[] roles)
        {
            if (CurrentUser == null)
            {
                return false;
            }

            return roles.Contains(CurrentUser.Role);
        }

        public static void AddLog(int? userId, string username, string operation)
        {
            string sql = @"
                INSERT INTO operation_logs(user_id, username, operation)
                VALUES(@user_id, @username, @operation);
            ";

            object userIdValue;

            if (userId.HasValue)
            {
                userIdValue = userId.Value;
            }
            else
            {
                userIdValue = DBNull.Value;
            }

            DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@user_id", userIdValue),
                new MySqlParameter("@username", username),
                new MySqlParameter("@operation", operation)
            );
        }
    }
}