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
    public static class DormitoryDAL
    {
        public static DataTable GetBuildings()
        {
            string sql = @"
                SELECT id, building_no, building_name, floors, area, status, created_at
                FROM buildings
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable SearchBuildings(string keyword)
        {
            string sql = @"
                SELECT id, building_no, building_name, floors, area, status, created_at
                FROM buildings
                WHERE building_no LIKE @keyword
                   OR building_name LIKE @keyword
                   OR area LIKE @keyword
                   OR status LIKE @keyword
                ORDER BY id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static bool ExistsBuildingNo(string buildingNo, int exceptId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM buildings
                WHERE building_no = @building_no
                  AND id <> @id;
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@building_no", buildingNo),
                new MySqlParameter("@id", exceptId)
            );

            return Convert.ToInt32(result) > 0;
        }

        public static int AddBuilding(Building building)
        {
            string sql = @"
                INSERT INTO buildings(building_no, building_name, floors, area, status)
                VALUES(@building_no, @building_name, @floors, @area, @status);
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@building_no", building.BuildingNo),
                new MySqlParameter("@building_name", building.BuildingName),
                new MySqlParameter("@floors", building.Floors),
                new MySqlParameter("@area", building.Area),
                new MySqlParameter("@status", building.Status)
            );
        }

        public static int UpdateBuilding(Building building)
        {
            string sql = @"
                UPDATE buildings
                SET building_no = @building_no,
                    building_name = @building_name,
                    floors = @floors,
                    area = @area,
                    status = @status
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@building_no", building.BuildingNo),
                new MySqlParameter("@building_name", building.BuildingName),
                new MySqlParameter("@floors", building.Floors),
                new MySqlParameter("@area", building.Area),
                new MySqlParameter("@status", building.Status),
                new MySqlParameter("@id", building.Id)
            );
        }

        public static int DeleteBuilding(int id)
        {
            string sql = "DELETE FROM buildings WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static DataTable GetRooms()
        {
            string sql = @"
                SELECT 
                    r.id,
                    r.building_id,
                    bu.building_no,
                    bu.building_name,
                    r.room_no,
                    r.floor_no,
                    r.capacity,
                    r.room_status,
                    COUNT(be.id) AS total_beds,
                    SUM(CASE WHEN be.status = '空闲' THEN 1 ELSE 0 END) AS free_beds,
                    r.created_at
                FROM rooms r
                INNER JOIN buildings bu ON r.building_id = bu.id
                LEFT JOIN beds be ON r.id = be.room_id
                GROUP BY r.id, r.building_id, bu.building_no, bu.building_name,
                         r.room_no, r.floor_no, r.capacity, r.room_status, r.created_at
                ORDER BY r.id DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable SearchRooms(string keyword)
        {
            string sql = @"
                SELECT 
                    r.id,
                    r.building_id,
                    bu.building_no,
                    bu.building_name,
                    r.room_no,
                    r.floor_no,
                    r.capacity,
                    r.room_status,
                    COUNT(be.id) AS total_beds,
                    SUM(CASE WHEN be.status = '空闲' THEN 1 ELSE 0 END) AS free_beds,
                    r.created_at
                FROM rooms r
                INNER JOIN buildings bu ON r.building_id = bu.id
                LEFT JOIN beds be ON r.id = be.room_id
                WHERE bu.building_no LIKE @keyword
                   OR bu.building_name LIKE @keyword
                   OR r.room_no LIKE @keyword
                   OR r.room_status LIKE @keyword
                GROUP BY r.id, r.building_id, bu.building_no, bu.building_name,
                         r.room_no, r.floor_no, r.capacity, r.room_status, r.created_at
                ORDER BY r.id DESC;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static bool ExistsRoomNo(int buildingId, string roomNo, int exceptId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM rooms
                WHERE building_id = @building_id
                  AND room_no = @room_no
                  AND id <> @id;
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@building_id", buildingId),
                new MySqlParameter("@room_no", roomNo),
                new MySqlParameter("@id", exceptId)
            );

            return Convert.ToInt32(result) > 0;
        }

        public static int AddRoomWithBeds(Room room)
        {
            MySqlConnection conn = DbHelper.GetConnection();
            MySqlTransaction trans = null;

            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                string roomSql = @"
                    INSERT INTO rooms(building_id, room_no, floor_no, capacity, room_status)
                    VALUES(@building_id, @room_no, @floor_no, @capacity, @room_status);
                    SELECT LAST_INSERT_ID();
                ";

                MySqlCommand roomCmd = new MySqlCommand(roomSql, conn, trans);
                roomCmd.Parameters.AddWithValue("@building_id", room.BuildingId);
                roomCmd.Parameters.AddWithValue("@room_no", room.RoomNo);
                roomCmd.Parameters.AddWithValue("@floor_no", room.FloorNo);
                roomCmd.Parameters.AddWithValue("@capacity", room.Capacity);
                roomCmd.Parameters.AddWithValue("@room_status", room.RoomStatus);

                int roomId = Convert.ToInt32(roomCmd.ExecuteScalar());
                roomCmd.Dispose();

                for (int i = 1; i <= room.Capacity; i++)
                {
                    string bedSql = @"
                        INSERT INTO beds(room_id, bed_no, status)
                        VALUES(@room_id, @bed_no, '空闲');
                    ";

                    MySqlCommand bedCmd = new MySqlCommand(bedSql, conn, trans);
                    bedCmd.Parameters.AddWithValue("@room_id", roomId);
                    bedCmd.Parameters.AddWithValue("@bed_no", i + "号床");
                    bedCmd.ExecuteNonQuery();
                    bedCmd.Dispose();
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

        public static int UpdateRoom(Room room)
        {
            string sql = @"
                UPDATE rooms
                SET building_id = @building_id,
                    room_no = @room_no,
                    floor_no = @floor_no,
                    capacity = @capacity,
                    room_status = @room_status
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@building_id", room.BuildingId),
                new MySqlParameter("@room_no", room.RoomNo),
                new MySqlParameter("@floor_no", room.FloorNo),
                new MySqlParameter("@capacity", room.Capacity),
                new MySqlParameter("@room_status", room.RoomStatus),
                new MySqlParameter("@id", room.Id)
            );
        }

        public static int DeleteRoom(int id)
        {
            string sql = "DELETE FROM rooms WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static DataTable GetBeds()
        {
            string sql = @"
                SELECT
                    be.id,
                    be.room_id,
                    CONCAT(bu.building_name, '-', r.room_no) AS room_full_name,
                    bu.building_no,
                    r.room_no,
                    be.bed_no,
                    be.status,
                    be.student_id,
                    s.student_no,
                    s.name AS student_name,
                    be.created_at
                FROM beds be
                INNER JOIN rooms r ON be.room_id = r.id
                INNER JOIN buildings bu ON r.building_id = bu.id
                LEFT JOIN students s ON be.student_id = s.id
                ORDER BY bu.building_no, r.room_no, be.bed_no;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable SearchBeds(string keyword)
        {
            string sql = @"
                SELECT
                    be.id,
                    be.room_id,
                    CONCAT(bu.building_name, '-', r.room_no) AS room_full_name,
                    bu.building_no,
                    r.room_no,
                    be.bed_no,
                    be.status,
                    be.student_id,
                    s.student_no,
                    s.name AS student_name,
                    be.created_at
                FROM beds be
                INNER JOIN rooms r ON be.room_id = r.id
                INNER JOIN buildings bu ON r.building_id = bu.id
                LEFT JOIN students s ON be.student_id = s.id
                WHERE bu.building_no LIKE @keyword
                   OR bu.building_name LIKE @keyword
                   OR r.room_no LIKE @keyword
                   OR be.bed_no LIKE @keyword
                   OR be.status LIKE @keyword
                   OR s.student_no LIKE @keyword
                   OR s.name LIKE @keyword
                ORDER BY bu.building_no, r.room_no, be.bed_no;
            ";

            return DbHelper.ExecuteDataTable(
                sql,
                new MySqlParameter("@keyword", "%" + keyword + "%")
            );
        }

        public static bool ExistsBedNo(int roomId, string bedNo, int exceptId)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM beds
                WHERE room_id = @room_id
                  AND bed_no = @bed_no
                  AND id <> @id;
            ";

            object result = DbHelper.ExecuteScalar(
                sql,
                new MySqlParameter("@room_id", roomId),
                new MySqlParameter("@bed_no", bedNo),
                new MySqlParameter("@id", exceptId)
            );

            return Convert.ToInt32(result) > 0;
        }

        public static int AddBed(Bed bed)
        {
            string sql = @"
                INSERT INTO beds(room_id, bed_no, status)
                VALUES(@room_id, @bed_no, @status);
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@room_id", bed.RoomId),
                new MySqlParameter("@bed_no", bed.BedNo),
                new MySqlParameter("@status", bed.Status)
            );
        }

        public static int UpdateBed(Bed bed)
        {
            string sql = @"
                UPDATE beds
                SET room_id = @room_id,
                    bed_no = @bed_no,
                    status = @status
                WHERE id = @id;
            ";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@room_id", bed.RoomId),
                new MySqlParameter("@bed_no", bed.BedNo),
                new MySqlParameter("@status", bed.Status),
                new MySqlParameter("@id", bed.Id)
            );
        }

        public static int DeleteBed(int id)
        {
            string sql = "DELETE FROM beds WHERE id = @id;";

            return DbHelper.ExecuteNonQuery(
                sql,
                new MySqlParameter("@id", id)
            );
        }

        public static DataTable GetRoomComboData()
        {
            string sql = @"
                SELECT 
                    r.id,
                    CONCAT(bu.building_name, '-', r.room_no) AS room_name
                FROM rooms r
                INNER JOIN buildings bu ON r.building_id = bu.id
                ORDER BY bu.building_no, r.room_no;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable GetDormitoryStatistics()
        {
            string sql = @"
                SELECT
                    bu.building_no AS 楼栋编号,
                    bu.building_name AS 楼栋名称,
                    COUNT(DISTINCT r.id) AS 房间总数,
                    COUNT(be.id) AS 床位总数,
                    SUM(CASE WHEN be.status = '空闲' THEN 1 ELSE 0 END) AS 空床位数,
                    SUM(CASE WHEN be.status = '已入住' THEN 1 ELSE 0 END) AS 已入住床位数,
                    SUM(CASE WHEN be.status = '维修中' THEN 1 ELSE 0 END) AS 维修中床位数,
                    SUM(CASE WHEN be.status = '禁用' THEN 1 ELSE 0 END) AS 禁用床位数
                FROM buildings bu
                LEFT JOIN rooms r ON bu.id = r.building_id
                LEFT JOIN beds be ON r.id = be.room_id
                GROUP BY bu.id, bu.building_no, bu.building_name
                ORDER BY bu.id;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }
    }
}