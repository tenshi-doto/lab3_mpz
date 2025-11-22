using System;
using lab3_Bilous.Models;
using lab3_Bilous.Services;

namespace lab3_Bilous
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система UniversityAutomation (v1.0) ===\n");
            
            Student student = new Student 
            { 
                Id = 1, 
                FullName = "Назар Білоус", 
                GroupName = "ПД-32" 
            };

            Teacher teacher = new Teacher 
            { 
                Id = 101, 
                FullName = "Микита Треньов", 
                Department = "Кафедра ІПЗ" 
            };
            
            student.Login();
            teacher.Login();
            Console.WriteLine();
            
            teacher.PutGrade(student, 95, "Проєктування ПЗ");
            Console.WriteLine();
            
            ScheduleService scheduler = new ScheduleService();
            scheduler.GenerateSchedule();
            
            Console.WriteLine();
            
            student.ViewSchedule();

            Console.ReadLine();
        }
    }
}

