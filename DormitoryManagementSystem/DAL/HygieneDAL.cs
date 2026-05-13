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
    public static class HygieneDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    id,
                    room_no,
                    check_date,
                    score,
                    inspector,
                    remark,
                    created_at
                FROM hygiene_records
                ORDER BY check_date DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    id,
                    room_no,
                    check_date,
                    score,
                    inspector,
                    remark,
                    created_at
                FROM hygiene_records
                WHERE room_no LIKE @keyword
                   OR inspector LIKE @keyword
                   OR remark LIKE @keyword
                ORDER BY check_date DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static int Add(HygieneRecord record)
        {
            string sql = @"
                INSERT INTO hygiene_records
                (
                    room_no,
                    check_date,
                    score,
                    inspector,
                    remark
                )
                VALUES
                (
                    @room_no,
                    @check_date,
                    @score,
                    @inspector,
                    @remark
                );
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@room_no", record.RoomNo),
                new MySqlParameter("@check_date", record.CheckDate),
                new MySqlParameter("@score", record.Score),
                new MySqlParameter("@inspector", record.Inspector),
                new MySqlParameter("@remark", record.Remark)
            );
        }

        public static int Update(HygieneRecord record)
        {
            string sql = @"
                UPDATE hygiene_records
                SET
                    room_no = @room_no,
                    check_date = @check_date,
                    score = @score,
                    inspector = @inspector,
                    remark = @remark
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@room_no", record.RoomNo),
                new MySqlParameter("@check_date", record.CheckDate),
                new MySqlParameter("@score", record.Score),
                new MySqlParameter("@inspector", record.Inspector),
                new MySqlParameter("@remark", record.Remark),
                new MySqlParameter("@id", record.Id)
            );
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM hygiene_records WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static DataTable GetStatistics()
        {
            string sql = @"
                SELECT
                    room_no AS 宿舍号,
                    COUNT(*) AS 检查次数,
                    ROUND(AVG(score), 1) AS 平均分,
                    MAX(score) AS 最高分,
                    MIN(score) AS 最低分
                FROM hygiene_records
                GROUP BY room_no
                ORDER BY 平均分 DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }
    }
}
