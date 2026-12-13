using System.ComponentModel;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Возникает при добавлении, удалении или редактировании товара.
        /// </summary>
        public event EventHandler<EventArgs> ItemsChanged;

        private BindingList<Item> _items = new BindingList<Item>();
        private BindingList<Item> _displayedItems = new BindingList<Item>();
        private Item _currentItem;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value ?? new BindingList<Item>();
                UpdateItemsList();
            }
        }


        public ItemsTab()
        {
            InitializeComponent();

            comboBoxSelectedItemCategory.Items.AddRange(Enum.GetNames(typeof(Category)));
            comboBoxOrderBy.SelectedIndex = 0;
            UpdateItemsList();
        }

        /// <summary>
        /// Добавление новой карточки товара.
        /// </summary>
        private void buttonItemsAdd_Click(object sender, EventArgs e)
        {
            _items.Add(new Item("Name", "Info", 0, Category.none));
            ItemsChanged?.Invoke(this, EventArgs.Empty);
            UpdateItemsList();
        }

        /// <summary>
        /// Удаление выбранной карточки товара.
        /// </summary>
        private void buttonItemsRemove_Click(object sender, EventArgs e)
        {
            Item item = listBoxItems.SelectedItem as Item;

            if (item != null)
            {
                _items.Remove(item);
                ItemsChanged?.Invoke(this, EventArgs.Empty);
            }

            UpdateItemsList();
        }

        /// <summary>
        /// Добавление случайного товара.
        /// </summary>
        private void buttonItemsRandom_Click(object sender, EventArgs e)
        {
            _items.Add(ItemFactory.Randomize());
            ItemsChanged?.Invoke(this, EventArgs.Empty);
            UpdateItemsList();
        }

        /// <summary>
        /// Заполнение полей выбранной карточки товара.
        /// </summary>
        private void listBoxItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentItem = listBoxItems.SelectedItem as Item;

            if (_currentItem != null)
            {
                UpdateItemInfo(_currentItem);
            }
            else
            {
                ClearItemInfo();
            }
        }

        /// <summary>
        /// Обновить текст о товаре.
        /// </summary>
        /// <param name="item">Выбранный товар.</param>
        private void UpdateItemInfo(Item item)
        {
            textBoxSelectedItemId.Text = item.Id.ToString();
            textBoxSelectedItemCost.Text = item.Cost.ToString();
            textBoxSelectedItemName.Text = item.Name;
            textBoxSelectedItemDescription.Text = item.Info;
            comboBoxSelectedItemCategory.SelectedIndex = (int)item.Category;
        }

        /// <summary>
        /// Очистить поля с информацией о товаре.
        /// </summary>
        private void ClearItemInfo()
        {
            textBoxSelectedItemId.Text = "";
            textBoxSelectedItemCost.Text = "";
            textBoxSelectedItemName.Text = "";
            textBoxSelectedItemDescription.Text = "";
            comboBoxSelectedItemCategory.SelectedIndex = -1;
        }

        /// <summary>
        /// Сохранение изменений в строке с ценой.
        /// </summary>
        private void textBoxSelectedItemCost_Leave(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите товар!", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!float.TryParse(textBoxSelectedItemCost.Text, out float newCost))
            {
                textBoxSelectedItemCost.BackColor = ColorTranslator.FromHtml(AppColors._error);
                MessageBox.Show("Можно вводить только цифры и , !", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (ValueValidator.AssertFloatOnSize(newCost, 100000, "bool"))
            {
                if (newCost != _currentItem.Cost)
                {
                    _currentItem.Cost = newCost;
                    ItemsChanged?.Invoke(this, EventArgs.Empty);
                    UpdateItemsList();
                }

                textBoxSelectedItemCost.BackColor = Color.White;
            }
            else
            {
                textBoxSelectedItemCost.BackColor = ColorTranslator.FromHtml(AppColors._error);
                MessageBox.Show("Число не должно быть отрицательным и больше 100000 !", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Сохранение названия.
        /// </summary>
        private void textBoxSelectedItemName_Leave(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите товар!", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (ValueValidator.AssertStringOnLength(textBoxSelectedItemName.Text, 200, "bool"))
            {
                if (textBoxSelectedItemName.Text != _currentItem.Name)
                {
                    _currentItem.Name = textBoxSelectedItemName.Text;
                    ItemsChanged?.Invoke(this, EventArgs.Empty);
                    UpdateItemsList();
                }

                textBoxSelectedItemName.BackColor = Color.White;
            }
            else
            {
                textBoxSelectedItemName.BackColor = ColorTranslator.FromHtml(AppColors._error);
                MessageBox.Show("Поле не должно быть пустым и больше 200 символов !", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Сохранение описания.
        /// </summary>
        private void textBoxSelectedItemDescription_Leave(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите товар!", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (ValueValidator.AssertStringOnLength(textBoxSelectedItemDescription.Text, 1000, "bool"))
            {
                if (textBoxSelectedItemDescription.Text != _currentItem.Info)
                {
                    _currentItem.Info = textBoxSelectedItemDescription.Text;
                    ItemsChanged?.Invoke(this, EventArgs.Empty);
                    UpdateItemsList();
                }

                textBoxSelectedItemDescription.BackColor = Color.White;
            }
            else
            {
                textBoxSelectedItemDescription.BackColor = ColorTranslator.FromHtml(AppColors._error);
                MessageBox.Show("Поле не должно быть пустым и больше 1000 символов !", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Сохранение выбранной категории.
        /// </summary>
        private void comboBoxSelectedItemCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите товар!", "Ошибка!",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if ((Category)comboBoxSelectedItemCategory.SelectedIndex != _currentItem.Category)
                {
                    _currentItem.Category = (Category)comboBoxSelectedItemCategory.SelectedIndex;
                    ItemsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Обновление списка при изменении текста поиска.
        /// </summary>
        private void textBoxFind_TextChanged(object sender, EventArgs e)
        {
            UpdateItemsList();
        }

        /// <summary>
        /// Выбор варианта сортировки.
        /// </summary>
        private void comboBoxOrderBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateItemsList();
        }

        /// <summary>
        /// Обновление списка товаров в ListBox.
        /// </summary>
        private void UpdateItemsList()
        {
            Item currentItem = listBoxItems.SelectedItem as Item;

            // StringComparison.OrdinalIgnoreCase - без учета регистра
            _displayedItems = SortedApply(DataTools.Filter(_items, (item) => item.Name.Contains(textBoxFind.Text, StringComparison.OrdinalIgnoreCase)), comboBoxOrderBy.SelectedIndex);
            listBoxItems.DataSource = _displayedItems;

            _currentItem = currentItem;
            if (currentItem != null)
            {
                listBoxItems.SelectedItem = _currentItem;
            }
        }

        /// <summary>
        /// Выбор нужного варианта сортировки.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <param name="index">Номер выбранного метода сортировки.</param>
        /// <returns>Отсортированный список товаров.</returns>
        private BindingList<Item> SortedApply(BindingList<Item> items, int index)
        {
            BindingList<Item> list;

            switch (index)
            {
                // по названию
                case 0:
                    list = DataTools.SortedList(items,
                        (a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase) < 0);
                    break;
                // по цене (по возрастанию)
                case 1:
                    list = DataTools.SortedList(items,
                        (a, b) => a.Cost < b.Cost);
                    break;
                // по цене (по убыванию)
                case 2:
                    list = DataTools.SortedList(items,
                        (a, b) => a.Cost > b.Cost);
                    break;
                // на всякий случай, если способ не выбран
                default:
                    return items;
            }

            return list;
        }
    }
}


