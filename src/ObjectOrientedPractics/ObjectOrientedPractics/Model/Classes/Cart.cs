using System.ComponentModel;

public class Cart : ICloneable
{
    /// <summary>
    /// Список товаров покупателя.
    /// </summary>
    public BindingList<Item> Items { get; set; }

    /// <summary>
    /// Подсчет стоимости товаров в корзине покупателя.
    /// </summary>
    public double Amount
    {
        get
        {
            if (Items == null || Items.Count == 0)
            {
                return 0.0;
            }

            double sum = 0.0;
            foreach (Item item in Items)
            {
                sum += item.Cost;
            }

            return sum;
        }
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Cart"/>.
    /// </summary>
    /// <param name="items">Список товаров в корзине покупателя.</param>
    public Cart(BindingList<Item> items)
    {
        Items = items;
    }

    /// <inheritdoc />
    public object Clone()
    {
        return new Cart(Items);
    }
}