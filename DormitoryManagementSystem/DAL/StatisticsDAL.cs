using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DormitoryManagementSystem.DAL
{
    public static class StatisticsDAL
    {
        public static DataTable GetSummary()
        {
            string sql = @"
                SELECT '学生总数' AS 统计项目, COUNT(*) AS 数值 FROM students
                UNION ALL
                SELECT '楼栋总数' AS 统计项目, COUNT(*) AS 数值 FROM buildings
                UNION ALL
                SELECT '房间总数' AS 统计项目, COUNT(*) AS 数值 FROM rooms
                UNION ALL
                SELECT '床位总数' AS 统计项目, COUNT(*) AS 数值 FROM beds
                UNION ALL
                SELECT '空床位数' AS 统计项目, COUNT(*) AS 数值 FROM beds WHERE status = '空闲'
                UNION ALL
                SELECT '已入住床位数' AS 统计项目, COUNT(*) AS 数值 FROM beds WHERE status = '已入住'
                UNION ALL
                SELECT '维修中床位数' AS 统计项目, COUNT(*) AS 数值 FROM beds WHERE status = '维修中'
                UNION ALL
                SELECT '报修总数' AS 统计项目, COUNT(*) AS 数值 FROM repairs
                UNION ALL
                SELECT '待处理报修数' AS 统计项目, COUNT(*) AS 数值 FROM repairs WHERE status = '待处理'
                UNION ALL
                SELECT '维修中报修数' AS 统计项目, COUNT(*) AS 数值 FROM repairs WHERE status = '维修中'
                UNION ALL
                SELECT '已完成报修数' AS 统计项目, COUNT(*) AS 数值 FROM repairs WHERE status = '已完成'
                UNION ALL
                SELECT '卫生检查记录数' AS 统计项目, COUNT(*) AS 数值 FROM hygiene_records
                UNION ALL
                SELECT '违纪记录数' AS 统计项目, COUNT(*) AS 数值 FROM violation_records
                UNION ALL
                SELECT '公告数量' AS 统计项目, COUNT(*) AS 数值 FROM notices;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable GetBuildingBedStatistics()
        {
            string sql = @"
                SELECT
                    bu.building_no AS 楼栋编号,
                    bu.building_name AS 楼栋名称,
                    COUNT(DISTINCT r.id) AS 房间总数,
                    COUNT(be.id) AS 床位总数,
                    IFNULL(SUM(CASE WHEN be.status = '空闲' THEN 1 ELSE 0 END), 0) AS 空床位数,
                    IFNULL(SUM(CASE WHEN be.status = '已入住' THEN 1 ELSE 0 END), 0) AS 已入住床位数,
                    IFNULL(SUM(CASE WHEN be.status = '维修中' THEN 1 ELSE 0 END), 0) AS 维修中床位数,
                    IFNULL(SUM(CASE WHEN be.status = '禁用' THEN 1 ELSE 0 END), 0) AS 禁用床位数,
                    CASE 
                        WHEN COUNT(be.id) = 0 THEN 0
                        ELSE ROUND(IFNULL(SUM(CASE WHEN be.status = '已入住' THEN 1 ELSE 0 END), 0) / COUNT(be.id) * 100, 2)
                    END AS 入住率百分比
                FROM buildings bu
                LEFT JOIN rooms r ON bu.id = r.building_id
                LEFT JOIN beds be ON r.id = be.room_id
                GROUP BY bu.id, bu.building_no, bu.building_name
                ORDER BY bu.id;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable GetRepairStatusStatistics()
        {
            string sql = @"
                SELECT
                    status AS 报修状态,
                    COUNT(*) AS 数量
                FROM repairs
                GROUP BY status
                ORDER BY 数量 DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable GetRepairTypeStatistics()
        {
            string sql = @"
                SELECT
                    repair_type AS 报修类型,
                    COUNT(*) AS 数量
                FROM repairs
                GROUP BY repair_type
                ORDER BY 数量 DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }

        public static DataTable GetHygieneStatistics()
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

        public static DataTable GetViolationStudentStatistics()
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

        public static DataTable GetViolationTypeStatistics()
        {
            string sql = @"
                SELECT
                    violation_type AS 违纪类型,
                    COUNT(*) AS 数量,
                    SUM(score_deduct) AS 扣分总数
                FROM violation_records
                GROUP BY violation_type
                ORDER BY 数量 DESC, 扣分总数 DESC;
            ";

            return DbHelper.ExecuteDataTable(sql);
        }
    }
}
