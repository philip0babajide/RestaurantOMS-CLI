using RestaurantOMS.Data;
using RestaurantOMS.Models;

namespace RestaurantOMS.Services
{
    public class OrderService
    {
        private readonly FileRepository _repo;
        private readonly List<Order> _orders;
        private readonly List<MenuItem> _menu;

        public OrderService(FileRepository repo)
        {
            _repo = repo;
            _menu = _repo.LoadMenu();
            _orders = _repo.LoadOrders();
        }

        public List<MenuItem> GetAvailableMenu() => _menu.Where(m => m.IsAvailable).ToList();

        public Order CreateOrder(string customerName, int tableNumber, List<(int menuId, int qty)> selections)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name cannot be empty.");
            if (tableNumber <= 0)
                throw new ArgumentException("Table number must be greater than zero.");
            if (selections == null || selections.Count == 0)
                throw new ArgumentException("Order must contain at least one item.");

            var order = new Order
            {
                OrderId = _orders.Count == 0 ? 1001 : _orders.Max(o => o.OrderId) + 1,
                CustomerName = customerName.Trim(),
                TableNumber = tableNumber
            };

            foreach (var (menuId, qty) in selections)
            {
                if (qty <= 0)
                    throw new ArgumentException("Quantity must be greater than zero.");

                var menuItem = _menu.FirstOrDefault(m => m.Id == menuId && m.IsAvailable)
                    ?? throw new KeyNotFoundException($"Menu item ID {menuId} not found or unavailable.");

                var existing = order.Items.FirstOrDefault(i => i.MenuItemId == menuId);
                if (existing != null)
                {
                    existing.Quantity += qty;
                }
                else
                {
                    order.Items.Add(new OrderItem
                    {
                        MenuItemId = menuItem.Id,
                        ItemName = menuItem.Name,
                        Quantity = qty,
                        UnitPrice = menuItem.Price
                    });
                }
            }

            _orders.Add(order);
            _repo.SaveOrders(_orders);
            return order;
        }

        public bool UpdateOrderStatus(int orderId, OrderStatus newStatus)
        {
            var order = _orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null) return false;

            order.Status = newStatus;
            _repo.SaveOrders(_orders);
            return true;
        }

        public List<Order> GetActiveOrders() =>
            _orders.Where(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled).ToList();

        public List<Order> GetCompletedOrders() =>
            _orders.Where(o => o.Status == OrderStatus.Completed).ToList();
    }
}