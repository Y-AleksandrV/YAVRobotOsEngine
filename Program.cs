using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace YAVConsole
{
    internal class Program // Объявление главного класса программы
    {
        
        static void Main(string[] args)// Главный метод программы - точка входа
        {

            List<decimal> levels = new List<decimal>();// Создание пустого списка для хранения ценовых уровней

            Console.OutputEncoding = System.Text.Encoding.UTF8;// Установка кодировки вывода консоли для поддержки русских символов



            Console.WriteLine("Задайте верхнюю цену"); // Вывод запроса на ввод верхней цены

            string str = Console.ReadLine();// Чтение введенной пользователем строки с консоли

            decimal priceUp = decimal.Parse(str); // Преобразование введенной строки в числовой тип decimal



            Console.WriteLine("Задайте нижнюю цену");// Вывод запроса на ввод нижней цены

            str = Console.ReadLine();// Чтение введенной пользователем строки с консоли

            decimal priceDoun = decimal.Parse(str);// Преобразование введенной строки в числовой тип decimal




            Console.WriteLine("Введите шаг уровня");// Вывод запроса на ввод шага цены

            str = Console.ReadLine();// Чтение введенной пользователем строки с консоли

            decimal stepLevel = decimal.Parse(str);// Преобразование введенной строки в числовой тип decimal

            int contlevels = Convert.ToInt32((priceUp - priceDoun) / stepLevel); // Расчет количества уровней: (верхняя цена - нижняя цена) / шаг


            decimal priceLevel = priceUp;// Инициализация переменной для текущего ценового уровня, начиная с верхней цены

            for (int i = 0; i < contlevels; i++)// Цикл для заполнения списка ценовых уровней
            {
                levels.Add(priceLevel);// Добавление текущего ценового уровня в список

                priceLevel -= stepLevel;// Уменьшение текущего ценового уровня на величину шага

            }
            Console.WriteLine();// Вывод пустой строки для разделения вывода


            for (int i = 0; i < contlevels; i++)// Цикл для вывода всех ценовых уровней на консоль
            {
                Console.WriteLine(levels[i]);// Вывод i-го элемента списка уровней khafdhhgfhgdfhgkhfg
            }
            Console.WriteLine("Количество элементов в списке:"+levels.Count.ToString());// Вывод количества элементов в списке уровней 
        }
    }
}
