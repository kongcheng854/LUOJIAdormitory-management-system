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
    public static class TransferDAL
    {
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT
                    ta.id,
                    ta.student_id,
                    ta.student_no,
                    ta.student_name,
                    ta.current_bed_id,
                    ta.target_bed_id,
                    CONCAT(cb.building_name, '-', cr.room_no, '-', cbe.bed_no) AS current_bed_name,
                    CONCAT(tb.building_name, '-', tr.room_no, '-', tbe.bed_no) AS target_bed_name,
                    ta.reason,
                    ta.status,
                    ta.reviewer,
                    ta.review_remark,
                    ta.created_at,
                    ta.reviewed_at
                FROM transfer_applications ta
                LEFT JOIN beds cbe ON ta.current_bed_id = cbe.id
                LEFT JOIN rooms cr ON cbe.room_id = cr.id
                LEFT JOIN buildings cb ON cr.building_id = cb.id
                INNER JOIN beds tbe ON ta.target_bed_id = tbe.id
                INNER JOIN rooms tr ON tbe.room_id = tr.id
                INNER JOIN buildings tb ON tr.building_id = tb.id
                ORDER BY ta.created_at DESC, ta.id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable Search(string keyword)
        {
            string sql = @"
                SELECT
                    ta.id,
                    ta.student_id,
                    ta.student_no,
                    ta.student_name,
                    ta.current_bed_id,
                    ta.target_bed_id,
                    CONCAT(cb.building_name, '-', cr.room_no, '-', cbe.bed_no) AS current_bed_name,
                    CONCAT(tb.building_name, '-', tr.room_no, '-', tbe.bed_no) AS target_bed_name,
                    ta.reason,
                    ta.status,
                    ta.reviewer,
                    ta.review_remark,
                    ta.created_at,
                    ta.reviewed_at
                FROM transfer_applications ta
                LEFT JOIN beds cbe ON ta.current_bed_id = cbe.id
                LEFT JOIN rooms cr ON cbe.room_id = cr.id
                LEFT JOIN buildings cb ON cr.building_id = cb.id
                INNER JOIN beds tbe ON ta.target_bed_id = tbe.id
                INNER JOIN rooms tr ON tbe.room_id = tr.id
                INNER JOIN buildings tb ON tr.building_id = tb.id
                WHERE ta.student_no LIKE @keyword
                   OR ta.student_name LIKE @keyword
                   OR ta.status LIKE @keyword
                   OR ta.reason LIKE @keyword
                   OR ta.reviewer LIKE @keyword
                ORDER BY ta.created_at DESC, ta.id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static DataTable GetByStudentId(int studentId)
        {
            string sql = @"
                SELECT
                    ta.id,
                    ta.student_id,
                    ta.student_no,
                    ta.student_name,
                    ta.current_bed_id,
                    ta.target_bed_id,
                    CONCAT(cb.building_name, '-', cr.room_no, '-', cbe.bed_no) AS current_bed_name,
                    CONCAT(tb.building_name, '-', tr.room_no, '-', tbe.bed_no) AS target_bed_name,
                    ta.reason,
                    ta.status,
                    ta.reviewer,
                    ta.review_remark,
                    ta.created_at,
                    ta.reviewed_at
                FROM transfer_applications ta
                LEFT JOIN beds cbe ON ta.current_bed_id = cbe.id
                LEFT JOIN rooms cr ON cbe.room_id = cr.id
                LEFT JOIN buildings cb ON cr.building_id = cb.id
                INNER JOIN beds tbe ON ta.target_bed_id = tbe.id
                INNER JOIN rooms tr ON tbe.room_id = tr.id
                INNER JOIN buildings tb ON tr.building_id = tb.id
                WHERE ta.student_id = @student_id
                ORDER BY ta.created_at DESC, ta.id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@student_id", studentId)
            );
        }

        public static bool HasPendingApplication(int studentId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM transfer_applications
                WHERE student_id = @student_id
                  AND status = '待审核';
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@student_id", studentId)
            );

            return Convert.ToInt32(result) > 0;
        }

        public static int Add(TransferApplication app)
        {
            string sql = @"
                INSERT INTO transfer_applications
                (
                    student_id,
                    student_no,
                    student_name,
                    current_bed_id,
                    target_bed_id,
                    reason,
                    status
                )
                VALUES
                (
                    @student_id,
                    @student_no,
                    @student_name,
                    @current_bed_id,
                    @target_bed_id,
                    @reason,
                    '待审核'
                );
            ";

            object currentBedValue;

            if (app.CurrentBedId.HasValue)
            {
                currentBedValue = app.CurrentBedId.Value;
            }
            else
            {
                currentBedValue = DBNull.Value;
            }

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@student_id", app.StudentId),
                new MySqlParameter("@student_no", app.StudentNo),
                new MySqlParameter("@student_name", app.StudentName),
                new MySqlParameter("@current_bed_id", currentBedValue),
                new MySqlParameter("@target_bed_id", app.TargetBedId),
                new MySqlParameter("@reason", app.Reason)
            );
        }

        public static DataTable GetApplicationById(int id)
        {
            string sql = @"
                SELECT *
                FROM transfer_applications
                WHERE id = @id
                LIMIT 1;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static int Review(int applicationId, string status, string reviewer, string reviewRemark)
        {
            MySqlConnection conn = DbHelper.GetConnection();
            MySqlTransaction trans = null;

            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                string selectSql = @"
                    SELECT id, student_id, current_bed_id, target_bed_id, status
                    FROM transfer_applications
                    WHERE id = @id
                    LIMIT 1;
                ";

                MySqlCommand selectCmd = new MySqlCommand(selectSql, conn, trans);
                selectCmd.Parameters.AddWithValue("@id", applicationId);

                MySqlDataReader reader = selectCmd.ExecuteReader();

                if (!reader.Read())
                {
                    reader.Close();
                    selectCmd.Dispose();
                    trans.Rollback();
                    return 0;
                }

                int studentId = Convert.ToInt32(reader["student_id"]);
                object currentBedObj = reader["current_bed_id"];
                int targetBedId = Convert.ToInt32(reader["target_bed_id"]);
                string oldStatus = reader["status"].ToString();

                reader.Close();
                selectCmd.Dispose();

                if (oldStatus != "待审核")
                {
                    trans.Rollback();
                    return 0;
                }

                string updateAppSql = @"
                    UPDATE transfer_applications
                    SET status = @status,
                        reviewer = @reviewer,
                        review_remark = @review_remark,
                        reviewed_at = NOW()
                    WHERE id = @id;
                ";

                MySqlCommand updateAppCmd = new MySqlCommand(updateAppSql, conn, trans);
                updateAppCmd.Parameters.AddWithValue("@status", status);
                updateAppCmd.Parameters.AddWithValue("@reviewer", reviewer);
                updateAppCmd.Parameters.AddWithValue("@review_remark", reviewRemark);
                updateAppCmd.Parameters.AddWithValue("@id", applicationId);
                updateAppCmd.ExecuteNonQuery();
                updateAppCmd.Dispose();

                if (status == "已通过")
                {
                    string checkTargetSql = @"
                        SELECT COUNT(*)
                        FROM beds
                        WHERE id = @target_bed_id
                          AND status = '空闲'
                          AND student_id IS NULL;
                    ";

                    MySqlCommand checkCmd = new MySqlCommand(checkTargetSql, conn, trans);
                    checkCmd.Parameters.AddWithValue("@target_bed_id", targetBedId);
                    int freeCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                    checkCmd.Dispose();

                    if (freeCount <= 0)
                    {
                        trans.Rollback();
                        return -1;
                    }

                    if (currentBedObj != null && currentBedObj != DBNull.Value)
                    {
                        int currentBedId = Convert.ToInt32(currentBedObj);

                        string clearOldSql = @"
                            UPDATE beds
                            SET student_id = NULL,
                                status = '空闲'
                            WHERE id = @current_bed_id;
                        ";

                        MySqlCommand clearOldCmd = new MySqlCommand(clearOldSql, conn, trans);
                        clearOldCmd.Parameters.AddWithValue("@current_bed_id", currentBedId);
                        clearOldCmd.ExecuteNonQuery();
                        clearOldCmd.Dispose();
                    }

                    string setNewSql = @"
                        UPDATE beds
                        SET student_id = @student_id,
                            status = '已入住'
                        WHERE id = @target_bed_id;
                    ";

                    MySqlCommand setNewCmd = new MySqlCommand(setNewSql, conn, trans);
                    setNewCmd.Parameters.AddWithValue("@student_id", studentId);
                    setNewCmd.Parameters.AddWithValue("@target_bed_id", targetBedId);
                    setNewCmd.ExecuteNonQuery();
                    setNewCmd.Dispose();
                }

                trans.Commit();
                return 1;
            }
            catch
            {
                if (trans != null)
                {
                    trans.Rollback();
                }

                throw;
            }
            finally
            {
                if (trans != null)
                {
                    trans.Dispose();
                }

                conn.Dispose();
            }
        }
    }
}