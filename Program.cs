using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace StudentFileLINQ
{
    public class Student
    {
        public int studentID { get; set; }
        public string name { get; set; }
        public string course { get; set; }
        public double grade { get; set; }

        // Constructor
        public Student(int studentID, string name, string course, double grade)
        {
            this.studentID = studentID;
            this.name = name;
            this.course = course;
            this.grade = grade;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "students.txt";

            // FILE CREATION & WRITING
            
            List<Student> students = new List<Student>()
            {
                new Student(101,"Jhon","BSIT",89),
                new Student(102,"Marian","BSTCM",92),
                new Student(103,"Pauline","BSIT",75),
                new Student(104,"Anne","BSEMT",85),
                new Student(105,"Martin","BSEMT",90)
            };

            // Write to file
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var student in students)
                {
                    writer.WriteLine($"{student.studentID},{student.name},{student.course},{student.grade}");
                }
            }

            Console.WriteLine("students.txt file created successfully!\n");

            // READ FILE & LINQ
          
            List<Student> studentList = File.ReadAllLines(filePath)
                                            .Select(line =>
                                            {
                                                var parts = line.Split(',');
                                                return new Student(
                                                    int.Parse(parts[0]),
                                                    parts[1],
                                                    parts[2],
                                                    double.Parse(parts[3])
                                                );
                                            }).ToList();

            // Students with Grade > 85
            var highGrades = studentList
                                .Where(s => s.grade > 85);

            Console.WriteLine("Students with Grade > 85");
            foreach (var s in highGrades)
            {
                Console.WriteLine($"{s.name} - {s.grade}");
            }

            // Sorted by Grade Descending
            var sortedGrades = studentList
                                .OrderByDescending(s => s.grade);

            Console.WriteLine("\nSorted by Grade (Descending)");
            foreach (var s in sortedGrades)
            {
                Console.WriteLine($"{s.name} - {s.grade}");
            }

            // Average Grade
            var averageGrade = studentList
                                .Average(s => s.grade);

            Console.WriteLine($"\nAverage Grade: {averageGrade:F2}");

        }
    }
}