using System;

namespace lab3_Bilous.Models
{
    // Актор: Викладач
    public class Teacher : User
    {
        public string Department { get; set; }
        
        public void PutGrade(Student student, int grade, string subject)
        {
            Console.WriteLine($"Викладач {FullName} поставив {grade} балів студенту {student.FullName} з предмету '{subject}'.");
        }
    }
}