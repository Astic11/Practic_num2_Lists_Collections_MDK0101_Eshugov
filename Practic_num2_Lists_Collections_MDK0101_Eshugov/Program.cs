// Practic_num2_Lists_Collections_MDK0101_Eshugov

using System;
using System.Collections.Generic;
using System.Linq;

namespace Practic_num2_Lists_Collections_MDK0101_Eshugov
{
    // Класс Product
    public class Product
    {
        // Свойства
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        // Конструктор
        public Product(string name, decimal price, string category)
        {
            Name = name;
            Price = price;
            Category = category;
        }

        // Метод для вывода информации о товаре
        public void PrintInfo()
        {
            Console.WriteLine($"Товар: {Name}, Цена: {Price} руб., Категория: {Category}");
        }
    }

    class Program
    {
        static List<Product> products = new List<Product>();

        static void Main(string[] args)
        {
            // Заполняем товары при запуске
            InitializeProducts();
            
            bool exit = false;
            
            while (!exit)
            {
                ShowMenu();
                
                string choice = Console.ReadLine();
                Console.WriteLine();
                
                switch (choice)
                {
                    case "1":
                        ShowAllProducts();
                        break;
                    case "2":
                        SearchByCategory();
                        break;
                    case "3":
                        CalculateTotalSum();
                        break;
                    case "4":
                        ReplaceSpacesInNames();
                        break;
                    case "5":
                        StringOperationsDemo();
                        break;
                    case "6":
                        FindBySubstring();
                        break;
                    case "7":
                        SplitNames();
                        break;
                    case "8":
                        ShowProductLengths();
                        break;
                    case "9":
                        exit = true;
                        Console.WriteLine("Программа завершена. До свидания!");
                        break;
                    default:
                        Console.WriteLine("Ошибка: выберите пункт от 1 до 9");
                        break;
                }
                
                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу, чтобы вернуться в меню...");
                    Console.ReadKey();
                }
            }
        }

        static void InitializeProducts()
        {
            products.Add(new Product("Молоко", 85.50m, "Молочные продукты"));
            products.Add(new Product("Хлеб белый", 45.30m, "Выпечка"));
            products.Add(new Product("Сыр российский", 350.00m, "Молочные продукты"));
            products.Add(new Product("Яблоки красные", 120.00m, "Фрукты"));
            products.Add(new Product("Йогурт питьевой", 60.00m, "Молочные продукты"));
            products.Add(new Product("Батон нарезной", 40.00m, "Выпечка"));
            products.Add(new Product("Бананы", 150.00m, "Фрукты"));
            products.Add(new Product("Сметана 20%", 95.00m, "Молочные продукты"));
            products.Add(new Product("Печенье сладкое", 180.00m, "Выпечка"));
            products.Add(new Product("Апельсины", 200.00m, "Фрукты"));
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("           МАГАЗИН - ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Показать все товары");
            Console.WriteLine("2. Поиск товаров по категории");
            Console.WriteLine("3. Подсчет стоимости всех товаров");
            Console.WriteLine("4. Замена пробелов в названиях на _");
            Console.WriteLine("5. Демонстрация работы со строками (ToUpper/ToLower)");
            Console.WriteLine("6. Поиск товаров по части названия (Contains)");
            Console.WriteLine("7. Разделение названий на слова (Split)");
            Console.WriteLine("8. Длина названий товаров (Length)");
            Console.WriteLine("9. Выход");
            Console.WriteLine("========================================");
            Console.Write("Выберите пункт меню: ");
        }

        static void ShowAllProducts()
        {
            Console.WriteLine("=== ВСЕ ТОВАРЫ ===");
            Console.WriteLine($"Всего товаров: {products.Count}\n");
            
            foreach (Product product in products)
            {
                product.PrintInfo();
            }
        }

        static void SearchByCategory()
        {
            Console.WriteLine("=== ПОИСК ПО КАТЕГОРИИ ===");
            
            // Показываем доступные категории
            Console.WriteLine("\nДоступные категории:");
            List<string> categories = new List<string>();
            
            foreach (Product product in products)
            {
                if (!categories.Contains(product.Category))
                {
                    categories.Add(product.Category);
                    Console.WriteLine($"- {product.Category}");
                }
            }
            
            Console.Write("\nВведите название категории: ");
            string searchCategory = Console.ReadLine();
            
            Console.WriteLine($"\nТовары в категории '{searchCategory}':");
            bool found = false;
            
            foreach (Product product in products)
            {
                if (product.Category.ToLower() == searchCategory.ToLower())
                {
                    product.PrintInfo();
                    found = true;
                }
            }
            
            if (!found)
            {
                Console.WriteLine("Товары в такой категории не найдены.");
            }
        }

        static void CalculateTotalSum()
        {
            Console.WriteLine("=== ПОДСЧЕТ СТОИМОСТИ ===");
            
            decimal totalSum = 0;
            Console.WriteLine("Список товаров с ценами:");
            
            foreach (Product product in products)
            {
                Console.WriteLine($"{product.Name} - {product.Price} руб.");
                totalSum += product.Price;
            }
            
            Console.WriteLine($"\nОбщая стоимость всех товаров: {totalSum} руб.");
        }

        static void ReplaceSpacesInNames()
        {
            Console.WriteLine("=== ЗАМЕНА ПРОБЕЛОВ НА _ ===");
            
            foreach (Product product in products)
            {
                string oldName = product.Name;
                string newName = product.Name.Replace(" ", "_");
                Console.WriteLine($"{oldName} -> {newName}");
            }
        }

        static void StringOperationsDemo()
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ ToUpper() И ToLower() ===");
            
            Console.Write("Введите название товара для демонстрации (или нажмите Enter для первого товара): ");
            string input = Console.ReadLine();
            
            Product demoProduct;
            
            if (string.IsNullOrEmpty(input))
            {
                demoProduct = products[0];
                Console.WriteLine($"\nВыбран первый товар: {demoProduct.Name}");
            }
            else
            {
                // Ищем товар по введенному названию
                demoProduct = products.Find(p => p.Name.ToLower().Contains(input.ToLower()));
                if (demoProduct == null)
                {
                    Console.WriteLine("Товар не найден. Использую первый товар.");
                    demoProduct = products[0];
                }
            }
            
            Console.WriteLine($"\nОригинал: {demoProduct.Name}");
            Console.WriteLine($"Верхний регистр (ToUpper): {demoProduct.Name.ToUpper()}");
            Console.WriteLine($"Нижний регистр (ToLower): {demoProduct.Name.ToLower()}");
        }

        static void FindBySubstring()
        {
            Console.WriteLine("=== ПОИСК ПО ЧАСТИ НАЗВАНИЯ ===");
            
            Console.Write("Введите часть названия для поиска: ");
            string searchText = Console.ReadLine();
            
            if (string.IsNullOrEmpty(searchText))
            {
                Console.WriteLine("Поисковый запрос не может быть пустым.");
                return;
            }
            
            Console.WriteLine($"\nТовары, содержащие '{searchText}':");
            bool found = false;
            
            foreach (Product product in products)
            {
                if (product.Name.ToLower().Contains(searchText.ToLower()))
                {
                    product.PrintInfo();
                    found = true;
                }
            }
            
            if (!found)
            {
                Console.WriteLine("Товары не найдены.");
            }
        }

        static void SplitNames()
        {
            Console.WriteLine("=== РАЗДЕЛЕНИЕ НАЗВАНИЙ НА СЛОВА ===");
            
            foreach (Product product in products.Take(5)) // Показываем первые 5 товаров
            {
                string[] words = product.Name.Split(' ');
                Console.WriteLine($"Название: '{product.Name}'");
                Console.WriteLine($"Количество слов: {words.Length}");
                
                for (int i = 0; i < words.Length; i++)
                {
                    Console.WriteLine($"  Слово {i + 1}: '{words[i]}'");
                }
                Console.WriteLine();
            }
        }

        static void ShowProductLengths()
        {
            Console.WriteLine("=== ДЛИНА НАЗВАНИЙ ТОВАРОВ ===");
            
            // Сортируем по длине названия
            var sortedProducts = products.OrderBy(p => p.Name.Length).ToList();
            
            Console.WriteLine("Названия товаров (от коротких к длинным):");
            foreach (Product product in sortedProducts)
            {
                Console.WriteLine($"Длина: {product.Name.Length,2} симв. - '{product.Name}'");
            }
            
            // Дополнительная информация
            Console.WriteLine($"\nСамое короткое название: '{products.OrderBy(p => p.Name.Length).First().Name}'");
            Console.WriteLine($"Самое длинное название: '{products.OrderByDescending(p => p.Name.Length).First().Name}'");
        }
    }
}