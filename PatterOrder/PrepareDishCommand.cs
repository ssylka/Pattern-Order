namespace PatterOrder
{
    /// <summary>
    /// Concrete Command — готовый пример для изучения.
    ///
    /// Обрати внимание на структуру:
    /// 1. Команда хранит ссылку на получателя (_kitchen) — она не умеет готовить сама,
    ///    она просто знает, КОГО и КАК попросить это сделать.
    /// 2. Команда хранит все данные, нужные для выполнения (_dish) — на момент создания
    ///    команды мы ещё можем не знать, когда именно она выполнится.
    /// 3. Execute() вызывает нужный метод получателя.
    /// 4. Undo() умеет "откатить" именно то действие, которое сделал Execute()
    ///    (в данном случае — отменить приготовление того же блюда).
    /// </summary>
    internal class PrepareDishCommand : ICommand
    {
        private readonly Kitchen _kitchen;
        private readonly string _dish;

        public PrepareDishCommand(Kitchen kitchen, string dish)
        {
            _kitchen = kitchen;
            _dish = dish;
        }

        public void Execute()
        {
            _kitchen.PrepareDish(_dish);
        }

        public void Undo()
        {
            _kitchen.CancelDish(_dish);
        }
    }
}
