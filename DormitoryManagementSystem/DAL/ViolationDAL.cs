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
    public static class ViolationDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    id,
                    student_no,
                    student_name,
                    room_no,
                    violation_type,
                    violation_time,
                    score_deduct,
                    handler,
                    result,
                    remark,
                    created_at
                FROM violation_records
                ORDER BY violation_time DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    id,
                    student_no,
                    student_name,
                    room_no,
                    violation_type,
                    violation_time,
                    score_deduct,
                    handler,
                    result,
                    remark,
                    created_at
                FROM violation_records
                WHERE student_no LIKE @keyword
                   OR student_name LIKE @keyword
                   OR room_no LIKE @keyword
                   OR violation_type LIKE @keyword
                   OR handler LIKE @keyword
                   OR result LIKE @keyword
                   OR remark LIKE @keyword
                ORDER BY violation_time DESC, id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static int Add(ViolationRecord record)
        {
            string sql = @"
                INSERT INTO violation_records
                (
                    student_no,
                    student_name,
                    room_no,
                    violation_type,
                    violation_time,
                    score_deduct,
                    handler,
                    result,
                    remark
                )
                VALUES
                (
                    @student_no,
                    @student_name,
                    @room_no,
                    @violation_type,
                    @violation_time,
                    @score_deduct,
                    @handler,
                    @result,
                    @remark
                );
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@student_no", record.StudentNo),
                new MySqlParameter("@student_name", record.StudentName),
                new MySqlParameter("@room_no", record.RoomNo),
                new MySqlParameter("@violation_type", record.ViolationType),
                new MySqlParameter("@violation_time", record.ViolationTime),
                new MySqlParameter("@score_deduct", record.ScoreDeduct),
                new MySqlParameter("@handler", record.Handler),
                new MySqlParameter("@result", record.Result),
                new MySqlParameter("@remark", record.Remark)
            );
        }

        public static int Update(ViolationRecord record)
        {
            string sql = @"
                UPDATE violation_records
                SET
                    student_no = @student_no,
                    student_name = @student_name,
                    room_no = @room_no,
                    violation_type = @violation_type,
                    violation_time = @violation_time,
                    score_deduct = @score_deduct,
                    handler = @handler,
                    result = @result,
                    remark = @remark
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@student_no", record.StudentNo),
                new MySqlParameter("@student_name", record.StudentName),
                new MySqlParameter("@room_no", record.RoomNo),
                new MySqlParameter("@violation_type", record.ViolationType),
                new MySqlParameter("@violation_time", record.ViolationTime),
                new MySqlParameter("@score_deduct", record.ScoreDeduct),
                new MySqlParameter("@handler", record.Handler),
                new MySqlParameter("@result", record.Result),
                new MySqlParameter("@remark", record.Remark),
                new MySqlParameter("@id", record.Id)
            );
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM violation_records WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static DataTable GetStatistics()
        {
            string sql = @"
                SELECT
                    student_no AS 学号,
                    student_name AS 姓名,
                    room_no AS 宿舍号,
                    COUNT(*) AS 违纪次数,
                    SUM(score_deduct) AS 扣分总数,
                    MAX(violation_time) AS 最近违纪时间
                FROM violation_records
                GROUP BY student_no, student_name, room_no
                ORDER BY 违纪次数 DESC, 扣分总数 DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }
    }
}