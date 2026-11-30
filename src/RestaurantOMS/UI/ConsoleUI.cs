using RestaurantOMS.Models;
using RestaurantOMS.Services; 

namespace RestaurantOMS.UI
{
    public class ConsoleUI
    {
        private readonly OrderService _orderService;

        public ConsoleUI(OrderService orderService)
        {
            _orderService = orderService;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n==================================================");
                Console.WriteLine("   GROUP 1 - RESTAURANT ORDER MANAGEMENT SYSTEM   ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. View Menu Items");
                Console.WriteLine("2. Place New Customer Order");
                Console.WriteLine("3. View Active Orders");
                Console.WriteLine("4. Update Order Status");
                Console.WriteLine("5. View Completed Orders History");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        DisplayMenu();
                        break;
                    case "2":
                        HandleNewOrder();
                        break;
                    case "3":
                        DisplayActiveOrders();
                        break;
                    case "4":
                        HandleStatusUpdate();
                        break;
                    case "5":
                        DisplayCompletedOrders();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Exiting system. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("[Error] Invalid option. Please enter 0 - 5.");
                        break;
                }
            }
        }

        private void DisplayMenu()
        {
            var menu = _orderService.GetAvailableMenu();
            Console.WriteLine("\n-------------------- MENU --------------------");
            Console.WriteLine($"{"ID",-4} {"Item Name",-30} {"Category",-10} {"Price",10}");
            Console.WriteLine(new string('-', 58));
            foreach (var item in menu)
            {
                Console.WriteLine($"{item.Id,-4} {item.Name,-30} {item.Category,-10} {item.Price,10:N2}");
            }
        }

        private void HandleNewOrder()
        {
            DisplayMenu();
            Console.Write("\nEnter Customer Name: ");
            string customerName = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(customerName))
            {
                Console.WriteLine("[Error] Customer name cannot be empty.");
                return;
            }

            Console.Write("Enter Table Number: ");
            if (!int.TryParse(Console.ReadLine(), out int tableNumber) || tableNumber <= 0)
            {
                Console.WriteLine("[Error] Invalid table number. Must be a positive integer.");
                return;
            }

            var selections = new List<(int menuId, int qty)>();
            while (true)
            {
                Console.Write("Enter Menu Item ID to add (or 0 to finish): ");
                if (!int.TryParse(Console.ReadLine(), out int menuId))
                {
                    Console.WriteLine("[Error] Please enter a valid numeric ID.");
                    continue;
                }
                if (menuId == 0) break;

                Console.Write("Enter Quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
                {
                    Console.WriteLine("[Error] Quantity must be greater than zero.");
                    continue;
                }

                selections.Add((menuId, qty));
                Console.WriteLine("-> Item added to cart.");
            }

            try
            {
                var order = _orderService.CreateOrder(customerName, tableNumber, selections);
                Console.WriteLine("\n[Success] Order created!");
                PrintReceipt(order);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
        }

        private void DisplayActiveOrders()
        {
            var active = _orderService.GetActiveOrders();
            Console.WriteLine("\n---------------- ACTIVE ORDERS ----------------");
            if (active.Count == 0)
            {
                Console.WriteLine("No active orders at the moment.");
                return;
            }

            foreach (var o in active)
            {
                Console.WriteLine($"Order #{o.OrderId} | Table {o.TableNumber} | {o.CustomerName} | Status: [{o.Status}] | Total: {o.TotalAmount:N2}");
            }
        }

        private void HandleStatusUpdate()
        {
            DisplayActiveOrders();
            Console.Write("\nEnter Order ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int orderId))
            {
                Console.WriteLine("[Error] Invalid Order ID.");
                return;
            }

            Console.WriteLine("Select New Status: 1. Preparing | 2. Ready | 3. Completed | 4. Cancelled");
            Console.Write("Choice: ");
            OrderStatus? status = Console.ReadLine() switch
            {
                "1" => OrderStatus.Preparing,
                "2" => OrderStatus.Ready,
                "3" => OrderStatus.Completed,
                "4" => OrderStatus.Cancelled,
                _ => null
            };

            if (status == null)
            {
                Console.WriteLine("[Error] Invalid status choice.");
                return;
            }

            bool updated = _orderService.UpdateOrderStatus(orderId, status.Value);
            Console.WriteLine(updated
                ? $"[Success] Order #{orderId} updated to {status.Value}."
                : $"[Error] Order #{orderId} not found.");
        }

        private void DisplayCompletedOrders()
        {
            var completed = _orderService.GetCompletedOrders();
            Console.WriteLine("\n----------- COMPLETED ORDERS HISTORY -----------");
            if (completed.Count == 0)
            {
                Console.WriteLine("No completed orders recorded yet.");
                return;
            }

            decimal totalRevenue = 0;
            foreach (var o in completed)
            {
                Console.WriteLine($"Order #{o.OrderId} | {o.CreatedAt:yyyy-MM-dd HH:mm} | {o.CustomerName} (Table {o.TableNumber}) | Total: {o.TotalAmount:N2}");
                totalRevenue += o.TotalAmount;
            }
            Console.WriteLine(new string('-', 55));
            Console.WriteLine($"Total Completed Orders: {completed.Count} | Cumulative Revenue: {totalRevenue:N2}");
        }

        private void PrintReceipt(Order order)
        {
            Console.WriteLine("\n================ CUSTOMER RECEIPT ================");
            Console.WriteLine($"Order ID : #{order.OrderId}       Date: {order.CreatedAt:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"Customer : {order.CustomerName}   Table: {order.TableNumber}");
            Console.WriteLine($"Status   : {order.Status}");
            Console.WriteLine(new string('-', 50));
            foreach (var item in order.Items)
            {
                Console.WriteLine($"{item.Quantity}x {item.ItemName,-28} {item.Subtotal,12:N2}");
            }
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"{"Subtotal:",-35} {order.Subtotal,12:N2}");
            Console.WriteLine($"{"VAT (7.5%):",-35} {order.Tax,12:N2}");
            Console.WriteLine($"{"GRAND TOTAL:",-35} {order.TotalAmount,12:N2}");
            Console.WriteLine("==================================================");
        }
    }
}