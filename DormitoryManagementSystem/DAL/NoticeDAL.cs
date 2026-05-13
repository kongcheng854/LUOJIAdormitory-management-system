using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace DormitoryManagementSystem.DAL
{
    public static class NoticeDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT
                    id,
                    title,
                    notice_type,
                    target_scope,
                    content,
                    publisher,
                    status,
                    created_at
                FROM notices
                ORDER BY created_at DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT
                    id,
                    title,
                    notice_type,
                    target_scope,
                    content,
                    publisher,
                    status,
                    created_at
                FROM notices
                WHERE title LIKE @keyword
                   OR notice_type LIKE @keyword
                   OR target_scope LIKE @keyword
                   OR content LIKE @keyword
                   OR publisher LIKE @keyword
                   OR status LIKE @keyword
                ORDER BY created_at DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static DataTable GetByRole(string role)
        {
            string sql = @"
                SELECT
                    id,
                    title,
                    notice_type,
                    target_scope,
                    content,
                    publisher,
                    status,
                    created_at
                FROM notices
                WHERE status = '已发布'
                  AND (
                        target_scope = '全体'
                        OR target_scope = @role
                      )
                ORDER BY created_at DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@role", role)
            );
        }

        public static int Add(Notice notice)
        {
            string sql = @"
                INSERT INTO notices
                (
                    title,
                    notice_type,
                    target_scope,
                    content,
                    publisher,
                    status
                )
                VALUES
                (
                    @title,
                    @notice_type,
                    @target_scope,
                    @content,
                    @publisher,
                    @status
                );
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@title", notice.Title),
                new MySqlParameter("@notice_type", notice.NoticeType),
                new MySqlParameter("@target_scope", notice.TargetScope),
                new MySqlParameter("@content", notice.Content),
                new MySqlParameter("@publisher", notice.Publisher),
                new MySqlParameter("@status", notice.Status)
            );
        }

        public static int Update(Notice notice)
        {
            string sql = @"
                UPDATE notices
                SET
                    title = @title,
                    notice_type = @notice_type,
                    target_scope = @target_scope,
                    content = @content,
                    publisher = @publisher,
                    status = @status
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@title", notice.Title),
                new MySqlParameter("@notice_type", notice.NoticeType),
                new MySqlParameter("@target_scope", notice.TargetScope),
                new MySqlParameter("@content", notice.Content),
                new MySqlParameter("@publisher", notice.Publisher),
                new MySqlParameter("@status", notice.Status),
                new MySqlParameter("@id", notice.Id)
            );
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM notices WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }
    }
}