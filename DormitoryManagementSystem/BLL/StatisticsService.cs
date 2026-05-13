using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using System.Data;

namespace DormitoryManagementSystem.BLL
{
    public static class StatisticsService
    {
        public static DataTable GetSummary()
        {
            return StatisticsDAL.GetSummary();
        }

        public static DataTable GetBuildingBedStatistics()
        {
            return StatisticsDAL.GetBuildingBedStatistics();
        }

        public static DataTable GetRepairStatusStatistics()
        {
            return StatisticsDAL.GetRepairStatusStatistics();
        }

        public static DataTable GetRepairTypeStatistics()
        {
            return StatisticsDAL.GetRepairTypeStatistics();
        }

        public static DataTable GetHygieneStatistics()
        {
            return StatisticsDAL.GetHygieneStatistics();
        }

        public static DataTable GetViolationStudentStatistics()
        {
            return StatisticsDAL.GetViolationStudentStatistics();
        }

        public static DataTable GetViolationTypeStatistics()
        {
            return StatisticsDAL.GetViolationTypeStatistics();
        }
    }
}