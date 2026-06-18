using System;
using System.Collections.Generic;
using System.Text;

namespace Class_dz
{
    internal class Journal
    {
        private string name;
        private string year;
        private string description;
        private string phone;
        private string email;

        public Journal(string name, string year, string description, string phone, string email)
        {
            this.name = name;
            this.year = year;
            this.description = description;
            this.phone = phone;
            this.email = email;
        }

        public Journal() : this("Не вказано", "Не вказано", "Немає опису", "Не вказано", "Не вказано")
        { }

        public void input()
        {
            Console.Write("Введіть назву журналу: ");
            name = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть рік заснування: ");
            year = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть опис журналу: ");
            description = Console.ReadLine() ?? "Немає опису";
            Console.Write("Введіть контактний телефон: ");
            phone = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть контактний email: ");
            email = Console.ReadLine() ?? "Не вказано";
        }

        public void show()
        {
            Console.WriteLine($"Назва журналу: {name}");
            Console.WriteLine($"Рік заснування: {year}");
            Console.WriteLine($"Опис журналу: {description}");
            Console.WriteLine($"Контактний телефон: {phone}");
            Console.WriteLine($"Контактний email: {email}");
        }

        public string getName() { return name; }
        public string getYear() { return year; }
        public string getDescription() { return description; }
        public string getPhone() { return phone; }
        public string getEmail() { return email; }

        public void setName(string name) { this.name = name; }
        public void setYear(string year) { this.year = year; }
        public void setDescription(string description) { this.description = description; }
        public void setPhone(string phone) { this.phone = phone; }
        public void setEmail(string email) { this.email = email; }
    }
}
