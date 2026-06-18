using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Class_dz
{
    internal class Website
    {
        private string name;
        private string url;
        private string description;
        private string ipAddress;
        
        public Website(string name, string url, string description, string ipAddress)
        {
            this.name = name;
            this.url = url;
            this.description = description;
            this.ipAddress = ipAddress;
        }

        public Website() : this("Не вказано", "http://example.com", "Немає опису", "0.0.0.0")
        { }

        public void input()
        {
            Console.Write("Введіть назву сайту: ");
            name = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть шлях до сайту: ");
            url = Console.ReadLine() ?? "http://example.com";
            Console.Write("Введіть опис сайту: ");
            description = Console.ReadLine() ?? "Немає опису";
            Console.Write("Введіть IP-адресу сайту: ");
            ipAddress = Console.ReadLine() ?? "0.0.0.0";
        }

        public void show()
        {
            Console.WriteLine($"Назва сайту: {name}");
            Console.WriteLine($"Шлях до сайту: {url}");
            Console.WriteLine($"Опис сайту: {description}");
            Console.WriteLine($"IP-адреса сайту: {ipAddress}");
        }

        public string getName() { return name; }
        public string getUrl() { return url; }
        public string getDescription() { return description; }
        public string getIpAddress() { return ipAddress; }

        public void setName(string name) { this.name = name; }
        public void setUrl(string url) { this.url = url; }
        public void setDescription(string description) { this.description = description; }
        public void setIpAddress(string ipAddress) { this.ipAddress = ipAddress; }
    }
}
