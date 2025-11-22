using System;

namespace lab3_Bilous.Services
{
    public class ScheduleService
    {
        public void GenerateSchedule()
        {
            Console.WriteLine("--- Початок генерації розкладу ---");
            Console.WriteLine("1. Отримання списку аудиторій...");
            Console.WriteLine("2. Перевірка доступності викладачів...");
            Console.WriteLine("3. Оптимізація слотів (алгоритм)...");
            Console.WriteLine("[Успіх] Розклад згенеровано за 0.45 сек.");
        }
    }
}