using System.ComponentModel;

public static class DataTools
{
    /// <summary>
    /// Проверка выше ли цена 5000.
    /// </summary>
    /// <param name="item">Товар.</param>
    /// <returns>true - выше, false - нет.</returns>
    public static bool ConditionCost(Item item)
    {
        return item.Cost > 5000;
    }

    /// <summary>
    /// Проверка принадлежности к категории.
    /// </summary>
    /// <param name="item">Товар.</param>
    /// <returns>true - категория указана, false - категория указана 'none'.</returns>
    public static bool ConditionCategory(Item item)
    {
        return item.Category != Category.none;
    }

    /// <summary>
    /// Фильтрация товаров по критерию.
    /// </summary>
    /// <param name="items">Список товаров.</param>
    /// <param name="condition">Критерий проверки.</param>
    /// <returns>Список товаров, проходящих фильтрацию.</returns>
    public static BindingList<Item> Filter(BindingList<Item> items, Func<Item, bool> condition)
    {
        BindingList<Item> filteredItems = new BindingList<Item>();

        foreach (Item item in items)
        {
            if (condition(item))
            {
                filteredItems.Add(item);
            }
        }

        return filteredItems;
    }

    /// <summary>
    /// Сортировка товаров по выбранному способу.
    /// </summary>
    /// <param name="items">Список товаров.</param>
    /// <param name="compare">Вариант сортировки.</param>
    /// <returns>Отсортированный список товаров.</returns>
    public static BindingList<Item> SortedList(BindingList<Item> items, Func<Item, Item, bool> compare)
    {
        BindingList<Item> sortedItems = new BindingList<Item>();
        foreach (Item item in items)
        {
            sortedItems.Add(item);
        }

        for (int i = 0; i < sortedItems.Count; i++)
        {
            for (int j = 1; j < sortedItems.Count; j++)
            {
                if (compare(sortedItems[j], sortedItems[j - 1]))
                {
                    Item temp = sortedItems[j];
                    sortedItems[j] = sortedItems[j - 1];
                    sortedItems[j - 1] = temp;
                }
            }
        }

        return sortedItems;
    }
}