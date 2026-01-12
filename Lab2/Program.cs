using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("|        КВІТКОВИЙ МАГАЗИН | ГОЛОВНЕ МЕНЮ       |");
            Console.WriteLine("=================================================");
            Console.WriteLine("");

            Console.WriteLine("================ ОСНОВНІ БІЗНЕС-ПРОЦЕСИ ===================");
            Console.WriteLine("1. Покупка квітів");
            Console.WriteLine("2. Продажі (оформлення чеків)");
            Console.WriteLine("3. Постачання (надходження квітів)");
            Console.WriteLine("4. Сервіс та доставка");
            Console.WriteLine("");
            Console.WriteLine("======================== АНАЛІТИКА ========================");
            Console.WriteLine("5. Аналітика (статистика продажів)");
            Console.WriteLine("");
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("0. Вихід з програми");
            Console.WriteLine("");
            Console.WriteLine("-----------------------------------------------------------");
            Console.Write("Виберіть номер опції (0-5): ");
            Console.ResetColor();

            double choice = Check();

            switch (choice)
            {
                case 1:
                    FlowerPurchase();
                    break;
                case 2:
                    Console.WriteLine("Ця функція тимчасово не доступна!");
                    Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                    Console.ReadKey();
                    Main(args);
                    break;
                case 3:
                    Console.WriteLine("Ця функція тимчасово не доступна!");
                    Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                    Console.ReadKey();
                    Main(args);
                    break;
                case 4:
                    ServiceMenu();
                    break;
                case 5:
                    Console.WriteLine("Ця функція тимчасово не доступна!");
                    Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                    Console.ReadKey();
                    Main(args);
                    break;
                case 0:
                    Console.WriteLine("Вихід з програми. До побачення!");
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    Console.ReadKey();
                    Main(args);
                    break;
            }
        }

        // ================= ПОКУПКА КВІТІВ =================
        public static void FlowerPurchase()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("================ Покупка квітів ==================");
            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine("Квіти в наявності:");
            Console.WriteLine("Троянда - 80 грн/шт");
            Console.WriteLine("Лілія - 150 грн/шт");
            Console.WriteLine("Тюльпан - 60 грн/шт");
            Console.WriteLine("Ромашка - 20 грн/шт");
            Console.WriteLine("Півонія - 240 грн/шт");
            Console.WriteLine("Хризантема - 85 грн/шт");
            Console.ReadLine();

            Console.WriteLine("==== Введіть кількість квітів ====");

            double rosePrice = 80;
            double lilyPrice = 150;
            double tulipPrice = 60;
            double chamomilePrice = 20;
            double peonyPrice = 240;
            double chrysanthemumPrice = 85;

            Console.Write("Троянди (шт): ");
            double rose = Check();

            Console.Write("Лілії (шт): ");
            double lily = Check();

            Console.Write("Тюльпани (шт): ");
            double tulip = Check();

            Console.Write("Ромашки (шт): ");
            double chamomile = Check();

            Console.Write("Півонії (шт): ");
            double peony = Check();

            Console.Write("Хризантеми (шт): ");
            double chrysanthemum = Check();

            Console.WriteLine();

            double totalRose = rose * rosePrice;
            double totalLily = lily * lilyPrice;
            double totalTulip = tulip * tulipPrice;
            double totalChamomile = chamomile * chamomilePrice;
            double totalPeony = peony * peonyPrice;
            double totalChrysanthemum = chrysanthemum * chrysanthemumPrice;

            double totalPrice = totalRose + totalLily + totalTulip +
                                totalChamomile + totalPeony + totalChrysanthemum;

            Console.WriteLine("Загальна сума: " + totalPrice + " грн");

            double discount;
            if (totalPrice >= 5000)
                discount = 30;
            else if (totalPrice >= 2000)
                discount = 10;
            else
                discount = 0;

            Console.WriteLine("Знижка: " + discount + "%");

            double discountAmount = totalPrice * discount / 100;
            discountAmount = Math.Round(discountAmount, 2);
            Console.WriteLine("Сума зі знижкою: " + discountAmount + " грн");

            double sqrtValue = Math.Sqrt(totalPrice);
            sqrtValue = Math.Round(sqrtValue, 2);
            Console.WriteLine("Квадратний корінь від суми: " + sqrtValue);

            Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("       Дякуємо за покупку!");
            Console.WriteLine("Ви придбали:");
            Console.WriteLine("Троянди - " + rose + " шт");
            Console.WriteLine("Лілії - " + lily + " шт");
            Console.WriteLine("Тюльпани - " + tulip + " шт");
            Console.WriteLine("Ромашки - " + chamomile + " шт");
            Console.WriteLine("Півонії - " + peony + " шт");
            Console.WriteLine("Хризантеми - " + chrysanthemum + " шт");
            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey();
            Console.ResetColor();
            Main(new string[] { });
        }

        // ================= ПЕРЕВІРКА ВВЕДЕННЯ (РЕКУРСІЯ) =================
        public static double Check()
        {
            double number = 0;
            try
            {
               number = double.Parse(Console.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
                Console.Write("Введіть число ще раз: ");
                return Check(); // рекурсія
            }
            return number;
        }

        // ================= СЕРВІСНЕ МЕНЮ =================
        public static void ServiceMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==========================================================");
            Console.WriteLine("|        СЕРВІС ТА ДОСТАВКА КВІТІВ                       |");
            Console.WriteLine("==========================================================");

            Console.WriteLine("1. Замовити доставку");
            Console.WriteLine("2. Перевірити статус замовлення");
            Console.WriteLine("3. Скасувати замовлення");
            Console.WriteLine("4. Повернення товару");
            Console.WriteLine("");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("0. Повернутися до головного меню");
            Console.WriteLine("----------------------------------------------------------");
            Console.Write("Введіть номер опції (0-4): ");

            double choice = Check();

            switch (choice)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                    Console.WriteLine("Ця функція тимчасово не доступна!");
                    Console.ReadKey();
                    ServiceMenu();
                    break;
                case 0:
                    Main(new string[] { });
                    break;
                default:
                    Console.WriteLine("Некоректний вибір!");
                    Console.ReadKey();
                    ServiceMenu();
                    break;
            }
            Console.ResetColor();
        }
    }
}

