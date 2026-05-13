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
    public static class StudentDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    id,
                    student_no,
                    name,
                    gender,
                    class_name,
                    major,
                    phone,
                    emergency_contact,
                    home_address,
                    created_at
                FROM students
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    id,
                    student_no,
                    name,
                    gender,
                    class_name,
                    major,
                    phone,
                    emergency_contact,
                    home_address,
                    created_at
                FROM students
                WHERE student_no LIKE @keyword
                   OR name LIKE @keyword
                   OR class_name LIKE @keyword
                   OR major LIKE @keyword
                   OR phone LIKE @keyword
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static bool ExistsStudentNo(string studentNo, int exceptId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM students
                WHERE student_no = @student_no
                  AND id <> @id;
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@student_no", studentNo),
                new MySqlParameter("@id", exceptId)
            );

            int count = int.Parse(result.ToString());

            return count > 0;
        }

        public static int Add(Student student)
        {
            string sql = @"
                INSERT INTO students
                (
                    student_no,
                    name,
                    gender,
                    class_name,
                    major,
                    phone,
                    emergency_contact,
                    home_address
                )
                VALUES
                (
                    @student_no,
                    @name,
                    @gender,
                    @class_name,
                    @major,
                    @phone,
                    @emergency_contact,
                    @home_address
                );
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@student_no", student.StudentNo),
                new MySqlParameter("@name", student.Name),
                new MySqlParameter("@gender", student.Gender),
                new MySqlParameter("@class_name", student.ClassName),
                new MySqlParameter("@major", student.Major),
                new MySqlParameter("@phone", student.Phone),
                new MySqlParameter("@emergency_contact", student.EmergencyContact),
                new MySqlParameter("@home_address", student.HomeAddress)
            );
        }

        public static int Update(Student student)
        {
            string sql = @"
                UPDATE students
                SET
                    student_no = @student_no,
                    name = @name,
                    gender = @gender,
                    class_name = @class_name,
                    major = @major,
                    phone = @phone,
                    emergency_contact = @emergency_contact,
                    home_address = @home_address
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@student_no", student.StudentNo),
                new MySqlParameter("@name", student.Name),
                new MySqlParameter("@gender", student.Gender),
                new MySqlParameter("@class_name", student.ClassName),
                new MySqlParameter("@major", student.Major),
                new MySqlParameter("@phone", student.Phone),
                new MySqlParameter("@emergency_contact", student.EmergencyContact),
                new MySqlParameter("@home_address", student.HomeAddress),
                new MySqlParameter("@id", student.Id)
            );
        }

        public static int Delete(int id)
        {
            string sql = @"
                DELETE FROM students
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }
    }
}