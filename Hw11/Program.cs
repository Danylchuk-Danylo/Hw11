using System;
using System.Collections.Generic;

namespace EmployeeManagement
{
    // ==========================================
    // Класс для хранения даных о сотруднике
    // ==========================================
    class Employee
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public string Email { get; set; } // Удобно использовать email как уникальный идентификатор

        public Employee(string fullName, string position, decimal salary, string email)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            Email = email;
        }

        public override string ToString()
        {
            return $"ПИО: {FullName} | Должность: {Position} | Зарплата: {Salary} грн | Email: {Email}";
        }
    }

    // ==========================================
    // Класс для управления списком сотрудников
    // ==========================================
    class EmployeeManager
    {
        // Используем List<T> для хранения данных (по условию задания)
        private List<Employee> _employees = new List<Employee>();

        // 1. Добавление сотрудника
        public void AddEmployee(Employee emp)
        {
            _employees.Add(emp);
            Console.WriteLine($"[+] Сотрудник {emp.FullName} успешно добавлен.");
        }

        // 2. Удаление сотрудника (ищем по email)
        public void RemoveEmployee(string email)
        {
            Employee empToRemove = _employees.Find(e => e.Email == email);
            if (empToRemove != null)
            {
                _employees.Remove(empToRemove);
                Console.WriteLine($"[-] Сотрудник с email {email} удален.");
            }
            else
            {
                Console.WriteLine($"[!] Ошибка: Сотрудник с email {email} не найден.");
            }
        }

        // 3. Изменение информации о сотруднике
        public void UpdateEmployee(string email, string newFullName, string newPosition, decimal newSalary)
        {
            Employee emp = _employees.Find(e => e.Email == email);
            if (emp != null)
            {
                // Если передали не пустую строку, то обновляем поле
                if (!string.IsNullOrEmpty(newFullName)) emp.FullName = newFullName;
                if (!string.IsNullOrEmpty(newPosition)) emp.Position = newPosition;
                if (newSalary > 0) emp.Salary = newSalary;
                
                Console.WriteLine($"[*] Данные сотрудника ({email}) успешно обновлены.");
            }
            else
            {
                Console.WriteLine($"[!] Ошибка: Сотрудник с email {email} для обновления не найден.");
            }
        }

        // 4. Поиск сотрудников по параметррам
        // Используем Predicate<Employee>, чтобы можно было искать по любому условию
        public void Search(Predicate<Employee> criteria)
        {
            List<Employee> results = _employees.FindAll(criteria);
            if (results.Count > 0)
            {
                foreach (var emp in results)
                {
                    Console.WriteLine("  " + emp.ToString());
                }
            }
            else
            {
                Console.WriteLine("  По вашему запросу сотрудников не найдено.");
            }
        }

        // 5. Сортировка сотрудников по параметрам
        // Используем Comparison<Employee> для гибкой сортировки
        public void Sort(Comparison<Employee> comparison)
        {
            _employees.Sort(comparison);
            Console.WriteLine("[*] Список сотрудников отсортирован.");
        }

        // Вспомогательный метод для вывода всего списка
        public void PrintAll()
        {
            Console.WriteLine("\n--- Текущий список сотрудников ---");
            if (_employees.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
            else
            {
                foreach (var emp in _employees)
                {
                    Console.WriteLine(emp);
                }
            }
            Console.WriteLine("----------------------------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Учет сотрудников ===");
            EmployeeManager manager = new EmployeeManager();

            // Тестируем добавление
            manager.AddEmployee(new Employee("Иванов Иван", "Программист C#", 45000m, "ivanov@company.com"));
            manager.AddEmployee(new Employee("Смирнова Анна", "HR-менеджер", 30000m, "smirnova@company.com"));
            manager.AddEmployee(new Employee("Петров Петр", "Team Lead", 70000m, "petrov@company.com"));
            manager.AddEmployee(new Employee("Коваленко Олег", "Программист Python", 42000m, "kovalenko@company.com"));

            manager.PrintAll();

            // Тестируем изменение
            Console.WriteLine(">> Повышаем зарплату Иванову...");
            manager.UpdateEmployee("ivanov@company.com", "", "Senior Программист C#", 55000m);
            
            // Тестируем удаление
            Console.WriteLine(">> Увольняем Смирнову Анну...");
            manager.RemoveEmployee("smirnova@company.com");

            manager.PrintAll();

            // Тестируем поиск
            Console.WriteLine(">> Поиск: Все сотрудники с зарплатой больше 50000:");
            manager.Search(emp => emp.Salary > 50000m);

            Console.WriteLine("\n>> Поиск: Все программисты (в должности есть слово 'Программист'):");
            manager.Search(emp => emp.Position.Contains("Программист"));

            // Тестируем сортировку
            Console.WriteLine("\n>> Сортировка: По зарплате (по убыванию)");
            manager.Sort((emp1, emp2) => emp2.Salary.CompareTo(emp1.Salary));
            manager.PrintAll();

            Console.WriteLine(">> Сортировка: По алфавиту (по ПИО)");
            manager.Sort((emp1, emp2) => emp1.FullName.CompareTo(emp2.FullName));
            manager.PrintAll();

            Console.ReadLine();
        }
    }
}