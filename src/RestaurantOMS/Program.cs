using RestaurantOMS.Data;
using RestaurantOMS.Services;
using RestaurantOMS.UI;

var repository = new FileRepository();
var orderService = new OrderService(repository);
var ui = new ConsoleUI(orderService);

ui.Run();