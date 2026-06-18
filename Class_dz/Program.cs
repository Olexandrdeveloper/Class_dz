using System.Xml.Serialization;
using static System.Console;

namespace Class_dz
{
    internal class Program
    {
        static void showSquare(int lenght, char symbol)
        {
            for (int i = 0; i < lenght; i++)
            {
                for (int j = 0; j < lenght; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }

        static bool isPalindrome(int num)
        {
            string str = num.ToString();
            int left = 0;
            int right = str.Length - 1;
            while (left < right)
            {
                if (str[left] != str[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }

        static int[] filterElements(int[] originalArr, int[] filterArr)
        {
            int index = 0;
            int[] resultArr = new int[originalArr.Length];
            for (int i = 0; i < originalArr.Length; i++)
            {
                bool found = false;
                for (int j = 0; j < filterArr.Length; j++)
                {
                    if (originalArr[i] == filterArr[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                    resultArr[index++] = originalArr[i];
            }
            Array.Resize(ref resultArr, index);
            return resultArr;
        }

        static void Main(string[] args)
        {
            OutputEncoding = System.Text.Encoding.UTF8;
            // ==================================
            // |             TASK 1             |
            // ==================================
            //showSquare(5, '*');

            // ==================================
            // |             TASK 2             |
            // ==================================
            //WriteLine("Num 252 is palindrome: " + isPalindrome(252));

            // ==================================
            // |             TASK 3             |
            // ==================================
            //int[] originalArray = { 1, 2, 3, 4, 5 };
            //int[] filterArray = { 2, 4 };
            //int[] result = filterElements(originalArray, filterArray);
            //WriteLine("Filtered array:");
            //foreach (int num in result)
            //    Write(num + " ");

            // ==================================
            // |             TASK 4             |
            // ==================================
            //Website website = new Website();
            //website.input();
            //website.show();
            //WriteLine("=== Name: " + website.getName());
            //WriteLine("=== Після зміни опису:");
            //website.setDescription("Оновлений опис");
            //website.show();

            // ==================================
            // |             TASK 5             |
            // ==================================
            //Journal journal = new Journal();
            //journal.input();
            //journal.show();
            //WriteLine("=== Name: " + journal.getName());
            //WriteLine("=== Після зміни опису:");
            //journal.setDescription("Оновлений опис");
            //journal.show();

            // ==================================
            // |             TASK 6             |
            // ==================================
            //Shop shop = new Shop();
            //shop.input();
            //shop.show();
            //WriteLine("=== Name: " + shop.getName());
            //WriteLine("=== Після зміни опису:");
            //shop.setProfileDescription("Оновлений опис");
            //shop.show();

            // ==================================
            // |             TASK 7             |
            // ==================================
            //Reservoir reservoir1 = new Reservoir(100);
            //reservoir1.show();
            //WriteLine("=== Заповнюємо резервуар:");
            //reservoir1.fill();
            //reservoir1.show();
            //WriteLine("=============================");

            //Reservoir reservoir2 = new Reservoir(200, "Сталь");
            //reservoir2.show();
            //WriteLine("=== Заповнюємо резервуар:");
            //reservoir2.fill();
            //reservoir2.show();
            //WriteLine("=============================");

            //Reservoir reservoir3 = new Reservoir(150, "Пластик", true);
            //reservoir3.show();
            //WriteLine("=== Заповнюємо резервуар:");
            //reservoir3.fill();
        }
    }
}
