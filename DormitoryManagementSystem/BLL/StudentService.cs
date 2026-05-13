using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.DAL;
using DormitoryManagementSystem.Models;
using System.Data;
using System.Text.RegularExpressions;

namespace DormitoryManagementSystem.BLL
{
    public static class StudentService
    {
        public static DataTable GetAll()
        {
            return StudentDAL.GetAll();
        }

        public static DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return StudentDAL.GetAll();
            }

            return StudentDAL.Search(keyword.Trim());
        }

        public static bool Add(Student student, out string message)
        {
            message = "";

            if (!ValidateStudent(student, out message))
            {
                return false;
            }

            if (StudentDAL.ExistsStudentNo(student.StudentNo, 0))
            {
                message = "该学号已经存在，不能重复添加";
                return false;
            }

            int rows = StudentDAL.Add(student);

            if (rows > 0)
            {
                UserService.AddLog(
                    UserService.CurrentUser == null ? 0 : UserService.CurrentUser.Id,
                    UserService.CurrentUser == null ? "未知用户" : UserService.CurrentUser.Username,
                    "新增学生：" + student.StudentNo + " " + student.Name
                );

                string accountMessage;
                bool accountCreated = UserService.CreateInitialAccount(
                    student.Name,
                    student.Name,
                    "学生",
                    out accountMessage
                );

                if (accountCreated)
                {
                    message = "新增学生成功。\n" + accountMessage;
                }
                else
                {
                    message = "新增学生成功，但初始账号未创建。\n原因：" + accountMessage;
                }

                return true;
            }

            message = "新增学生失败";
            return false;
        }

        public static bool Update(Student student, out string message)
        {
            message = "";

            if (student.Id <= 0)
            {
                message = "请先选择要修改的学生";
                return false;
            }

            if (!ValidateStudent(student, out message))
            {
                return false;
            }

            if (StudentDAL.ExistsStudentNo(student.StudentNo, student.Id))
            {
                message = "该学号已经被其他学生使用";
                return false;
            }

            int rows = StudentDAL.Update(student);

            if (rows > 0)
            {
                UserService.AddLog(
                    UserService.CurrentUser == null ? 0 : UserService.CurrentUser.Id,
                    UserService.CurrentUser == null ? "未知用户" : UserService.CurrentUser.Username,
                    "修改学生：" + student.StudentNo + " " + student.Name
                );

                message = "修改学生成功";
                return true;
            }

            message = "修改学生失败";
            return false;
        }

        public static bool Delete(int id, string studentNo, string name, out string message)
        {
            message = "";

            if (id <= 0)
            {
                message = "请先选择要删除的学生";
                return false;
            }

            int rows = StudentDAL.Delete(id);

            if (rows > 0)
            {
                UserService.AddLog(
                    UserService.CurrentUser == null ? 0 : UserService.CurrentUser.Id,
                    UserService.CurrentUser == null ? "未知用户" : UserService.CurrentUser.Username,
                    "删除学生：" + studentNo + " " + name
                );

                message = "删除学生成功";
                return true;
            }

            message = "删除学生失败";
            return false;
        }

        private static bool ValidateStudent(Student student, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(student.StudentNo))
            {
                message = "学号不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(student.Name))
            {
                message = "姓名不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(student.Gender))
            {
                message = "请选择性别";
                return false;
            }

            if (string.IsNullOrWhiteSpace(student.ClassName))
            {
                message = "班级不能为空";
                return false;
            }

            if (string.IsNullOrWhiteSpace(student.Major))
            {
                message = "专业不能为空";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(student.Phone))
            {
                Regex regex = new Regex(@"^\d{11}$");

                if (!regex.IsMatch(student.Phone))
                {
                    message = "手机号必须是 11 位数字";
                    return false;
                }
            }

            return true;
        }
    }
}