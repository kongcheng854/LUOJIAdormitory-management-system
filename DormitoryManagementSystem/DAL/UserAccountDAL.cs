using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace DormitoryManagementSystem.DAL
{
    public static class UserAccountDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    id,
                    username,
                    real_name,
                    role,
                    status,
                    manage_building_id,
                    created_at
                FROM users
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    id,
                    username,
                    real_name,
                    role,
                    status,
                    manage_building_id,
                    created_at
                FROM users
                WHERE username LIKE @keyword
                   OR real_name LIKE @keyword
                   OR role LIKE @keyword
                   OR status LIKE @keyword
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static bool ExistsUsername(string username, int exceptId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM users
                WHERE username = @username
                  AND id <> @id;
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@username", username),
                new MySqlParameter("@id", exceptId)
            );

            return Convert.ToInt32(result) > 0;
        }

        public static int Add(UserAccount account, string passwordHash)
        {
            string sql = @"
                INSERT INTO users
                (
                    username,
                    password_hash,
                    role,
                    real_name,
                    status,
                    manage_building_id
                )
                VALUES
                (
                    @username,
                    @password_hash,
                    @role,
                    @real_name,
                    @status,
                    @manage_building_id
                );
            ";

            object buildingIdValue;

            if (account.ManageBuildingId.HasValue)
            {
                buildingIdValue = account.ManageBuildingId.Value;
            }
            else
            {
                buildingIdValue = DBNull.Value;
            }

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@username", account.Username),
                new MySqlParameter("@password_hash", passwordHash),
                new MySqlParameter("@role", account.Role),
                new MySqlParameter("@real_name", account.RealName),
                new MySqlParameter("@status", account.Status),
                new MySqlParameter("@manage_building_id", buildingIdValue)
            );
        }

        public static int Update(UserAccount account)
        {
            string sql = @"
                UPDATE users
                SET
                    username = @username,
                    role = @role,
                    real_name = @real_name,
                    status = @status,
                    manage_building_id = @manage_building_id
                WHERE id = @id;
            ";

            object buildingIdValue;

            if (account.ManageBuildingId.HasValue)
            {
                buildingIdValue = account.ManageBuildingId.Value;
            }
            else
            {
                buildingIdValue = DBNull.Value;
            }

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@username", account.Username),
                new MySqlParameter("@role", account.Role),
                new MySqlParameter("@real_name", account.RealName),
                new MySqlParameter("@status", account.Status),
                new MySqlParameter("@manage_building_id", buildingIdValue),
                new MySqlParameter("@id", account.Id)
            );
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM users WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static int ResetPassword(int id, string passwordHash)
        {
            string sql = @"
                UPDATE users
                SET password_hash = @password_hash
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@password_hash", passwordHash),
                new MySqlParameter("@id", id)
            );
        }

        public static object GetPasswordHash(int id)
        {
            string sql = @"
                SELECT password_hash
                FROM users
                WHERE id = @id
                LIMIT 1;
            ";

            return DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static int ChangePassword(int id, string newPasswordHash)
        {
            string sql = @"
                UPDATE users
                SET password_hash = @password_hash
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@password_hash", newPasswordHash),
                new MySqlParameter("@id", id)
            );
        }

        public static DataTable GetStudentInfoByName(string realName)
        {
            string sql = @"
                SELECT
                    student_no AS 学号,
                    name AS 姓名,
                    gender AS 性别,
                    class_name AS 班级,
                    major AS 专业,
                    phone AS 联系电话,
                    emergency_contact AS 紧急联系人,
                    home_address AS 家庭住址,
                    created_at AS 创建时间
                FROM students
                WHERE name = @name
                LIMIT 1;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@name", realName)
            );
        }
    }
}