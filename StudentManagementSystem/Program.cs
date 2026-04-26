using StudentManagementSystem.Models;
using StudentManagementSystem.Services;
using System;

namespace StudentManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            StudentService service =
                new StudentService();

            // Insert
            service.AddStudent(new Student
            {
                Name = "Ali",
                Age = 22
            });

            service.AddStudent(new Student
            {
                Name = "Ahmad",
                Age = 23
            });

            service.AddStudent(new Student
            {
                Name = "Raza",
                Age = 24
            });

            Console.WriteLine("Initial Data:");

            service.GetAllStudents()
                .ForEach(s =>
                    Console.WriteLine(
                        $"Id={s.Id}, Name={s.Name}, Age={s.Age}"
                    ));

            // Update
            service.EditStudent(new Student
            {
                Id = 2,
                Name = "Junaid",
                Age = 30
            });

            Console.WriteLine("\nAfter Update:");

            service.GetAllStudents()
                .ForEach(s =>
                    Console.WriteLine(
                        $"Id={s.Id}, Name={s.Name}, Age={s.Age}"
                    ));

            // Delete
            service.RemoveStudent(3);

            Console.WriteLine("\nAfter Delete:");

            service.GetAllStudents()
                .ForEach(s =>
                    Console.WriteLine(
                        $"Id={s.Id}, Name={s.Name}, Age={s.Age}"
                    ));
        }
    }
}