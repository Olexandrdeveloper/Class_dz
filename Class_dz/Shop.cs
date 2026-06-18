using System;
using System.Collections.Generic;
using System.Text;

namespace Class_dz
{
    internal class Shop
    {
        // Створіть клас "Магазин". Необхідно зберігати в полях класу: назву магазину, адресу, опис профілю магазину, контактний телефон, контактний email. Реалізуйте методи класу для введення даних, виведення даних, реалізуйте доступ до окремих полів через методи класу.
        private string name;
        private string address;
        private string profileDescription;
        private string contactPhone;
        private string contactEmail;

        public Shop(string name, string address, string profileDescription, string contactPhone, string contactEmail)
        {
            this.name = name;
            this.address = address;
            this.profileDescription = profileDescription;
            this.contactPhone = contactPhone;
            this.contactEmail = contactEmail;
        }

        public Shop() : this("Не вказано", "Не вказано", "Немає опису", "Не вказано", "Не вказано")
        { }

        public void input()
        {
            Console.Write("Введіть назву магазину: ");
            name = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть адресу магазину: ");
            address = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть опис профілю магазину: ");
            profileDescription = Console.ReadLine() ?? "Немає опису";
            Console.Write("Введіть контактний телефон: ");
            contactPhone = Console.ReadLine() ?? "Не вказано";
            Console.Write("Введіть контактний email: ");
            contactEmail = Console.ReadLine() ?? "Не вказано";
        }

        public void show()
        {
            Console.WriteLine($"Назва магазину: {name}");
            Console.WriteLine($"Адреса магазину: {address}");
            Console.WriteLine($"Опис профілю магазину: {profileDescription}");
            Console.WriteLine($"Контактний телефон: {contactPhone}");
            Console.WriteLine($"Контактний email: {contactEmail}");
        }

        public string getName() { return name; }
        public string getAddress() { return address; }
        public string getProfileDescription() { return profileDescription; }
        public string getContactPhone() { return contactPhone; }
        public string getContactEmail() { return contactEmail; }
        

        public void setName(string name) { this.name = name; }
        public void setAddress(string address) { this.address = address; }
        public void setProfileDescription(string profileDescription) { this.profileDescription = profileDescription; }
        public void setContactPhone(string contactPhone) { this.contactPhone = contactPhone; }
        public void setContactEmail(string contactEmail) { this.contactEmail = contactEmail; }

    }
}
