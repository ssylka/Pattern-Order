namespace PatterOrder
{
    /// <summary>
    /// Concrete Command — ЭТО ПОЛНОСТЬЮ ТВОЁ ЗАДАНИЕ (см. README.md, задание 2).
    ///
    /// Метод-получатель для этой команды УЖЕ есть и ждёт тебя:
    ///     Kitchen.ChangeDish(string oldDish, string newDish)
    /// Твоя работа — написать саму команду вокруг него, по образцу
    /// PrepareDishCommand.cs.
    ///
    /// План:
    /// 1. Добавь поля для получателя (Kitchen) и данных, нужных для замены
    ///    (старое блюдо, новое блюдо).
    /// 2. Заполни конструктор.
    /// 3. Execute() должен вызвать _kitchen.ChangeDish(oldDish, newDish).
    /// 4. Undo() должен вернуть всё как было — то есть выполнить обратную
    ///    замену (newDish -> oldDish). Подсказка: это тот же метод ChangeDish,
    ///    просто с переставленными местами аргументами.
    /// </summary>
    internal class ChangeDishCommand : ICommand
    {
        Kitchen _kitchen;
        String _cuttentDish;
        string _previresDish;
        public ChangeDishCommand(Kitchen kitchen, string newDish, string oldDish) { 
            _kitchen = kitchen;
            _cuttentDish = newDish;
            _previresDish = oldDish;
        }

        public void Execute()
        {
            _kitchen.CancelDish(_previresDish);
            _kitchen.PrepareDish(_cuttentDish);
        }

        public void Undo()
        {
            _kitchen.CancelDish(_cuttentDish);
            _kitchen.PrepareDish(_previresDish);

        }
    }
}
