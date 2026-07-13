namespace PatterOrder
{
    /// <summary>
    /// Receiver ("Получатель").
    /// Это класс, который умеет РЕАЛЬНО делать работу: готовить, отменять, менять блюдо.
    /// Он ничего не знает про паттерн Command — это обычный "рабочий" класс,
    /// который мог бы существовать в проекте и без паттерна.
    /// Вся магия Command в том, что мы не вызываем его методы напрямую,
    /// а оборачиваем каждый вызов в отдельный объект-команду.
    /// </summary>
    internal class Kitchen
    {
        public void PrepareDish(string dish)
        {
            Console.WriteLine($"[Кухня] Начинаем готовить: {dish}");
        }

        public void CancelDish(string dish)
        {
            Console.WriteLine($"[Кухня] Отменяем приготовление: {dish}");
        }

        public void ChangeDish(string oldDish, string newDish)
        {
            Console.WriteLine($"[Кухня] Меняем блюдо \"{oldDish}\" на \"{newDish}\"");
        }
    }
}
