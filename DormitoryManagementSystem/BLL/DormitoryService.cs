using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using DormitoryManagementSystem.Models;
using System.Data;

namespace DormitoryManagementSystem.BLL
{
    public static class DormitoryService
    {
        public static DataTable GetBuildings()
        {
            return DormitoryDAL.GetBuildings();
        }

        public static DataTable SearchBuildings(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return DormitoryDAL.GetBuildings();
            }

            return DormitoryDAL.SearchBuildings(keyword.Trim());
        }

        public static bool AddBuilding(Building building, out string message)
        {
            message = "";

            if (!ValidateBuilding(building, out message))
            {
                return false;
            }

            if (DormitoryDAL.ExistsBuildingNo(building.BuildingNo, 0))
            {
                message = "楼栋编号已存在";
                return false;
            }

            int rows = DormitoryDAL.AddBuilding(building);

            if (rows > 0)
            {
                AddLog("新增楼栋：" + building.BuildingNo + " " + building.BuildingName);
                message = "新增楼栋成功";
                return true;
            }

            message = "新增楼栋失败";
            return false;
        }

        public static bool UpdateBuilding(Building building, out string message)
        {
            message = "";

            if (building.Id <= 0)
            {
                message = "请先选择要修改的楼栋";
                return false;
            }

            if (!ValidateBuilding(building, out message))
            {
                return false;
            }

            if (DormitoryDAL.ExistsBuildingNo(building.BuildingNo, building.Id))
            {
                message = "楼栋编号已被其他楼栋使用";
                return false;
            }

            int rows = DormitoryDAL.UpdateBuilding(building);

            if (rows > 0)
            {
                AddLog("修改楼栋：" + building.BuildingNo + " " + building.BuildingName);
                message = "修改楼栋成功";
                return true;
            }

            message = "修改楼栋失败";
            return false;
        }

        public static bool DeleteBuilding(int id, string buildingName, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的楼栋";
                return false;
            }

            int rows = DormitoryDAL.DeleteBuilding(id);

            if (rows > 0)
            {
                AddLog("删除楼栋：" + buildingName);
                message = "删除楼栋成功";
                return true;
            }

            message = "删除楼栋失败";
            return false;
        }

        private static bool ValidateBuilding(Building building, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(building.BuildingNo))
            {
                message = "楼栋编号不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(building.BuildingName))
            {
                message = "楼栋名称不能为空";
                return false;
            }

            if (building.Floors <= 0)
            {
                message = "楼层数必须大于 0";
                return false;
            }

            return true;
        }

        public static DataTable GetRooms()
        {
            return DormitoryDAL.GetRooms();
        }

        public static DataTable SearchRooms(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return DormitoryDAL.GetRooms();
            }

            return DormitoryDAL.SearchRooms(keyword.Trim());
        }

        public static bool AddRoom(Room room, out string message)
        {
            message = "";

            if (!ValidateRoom(room, out message))
            {
                return false;
            }

            if (DormitoryDAL.ExistsRoomNo(room.BuildingId, room.RoomNo, 0))
            {
                message = "该楼栋下已经存在这个房间号";
                return false;
            }

            int rows = DormitoryDAL.AddRoomWithBeds(room);

            if (rows > 0)
            {
                AddLog("新增房间：" + room.RoomNo);
                message = "新增房间成功，并已按容量自动生成床位";
                return true;
            }

            message = "新增房间失败";
            return false;
        }

        public static bool UpdateRoom(Room room, out string message)
        {
            message = "";

            if (room.Id <= 0)
            {
                message = "请先选择要修改的房间";
                return false;
            }

            if (!ValidateRoom(room, out message))
            {
                return false;
            }

            if (DormitoryDAL.ExistsRoomNo(room.BuildingId, room.RoomNo, room.Id))
            {
                message = "该楼栋下已经存在这个房间号";
                return false;
            }

            int rows = DormitoryDAL.UpdateRoom(room);

            if (rows > 0)
            {
                AddLog("修改房间：" + room.RoomNo);
                message = "修改房间成功";
                return true;
            }

            message = "修改房间失败";
            return false;
        }

        public static bool DeleteRoom(int id, string roomNo, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的房间";
                return false;
            }

            int rows = DormitoryDAL.DeleteRoom(id);

            if (rows > 0)
            {
                AddLog("删除房间：" + roomNo);
                message = "删除房间成功";
                return true;
            }

            message = "删除房间失败";
            return false;
        }

        private static bool ValidateRoom(Room room, out string message)
        {
            message = "";

            if (room.BuildingId <= 0)
            {
                message = "请选择所属楼栋";
                return false;
            }

            if (string.IsNullOrWhiteSpace(room.RoomNo))
            {
                message = "房间号不能为空";
                return false;
            }

            if (room.FloorNo <= 0)
            {
                message = "楼层必须大于 0";
                return false;
            }

            if (room.Capacity <= 0)
            {
                message = "房间容量必须大于 0";
                return false;
            }

            return true;
        }

        public static DataTable GetBeds()
        {
            return DormitoryDAL.GetBeds();
        }

        public static DataTable SearchBeds(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return DormitoryDAL.GetBeds();
            }

            return DormitoryDAL.SearchBeds(keyword.Trim());
        }

        public static DataTable GetRoomComboData()
        {
            return DormitoryDAL.GetRoomComboData();
        }

        public static bool AddBed(Bed bed, out string message)
        {
            message = "";

            if (!ValidateBed(bed, out message))
            {
                return false;
            }

            if (DormitoryDAL.ExistsBedNo(bed.RoomId, bed.BedNo, 0))
            {
                message = "该房间下已经存在这个床位号";
                return false;
            }

            int rows = DormitoryDAL.AddBed(bed);

            if (rows > 0)
            {
                AddLog("新增床位：" + bed.BedNo);
                message = "新增床位成功";
                return true;
            }

            message = "新增床位失败";
            return false;
        }

        public static bool UpdateBed(Bed bed, out string message)
        {
            message = "";

            if (bed.Id <= 0)
            {
                message = "请先选择要修改的床位";
                return false;
            }

            if (!ValidateBed(bed, out message))
            {
                return false;
            }

            if (DormitoryDAL.ExistsBedNo(bed.RoomId, bed.BedNo, bed.Id))
            {
                message = "该房间下已经存在这个床位号";
                return false;
            }

            int rows = DormitoryDAL.UpdateBed(bed);

            if (rows > 0)
            {
                AddLog("修改床位：" + bed.BedNo);
                message = "修改床位成功";
                return true;
            }

            message = "修改床位失败";
            return false;
        }

        public static bool DeleteBed(int id, string bedNo, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的床位";
                return false;
            }

            int rows = DormitoryDAL.DeleteBed(id);

            if (rows > 0)
            {
                AddLog("删除床位：" + bedNo);
                message = "删除床位成功";
                return true;
            }

            message = "删除床位失败";
            return false;
        }

        private static bool ValidateBed(Bed bed, out string message)
        {
            message = "";

            if (bed.RoomId <= 0)
            {
                message = "请选择所属房间";
                return false;
            }

            if (string.IsNullOrWhiteSpace(bed.BedNo))
            {
                message = "床位号不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(bed.Status))
            {
                message = "请选择床位状态";
                return false;
            }

            return true;
        }

        public static DataTable GetDormitoryStatistics()
        {
            return DormitoryDAL.GetDormitoryStatistics();
        }

        private static void AddLog(string operation)
        {
            UserService.AddLog(
                UserService.CurrentUser == null ? 0 : UserService.CurrentUser.Id,
                UserService.CurrentUser == null ? "未知用户" : UserService.CurrentUser.Username,
                operation
            );
        }
    }
}