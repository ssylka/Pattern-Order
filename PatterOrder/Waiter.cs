namespace PatterOrder
{
    /// <summary>
    /// Invoker ("Инициатор").
    /// Официант не знает, что такое "приготовить" или "отменить" блюдо —
    /// он знает только один универсальный интерфейс ICommand с Execute()/Undo().
    /// Именно поэтому Waiter можно использовать для ЛЮБЫХ команд, даже тех,
    /// которые появятся в проекте завтра — его код при этом не изменится ни на строку.
    ///
    /// Дополнительный бонус: раз официант хранит историю команд, он "бесплатно"
    /// получает Undo последнего действия — стек команд для этого и нужен.
    /// </summary>
    internal class Waiter
    {
        private readonly Stack<ICommand> _history = new();

        public void Take(ICommand command)
        {
            command.Execute();
            _history.Push(command);
        }
        /// <summary>
        /// Rejects and deletes a lust command
        /// </summary>
        public void UndoLast()
        {
            if (_history.Count == 0)
            {
                Console.WriteLine("[Официант] Отменять нечего.");
                return;
            }

            var command = _history.Pop();
            command.Undo();
        }
    }
}
