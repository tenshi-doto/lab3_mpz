using System;

namespace lab3_Bilous.Models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        
        public void Login()
        {
            Console.WriteLine($"[Auth] Користувач {FullName} успішно авторизувався.");
        }
    }
}