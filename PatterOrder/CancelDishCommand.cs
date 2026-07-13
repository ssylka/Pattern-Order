namespace PatterOrder
{
    /// <summary>
    /// Concrete Command — половина примера готова, половина — твоё задание 
    /// (см. README.md, часть 1).
    ///
    /// Execute() уже реализован — используй его как образец стиля.
    /// Undo() тебе нужно дописать самому: подумай, что логически является
    /// "отменой отмены" блюда. Правильный ответ — снова его приготовить.
    /// </summary>
    internal class CancelDishCommand : ICommand
    {
        private readonly Kitchen _kitchen;
        private readonly string _dish;

        public CancelDishCommand(Kitchen kitchen, string dish)
        {
            _kitchen = kitchen;
            _dish = dish;
        }

        public void Execute()
        {
            _kitchen.CancelDish(_dish);
        }

        public void Undo()
        {
            _kitchen.PrepareDish(_dish);
        }
    }
}
