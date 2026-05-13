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
    public static class RepairDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    id,
                    repair_no,
                    student_no,
                    student_name,
                    room_no,
                    repair_type,
                    description,
                    contact_phone,
                    status,
                    handler,
                    result,
                    created_at,
                    updated_at
                FROM repairs
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    id,
                    repair_no,
                    student_no,
                    student_name,
                    room_no,
                    repair_type,
                    description,
                    contact_phone,
                    status,
                    handler,
                    result,
                    created_at,
                    updated_at
                FROM repairs
                WHERE repair_no LIKE @keyword
                   OR student_no LIKE @keyword
                   OR student_name LIKE @keyword
                   OR room_no LIKE @keyword
                   OR repair_type LIKE @keyword
                   OR status LIKE @keyword
                   OR handler LIKE @keyword
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static int Add(Repair repair)
        {
            string sql = @"
                INSERT INTO repairs
                (
                    repair_no,
                    student_no,
                    student_name,
                    room_no,
                    repair_type,
                    description,
                    contact_phone,
                    status,
                    handler,
                    result,
                    updated_at
                )
                VALUES
                (
                    @repair_no,
                    @student_no,
                    @student_name,
                    @room_no,
                    @repair_type,
                    @description,
                    @contact_phone,
                    @status,
                    @handler,
                    @result,
                    NOW()
                );
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@repair_no", repair.RepairNo),
                new MySqlParameter("@student_no", repair.StudentNo),
                new MySqlParameter("@student_name", repair.StudentName),
                new MySqlParameter("@room_no", repair.RoomNo),
                new MySqlParameter("@repair_type", repair.RepairType),
                new MySqlParameter("@description", repair.Description),
                new MySqlParameter("@contact_phone", repair.ContactPhone),
                new MySqlParameter("@status", repair.Status),
                new MySqlParameter("@handler", repair.Handler),
                new MySqlParameter("@result", repair.Result)
            );
        }

        public static int Update(Repair repair)
        {
            string sql = @"
                UPDATE repairs
                SET
                    student_no = @student_no,
                    student_name = @student_name,
                    room_no = @room_no,
                    repair_type = @repair_type,
                    description = @description,
                    contact_phone = @contact_phone,
                    status = @status,
                    handler = @handler,
                    result = @result,
                    updated_at = NOW()
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@student_no", repair.StudentNo),
                new MySqlParameter("@student_name", repair.StudentName),
                new MySqlParameter("@room_no", repair.RoomNo),
                new MySqlParameter("@repair_type", repair.RepairType),
                new MySqlParameter("@description", repair.Description),
                new MySqlParameter("@contact_phone", repair.ContactPhone),
                new MySqlParameter("@status", repair.Status),
                new MySqlParameter("@handler", repair.Handler),
                new MySqlParameter("@result", repair.Result),
                new MySqlParameter("@id", repair.Id)
            );
        }

        public static int Delete(int id)
        {
            string sql = "DELETE FROM repairs WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static bool ExistsRepairNo(string repairNo)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM repairs
                WHERE repair_no = @repair_no;
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@repair_no", repairNo)
            );

            return Convert.ToInt32(result) > 0;
        }
    }
}