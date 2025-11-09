using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_Kachorovskyi_OOP
{
    /*
     * ========================================================================
     * 1. ВИЗНАЧЕННЯ МОДЕЛЕЙ (Класи Товар, Користувач, Замовлення)
     * ========================================================================
     */

    /// <summary>
    /// 1.1. Клас "Товар"
    /// Містить інформацію про товар, включаючи рейтинг для пошуку.
    /// </summary>
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public double Rating { get; set; } // Додано для завдання з пошуку

        public Product(string name, double price, string description, string category, double rating)
        {
            Name = name;
            Price = price;
            Description = description;
            Category = category;
            Rating = rating;
        }

        public override string ToString()
        {
            return $"[{Category}] {Name} - {Price:C} (Рейтинг: {Rating}/5.0)";
        }
    }

    /// <summary>
    /// 1.2. Клас "Користувач"
    /// Зберігає логін, пароль та історію замовлень.
    /// </summary>
    public class User
    {
        public string Login { get; set; }
        public string Password { get; private set; } // Інкапсуляція
        public List<Order> PurchaseHistory { get; set; }

        public User(string login, string password)
        {
            Login = login;
            Password = password; // У реальному проекті тут має бути хешування
            PurchaseHistory = new List<Order>();
        }

        public bool CheckPassword(string pass)
        {
            return Password == pass;
        }
    }

    /// <summary>
    /// 1.3. Клас "Замовлення"
    /// Зберігає список товарів, статус та загальну вартість.
    /// </summary>
    public class Order
    {
        public List<Product> Products { get; set; }
        public double TotalCost { get; private set; }
        public string Status { get; set; }
        public User Customer { get; private set; }

        public Order(User customer, List<Product> products)
        {
            Customer = customer;
            Products = products;
            Status = "Pending"; // Статус за замовчуванням
            CalculateTotalCost();
        }

        private void CalculateTotalCost()
        {
            // Використовуємо LINQ для підрахунку суми
            TotalCost = Products.Sum(product => product.Price);
        }
    }

    /*
     * ========================================================================
     * 2. ІНТЕРФЕЙС ПОШУКУ
     * ========================================================================
     */

    /// <summary>
    /// 2.1. Інтерфейс "ISearchable"
    /// Визначає контракт для пошуку товарів за різними критеріями.
    /// </summary>
    public interface ISearchable
    {
        List<Product> SearchByPrice(double min, double max);
        List<Product> SearchByCategory(string category);
        List<Product> SearchByRating(double minRating);
    }

    /*
     * ========================================================================
     * 3. КЛАС "МАГАЗИН" (Управління та реалізація інтерфейсу)
     * ========================================================================
     */

    /// <summary>
    /// 3.1. Клас "Магазин"
    /// Керує користувачами, товарами, замовленнями
    /// ТА реалізує інтерфейс ISearchable.
    /// </summary>
    public class Store : ISearchable
    {
        // Інкапсуляція: списки є приватними, доступ через методи
        private List<Product> _products = new List<Product>();
        private List<User> _users = new List<User>();
        private List<Order> _orders = new List<Order>();

        // Методи управління
        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public void AddUser(User user)
        {
            _users.Add(user);
        }

        public User GetUser(string login, string password)
        {
            User user = _users.FirstOrDefault(u => u.Login == login);
            if (user != null && user.CheckPassword(password))
            {
                return user;
            }
            return null; // Невірний логін або пароль
        }

        public Order CreateOrder(User user, List<Product> products)
        {
            Order newOrder = new Order(user, products);
            _orders.Add(newOrder);
            user.PurchaseHistory.Add(newOrder); // Додаємо до історії користувача
            return newOrder;
        }

        // --- РЕАЛІЗАЦІЯ ІНТЕРФЕЙСУ ISearchable ---

        public List<Product> SearchByPrice(double min, double max)
        {
            // Використовуємо LINQ
            return _products.Where(p => p.Price >= min && p.Price <= max).ToList();
        }

        public List<Product> SearchByCategory(string category)
        {
            return _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Product> SearchByRating(double minRating)
        {
            return _products.Where(p => p.Rating >= minRating).ToList();
        }

        // --- Консольний UI для пошуку ---

        public void RunConsoleSearch()
        {
            Console.WriteLine("\n--- 🔍 Ласкаво просимо до Пошуку! ---");
            while (true)
            {
                Console.WriteLine("\nОберiть критерiй пошуку:");
                Console.WriteLine("1. За категорiєю");
                Console.WriteLine("2. За цiною (дiапазон)");
                Console.WriteLine("3. За рейтингом (вiд)");
                Console.WriteLine("4. Показати всi товари");
                Console.WriteLine("q. Вихiд");
                Console.Write("> ");
                string choice = Console.ReadLine();

                List<Product> results = new List<Product>();

                switch (choice)
                {
                    case "1":
                        Console.Write("  Введiть категорiю (Ноутбуки, Смартфони): ");
                        string category = Console.ReadLine();
                        results = SearchByCategory(category);
                        break;
                    case "2":
                        Console.Write("  Введiть мін. цiну: ");
                        double min = double.Parse(Console.ReadLine());
                        Console.Write("  Введiть макс. цiну: ");
                        double max = double.Parse(Console.ReadLine());
                        results = SearchByPrice(min, max);
                        break;
                    case "3":
                        Console.Write("  Введiть мiнiмальний рейтинг (0.0 - 5.0): ");
                        double rating = double.Parse(Console.ReadLine());
                        results = SearchByRating(rating);
                        break;
                    case "4":
                        results = _products; // Повертаємо всі
                        break;
                    case "q":
                        return; // Вихід з циклу
                    default:
                        Console.WriteLine("  Невiрний вибiр. Спробуйте ще раз.");
                        continue;
                }

                // Друк результатів
                Console.WriteLine($"\n--- Знайдено ({results.Count}) ---");
                if (results.Count == 0)
                {
                    Console.WriteLine("  Нiчого не знайдено за вашим запитом.");
                }
                else
                {
                    foreach (var product in results)
                    {
                        Console.WriteLine($"  {product}");
                    }
                }
            }
        }
    }

    /*
     * ========================================================================
     * 4. ГОЛОВНА ПРОГРАМА (Точка входу)
     * ========================================================================
     */

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // 1. Створюємо магазин
            Store myStore = new Store();

            // 2. Додаємо тестові дані
            SetupSampleData(myStore);

            // 3. Імітація входу користувача
            Console.WriteLine("--- Iмітацiя Входу ---");
            User currentUser = myStore.GetUser("user1", "pass123");

            if (currentUser != null)
            {
                Console.WriteLine($"Вітаємо, {currentUser.Login}!");

                // 4. Імітація створення замовлення
                List<Product> cart = new List<Product>
            {
                // Припустимо, користувач додав у кошик ноутбук і мишку
                myStore.SearchByCategory("Ноутбуки").First(),
                myStore.SearchByCategory("Аксесуари").First()
            };

                Order newOrder = myStore.CreateOrder(currentUser, cart);
                Console.WriteLine("\n--- Створено Замовлення ---");
                Console.WriteLine($"  Замовник: {newOrder.Customer.Login}");
                Console.WriteLine($"  Статус: {newOrder.Status}");
                Console.WriteLine($"  Загальна вартiсть: {newOrder.TotalCost:C}");
                Console.WriteLine("  Товари в замовленнi:");
                foreach (var item in newOrder.Products)
                {
                    Console.WriteLine($"    - {item.Name}");
                }
            }
            else
            {
                Console.WriteLine("Невiрний логiн або пароль.");
            }

            // 5. Запуск консольного пошуку
            myStore.RunConsoleSearch();
        }

        /// <summary>
        /// Допоміжний метод для заповнення магазину тестовими даними
        /// (як вимагається в уточненні "всі дані, як список товарів...")
        /// </summary>
        public static void SetupSampleData(Store store)
        {
            // Додаємо користувачів
            store.AddUser(new User("user1", "pass123"));
            store.AddUser(new User("user2", "qwerty"));

            // Додаємо товари
            store.AddProduct(new Product("Ноутбук Dell XPS 15", 45000, "Потужний ноутбук", "Ноутбуки", 4.8));
            store.AddProduct(new Product("iPhone 15 Pro", 52000, "Новий смартфон Apple", "Смартфони", 4.9));
            store.AddProduct(new Product("Samsung Galaxy S23", 38000, "Флагман Samsung", "Смартфони", 4.7));
            store.AddProduct(new Product("Миша Logitech MX Master 3", 3500, "Ергономiчна миша", "Аксесуари", 4.5));
            store.AddProduct(new Product("Ноутбук Lenovo Yoga", 32000, "Тонкий ноутбук-трансформер", "Ноутбуки", 4.4));
        }
    }
}
