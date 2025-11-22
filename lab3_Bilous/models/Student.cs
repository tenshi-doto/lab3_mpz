using System;

namespace lab3_Bilous.Models
{
    public class Student : User
    {
        public string GroupName { get; set; }

        public void ViewSchedule()
        {
            Console.WriteLine($"Студент {FullName} переглядає розклад групи {GroupName}.");
        }
    }
}