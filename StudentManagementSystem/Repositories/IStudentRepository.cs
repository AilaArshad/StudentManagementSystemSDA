using StudentManagementSystem.Models;
using System.Collections.Generic;

namespace StudentManagementSystem.Repositories
{
    public interface IStudentRepository
    {
        void InsertStudent(Student student);

        void UpdateStudent(Student student);

        void DeleteStudent(int id);

        List<Student> GetStudents();
    }
}