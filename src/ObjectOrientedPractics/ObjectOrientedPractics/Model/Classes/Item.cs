public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
{
    /// <summary>
    /// Возникает при изменении названия товара.
    /// </summary>
    public event EventHandler<EventArgs> NameChanged;
    /// <summary>
    /// Возникает при изменении стоимости товара.
    /// </summary>
    public event EventHandler<EventArgs> CostChanged;
    /// <summary>
    /// Возникает при изменении описания товара.
    /// </summary>
    public event EventHandler<EventArgs> InfoChanged;

    private static int _count;
    private readonly int _id;
    private string _name;
    private string _info;
    private float _cost;

    /// <summary>
    /// Название товара.
    /// </summary>
    public string Name
    {
        get { return _name; }
        set
        {
            if (ValueValidator.AssertStringOnLength(value, 200, "Name") && _name != value)
            {
                _name = value;
                NameChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Описание товара.
    /// </summary>
    public string Info
    {
        get { return _info; }
        set
        {
            if (ValueValidator.AssertStringOnLength(value, 1000, "Info") && _info != value)
            {
                _info = value;
                InfoChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Стоимость товара.
    /// </summary>
    public float Cost
    {
        get { return _cost; }
        set
        {
            if (ValueValidator.AssertFloatOnSize(value, 100000, "Cost") && _cost != value)
            {
                _cost = value;
                CostChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// ID товара.
    /// </summary>
    public int Id
    {
        get { return _id; }
    }

    /// <summary>
    /// Категория товара.
    /// </summary>
    public Category Category { get; set; }

    /// <inheritdoc />
    public int CompareTo(Item? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Cost.CompareTo(other.Cost);
    }

    /// <inheritdoc />
    public bool Equals(Item? other)
    {
        return (other is not null && other.Name == Name && other.Cost == Cost);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as Item);
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Item"/>.
    /// </summary>
    /// <param name="name">Название товара.</param>
    /// <param name="info">Информация о товаре.</param>
    /// <param name="cost">Цена товара.</param>
    /// <param name="category">Категория товара.</param>
    public Item(string name, string info, float cost, Category category)
    {
        _count++;
        _id = _count;
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;
    }

    /// <inheritdoc />
    public object Clone()
    {
        return new Item(Name, Info, Cost, Category);
    }

    public Item()
    {
        _count++;
        _id = _count;
        Category = Category.none;
    }
}