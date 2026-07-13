namespace PatterOrder
{
    /// <summary>
    /// Command ("Команда").
    /// Общий интерфейс для всех команд. Именно он позволяет Invoker'у (официанту)
    /// работать с любыми командами одинаково, не зная, что каждая из них делает внутри.
    ///
    /// Execute() — выполнить действие.
    /// Undo()    — отменить то, что сделал Execute(). Именно наличие Undo — то,
    ///             что паттерн Command даёт "бесплатно" и что невозможно получить,
    ///             просто вызывая Kitchen.PrepareDish(...) напрямую.
    /// </summary>
    internal interface ICommand
    {
        void Execute();
        void Undo();
    }
}
