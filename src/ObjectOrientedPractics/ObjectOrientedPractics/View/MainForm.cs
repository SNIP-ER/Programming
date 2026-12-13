namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {
        private Store _store = new Store();

        public MainForm()
        {
            InitializeComponent();
            itemsTab.ItemsChanged += ItemsTab_ItemsChanged;
            cartsTab.OrderCreated += CartsTab_OrderCreated;

            itemsTab.Items = _store.Items;
            customersTab.Customers = _store.Customers;

            cartsTab.Items = _store.Items;
            cartsTab.Customers = _store.Customers;

            ordersTab.Customers = _store.Customers;
        }

        /// <summary>
        /// Обновляет корзины и заказы при изменении товаров.
        /// </summary>
        private void ItemsTab_ItemsChanged(object sender, EventArgs e)
        {
            cartsTab.RefreshData();
            ordersTab.UpdateOrders();
        }

        /// <summary>
        /// Обновляет список заказов при создании нового заказа.
        /// </summary>
        private void CartsTab_OrderCreated(object sender, EventArgs e)
        {
            ordersTab.UpdateOrders();
        }
    }
}
