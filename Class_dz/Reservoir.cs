using System;
using System.Collections.Generic;
using System.Text;

namespace Class_dz
{
    internal class Reservoir
    {
        // Створіть клас "Резервуар". Реалізуйте перевантажені конструктори для створення резервуара з різними параметрами: тільки об'єм, об'єм і матеріал, об'єм, матеріал і поточний стан (заповнений або порожній). Реалізуйте методи для заповнення резервуара і спустошення його. Програма має коректно обробляти переповнення резервуара.
        private double volume;
        private string material;
        private bool isFilled;

        public Reservoir(double volume, string  material, bool isFilled)
        {
            this.volume = volume;
            this.material = material;
            this.isFilled = isFilled;
        }

        public Reservoir(double volume, string material) : this(volume, material, false)
        { }

        public Reservoir(double volume) : this(volume, "Невідомий матеріал", false)
        { }

        public void fill()
        {
            if (isFilled)
                Console.WriteLine("Резервуар вже заповнений");
            else
            {
                isFilled = true;
                Console.WriteLine("Резервуар заповнений");
            }
        }

        public void empty()
        {
            if (!isFilled)
                Console.WriteLine("Резервуар вже порожній");
            else
            {
                isFilled = false;
                Console.WriteLine("Резервуар спустошений");
            }
        }

        public void show()
        {
            Console.WriteLine($"Об'єм резервуара: {volume} л");
            Console.WriteLine($"Матеріал резервуара: {material}");
            Console.WriteLine($"Стан резервуара: {(isFilled ? "Заповнений" : "Порожній")}");
        }
    }
}
