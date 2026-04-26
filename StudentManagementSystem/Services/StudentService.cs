using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;
using System;
using System.Collections.Generic;

namespace StudentManagementSystem.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService()
        {
            _repository = new StudentRepository();
        }

        public void AddStudent(Student student)
        {
            _repository.InsertStudent(student);
        }

        public void EditStudent(Student student)
        {
            _repository.UpdateStudent(student);
        }

        public void RemoveStudent(int id)
        {
            _repository.DeleteStudent(id);
        }

        public List<Student> GetAllStudents()
        {
            return _repository.GetStudents();
        }
    }
}