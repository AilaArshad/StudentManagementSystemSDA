using Microsoft.Data.Sqlite;
using StudentManagementSystem.Database;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DbContext _context;

        public StudentRepository()
        {
            _context = new DbContext();
            CreateTable();
        }

        private void CreateTable()
        {
            using (SqliteConnection con = _context.GetConnection())
            {
                con.Open();

                string query = @"CREATE TABLE IF NOT EXISTS Student(
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Name TEXT,
                                    Age INTEGER
                                );";

                SqliteCommand command =
                    new SqliteCommand(query, con);

                command.ExecuteNonQuery();
            }
        }

        public void InsertStudent(Student student)
        {
            using (SqliteConnection con = _context.GetConnection())
            {
                con.Open();

                string query =
                    @"INSERT INTO Student(Name, Age)
                      VALUES(@name, @age);";

                SqliteCommand command =
                    new SqliteCommand(query, con);

                command.Parameters.AddWithValue("@name", student.Name);
                command.Parameters.AddWithValue("@age", student.Age);

                command.ExecuteNonQuery();
            }
        }

        public void UpdateStudent(Student student)
        {
            using (SqliteConnection con = _context.GetConnection())
            {
                con.Open();

                string query =
                    @"UPDATE Student
                      SET Name = @name,
                          Age = @age
                      WHERE Id = @id;";

                SqliteCommand command =
                    new SqliteCommand(query, con);

                command.Parameters.AddWithValue("@name", student.Name);
                command.Parameters.AddWithValue("@age", student.Age);
                command.Parameters.AddWithValue("@id", student.Id);

                command.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(int id)
        {
            using (SqliteConnection con = _context.GetConnection())
            {
                con.Open();

                string query =
                    @"DELETE FROM Student
                      WHERE Id = @id;";

                SqliteCommand command =
                    new SqliteCommand(query, con);

                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
            }
        }

        public List<Student> GetStudents()
        {
            using (SqliteConnection con = _context.GetConnection())
            {
                con.Open();

                string query = @"SELECT * FROM Student;";

                SqliteCommand command =
                    new SqliteCommand(query, con);

                SqliteDataReader reader =
                    command.ExecuteReader();

                List<Student> students =
                    new List<Student>();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Age = Convert.ToInt32(reader["Age"])
                    });
                }

                return students;
            }
        }
    }
}