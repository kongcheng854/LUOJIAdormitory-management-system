using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace DormitoryManagementSystem.DAL
{
    public static class AccommodationDAL
    {
        public static DataTable GetStudentByRealName(string realName)
        {
            string sql = @"
                SELECT id, student_no, name, gender, class_name, major, phone
                FROM students
                WHERE name = @name
                LIMIT 1;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@name", realName)
            );
        }

        public static DataTable GetAccommodationByStudentId(int studentId)
        {
            string sql = @"
                SELECT
                    s.student_no AS 学号,
                    s.name AS 姓名,
                    s.gender AS 性别,
                    s.class_name AS 班级,
                    s.major AS 专业,
                    bu.building_no AS 楼栋编号,
                    bu.building_name AS 楼栋名称,
                    r.room_no AS 房间号,
                    r.floor_no AS 楼层,
                    be.bed_no AS 床位号,
                    be.status AS 床位状态
                FROM students s
                LEFT JOIN beds be ON s.id = be.student_id
                LEFT JOIN rooms r ON be.room_id = r.id
                LEFT JOIN buildings bu ON r.building_id = bu.id
                WHERE s.id = @student_id;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@student_id", studentId)
            );
        }

        public static DataTable QueryAllAccommodation(string keyword)
        {
            string sql = @"
                SELECT
                    s.id AS student_id,
                    s.student_no AS 学号,
                    s.name AS 姓名,
                    s.gender AS 性别,
                    s.class_name AS 班级,
                    s.major AS 专业,
                    s.phone AS 联系电话,
                    IFNULL(bu.building_name, '未分配') AS 楼栋名称,
                    IFNULL(r.room_no, '未分配') AS 房间号,
                    IFNULL(be.bed_no, '未分配') AS 床位号,
                    IFNULL(be.status, '未分配') AS 床位状态
                FROM students s
                LEFT JOIN beds be ON s.id = be.student_id
                LEFT JOIN rooms r ON be.room_id = r.id
                LEFT JOIN buildings bu ON r.building_id = bu.id
                WHERE s.student_no LIKE @keyword
                   OR s.name LIKE @keyword
                   OR s.class_name LIKE @keyword
                   OR s.major LIKE @keyword
                   OR bu.building_name LIKE @keyword
                   OR r.room_no LIKE @keyword
                ORDER BY s.student_no;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static object GetCurrentBedIdByStudentId(int studentId)
        {
            string sql = @"
                SELECT id
                FROM beds
                WHERE student_id = @student_id
                LIMIT 1;
            ";

            return DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@student_id", studentId)
            );
        }

        public static DataTable GetFreeBeds()
        {
            string sql = @"
                SELECT
                    be.id,
                    CONCAT(bu.building_name, '-', r.room_no, '-', be.bed_no) AS bed_name
                FROM beds be
                INNER JOIN rooms r ON be.room_id = r.id
                INNER JOIN buildings bu ON r.building_id = bu.id
                WHERE be.status = '空闲'
                  AND be.student_id IS NULL
                ORDER BY bu.building_no, r.room_no, be.bed_no;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }
    }
}