using System.Text.Json;
using RestaurantOMS.Models;

namespace RestaurantOMS.Data
{
    public class FileRepository
    {
        private readonly string _menuFile = "menu.json";
        private readonly string _ordersFile = "orders.json";
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

        public List<MenuItem> LoadMenu()
        {
            if (!File.Exists(_menuFile))
            {
                var defaultMenu = new List<MenuItem>
                {
                    new() { Id = 1, Name = "Jollof Rice & Grilled Chicken", Category = "Main", Price = 4500m },
                    new() { Id = 2, Name = "Fried Rice & Peppered Beef", Category = "Main", Price = 4000m },
                    new() { Id = 3, Name = "Pounded Yam & Egusi Soup", Category = "Main", Price = 5000m },
                    new() { Id = 4, Name = "Plantain (Dodo) Portion", Category = "Side", Price = 1000m },
                    new() { Id = 5, Name = "Chapman", Category = "Drink", Price = 1500m },
                    new() { Id = 6, Name = "Bottled Water", Category = "Drink", Price = 500m }
                };
                SaveMenu(defaultMenu);
                return defaultMenu;
            }

            try
            {
                return JsonSerializer.Deserialize<List<MenuItem>>(File.ReadAllText(_menuFile)) ?? new();
            }
            catch
            {
                return new List<MenuItem>();
            }
        }

        public void SaveMenu(List<MenuItem> menu) =>
            File.WriteAllText(_menuFile, JsonSerializer.Serialize(menu, _options));

        public List<Order> LoadOrders()
        {
            if (!File.Exists(_ordersFile)) return new List<Order>();

            try
            {
                return JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(_ordersFile)) ?? new();
            }
            catch
            {
                return new List<Order>();
            }
        }

        public void SaveOrders(List<Order> orders) =>
            File.WriteAllText(_ordersFile, JsonSerializer.Serialize(orders, _options));
    }
}