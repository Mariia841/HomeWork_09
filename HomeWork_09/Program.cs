
using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Text;


class Program
{
    private static string connectionString =
                                        @"Data Source = DESKTOP-46T7L36\SQLEXPRESS; 
                                        Initial Catalog = SportShop;
                                        Integrated Security = true; TrustServerCertificate=True;
";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Додати нову продажу");
            Console.WriteLine("2. Відобразити продажі за період");
            Console.WriteLine("3. Показати останню покупку клієнта");
            Console.WriteLine("4. Видалити клієнта або працівника");
            Console.WriteLine("5. Показати продавця з найбільшою сумою продаж");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddSale(); break;
                case "2": ShowSalesByPeriod(); break;
                case "3": ShowLastPurchase(); break;
                case "4": DeletePerson(); break;
                case "5": BestSeller(); break;
                case "0": return;
                default: Console.WriteLine("Невірний вибір!"); break;
            }
        }
    }

    static void AddSale()
    {
        Console.Write("ID товару: ");
        int productId = int.Parse(Console.ReadLine());
        Console.Write("Ціна: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.Write("Кількість: ");
        int quantity = int.Parse(Console.ReadLine());
        Console.Write("ID працівника: ");
        int employeeId = int.Parse(Console.ReadLine());
        Console.Write("ID клієнта: ");
        int clientId = int.Parse(Console.ReadLine());

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string sql = "INSERT INTO Salles(ProductId, Price, Quantity, EmployeeId, ClientId) " +
                         "VALUES(@p, @price, @q, @e, @c)";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@p", productId);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@q", quantity);
                cmd.Parameters.AddWithValue("@e", employeeId);
                cmd.Parameters.AddWithValue("@c", clientId);
                cmd.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Продаж додано!");
    }

    static void ShowSalesByPeriod()
    {
        Console.Write("Початкова дата (yyyy-mm-dd): ");
        string start = Console.ReadLine();
        Console.Write("Кінцева дата (yyyy-mm-dd): ");
        string end = Console.ReadLine();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string sql = @"SELECT s.Id, p.Name, c.FullName, e.FullName, s.Price, s.Quantity
                           FROM Salles s
                           JOIN Products p ON s.ProductId = p.Id
                           JOIN Clients c ON s.ClientId = c.Id
                           JOIN Employees e ON s.EmployeeId = e.Id
                           WHERE s.Id IN (
                                SELECT Id FROM Salles
                                WHERE CAST(s.Id AS Date) BETWEEN @start AND @end
                           )";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"ID:{reader[0]} Товар:{reader[1]} Клієнт:{reader[2]} Продавець:{reader[3]} Сума:{reader[4]} x {reader[5]}");
                }
            }
        }
    }


    static void ShowLastPurchase()
    {
        Console.Write("Введіть ім'я клієнта: ");
        string name = Console.ReadLine();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string sql = @"SELECT TOP 1 p.Name, s.Price, s.Quantity, s.Id
                           FROM Salles s
                           JOIN Products p ON s.ProductId = p.Id
                           JOIN Clients c ON s.ClientId = c.Id
                           WHERE c.FullName LIKE @name
                           ORDER BY s.Id DESC";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Console.WriteLine($"Остання покупка: {reader[0]}, Сума: {reader[1]}, Кількість: {reader[2]}");
                }
                else
                {
                    Console.WriteLine("❌ Немає покупок");
                }
            }
        }
    }


    static void DeletePerson()
    {
        Console.Write("Видалити (1 - клієнт, 2 - працівник): ");
        if (!int.TryParse(Console.ReadLine(), out int type))
        {
            Console.WriteLine("Невірний вибір.");
            return;
        }
        Console.Write("Введіть ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Невірний ID.");
            return;
        }

        string table;
        switch (type)
        {
            case 1:
                table = "Clients";
                break;
            case 2:
                table = "Employees";
                break;
            default:
                Console.WriteLine("Невірний тип!");
                return;
        }

        string sql = $"DELETE FROM {table} WHERE Id = @id";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                int rowsAffected = cmd.ExecuteNonQuery();
                Console.WriteLine(rowsAffected > 0 ? "Видалено!" : "Не знайдено");
            }
        }
    }

    static void BestSeller()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string sql = @"SELECT TOP 1 e.FullName, SUM(s.Price * s.Quantity) AS Total
                           FROM Salles s
                           JOIN Employees e ON s.EmployeeId = e.Id
                           GROUP BY e.FullName
                           ORDER BY Total DESC";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Console.WriteLine($"🏆 Найкращий продавець: {reader[0]} (Сума: {reader[1]})");
                }
            }
        }
    }
}