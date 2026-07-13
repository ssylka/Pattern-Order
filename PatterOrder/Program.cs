namespace PatterOrder
{
    /// <summary>
    /// Client — собирает всю конструкцию вместе.
    /// Client создаёт Receiver (Kitchen), оборачивает нужные действия в
    /// конкретные команды и передаёт их Invoker'у (Waiter). Дальше Waiter
    /// работает только с ICommand и ни разу не упоминает Kitchen напрямую.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            var kitchen = new Kitchen();
            var waiter = new Waiter();

            Console.WriteLine("=== Заказ поступил официанту ===");

            ICommand orderPizza = new PrepareDishCommand(kitchen, "Пицца Маргарита");
            ICommand orderSoup = new PrepareDishCommand(kitchen, "Борщ");

            waiter.Take(orderPizza);
            waiter.Take(orderSoup);

            Console.WriteLine();
            Console.WriteLine("=== Клиент передумал насчёт супа ===");
            ICommand cancelSoup = new CancelDishCommand(kitchen, "Борщ");
            waiter.Take(cancelSoup);

            Console.WriteLine();
            Console.WriteLine("=== Официант отменяет последнее действие (Undo) ===");
            waiter.UndoLast(); 

            Console.WriteLine();
            Console.WriteLine("=== Место для проверки задания 2 (ChangeDishCommand) ===");

            ICommand changeDish = new ChangeDishCommand(kitchen, "Пицца Маргарита", "Пицца Пепперони");
            waiter.Take(changeDish);
            waiter.UndoLast();
        }
    }
}
