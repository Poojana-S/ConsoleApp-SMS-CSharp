using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using SMS.Entity;
using SMS.Util;

namespace SMS.Dao
{
    public class StudentDao
    {
        public bool addStudent(Student student)
        {
            using (SqlConnection connection = DBConnection.GetConnection())
            {
                connection.Open();
                string sql = "INSERT INTO Students(StudentId, StudentName, Age, Course)" +
                    "VALUES(@StudentId, @StudentName, @Age, @Course)";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", student.StudentId);
                    command.Parameters.AddWithValue("@StudentName", student.StudentName);
                    command.Parameters.AddWithValue("@Age", student.Age);
                    command.Parameters.AddWithValue("@Course", student.Course);
                }
            }
        }
    }
}
