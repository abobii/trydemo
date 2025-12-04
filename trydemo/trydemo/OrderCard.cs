using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace trydemo
{
    public partial class OrderCard : UserControl
    {
        private Orders _order;
        private RomanovTryDemoEntities _context;

        public event EventHandler<OrderCardClickEventArgs> CardClick;
        public event EventHandler<OrderCardClickEventArgs> CardDoubleClick;

        public OrderCard()
        {
            InitializeComponent();
            SetFontToTimesNewRoman(this);
            this.DoubleBuffered = true;
            _context = new RomanovTryDemoEntities();
        }

        private void SetFontToTimesNewRoman(Control control)
        {
            control.Font = new Font("Times New Roman", control.Font.Size, control.Font.Style);
            foreach (Control child in control.Controls)
            {
                SetFontToTimesNewRoman(child);
            }
        }

        public Orders Order
        {
            get => _order;
            set
            {
                _order = value;
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            if (_order == null) return;

            try
            {
                // Вместо номера заказа показываем артикул товара
                string productInfo = GetProductArticleFromOrder();
                lblOrderNumber.Text = $"Артикул: {productInfo}";

                lblStatus.Text = GetStatusText(_order.Status);

                // Адрес пункта выдачи
                lblPickupPoint.Text = GetPickupPointAddress();

                // Даты
                string orderDateStr = _order.OrderDate.ToString("dd.MM.yyyy");
                string deliveryDateStr = "Не указана";

                if (_order.DeliveryDate.HasValue)
                {
                    deliveryDateStr = _order.DeliveryDate.Value.ToString("dd.MM.yyyy");
                }

                lblOrderDate.Text = $"Дата заказа: {orderDateStr}";
                lblDeliveryDate.Text = $"Выдача: {deliveryDateStr}";

                ApplyStatusStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления карточки заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetProductArticleFromOrder()
        {
            try
            {
                // Получаем первый товар из заказа
                var orderDetail = _context.OrderDetails
                    .FirstOrDefault(od => od.OrderId == _order.Id);

                if (orderDetail != null)
                {
                    var product = _context.Products
                        .FirstOrDefault(p => p.Id == orderDetail.ProductId);

                    if (product != null)
                    {
                        return product.ArticleNumber;
                    }
                }

                // Если не нашли товар, проверяем другие детали заказа
                var allOrderDetails = _context.OrderDetails
                    .Where(od => od.OrderId == _order.Id)
                    .ToList();

                if (allOrderDetails.Count > 0)
                {
                    var products = _context.Products
                        .Where(p => allOrderDetails.Select(od => od.ProductId).Contains(p.Id))
                        .ToList();

                    if (products.Count == 1)
                    {
                        return products.First().ArticleNumber;
                    }
                    else if (products.Count > 1)
                    {
                        return $"{products.First().ArticleNumber} (+{products.Count - 1})";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения артикула товара: {ex.Message}");
            }

            return "Без артикула";
        }

        private string GetPickupPointAddress()
        {
            // Загружаем адрес из базы по PickupPointId
            try
            {
                using (var context = new RomanovTryDemoEntities())
                {
                    var pickupPoint = context.PickupPoints.Find(_order.PickupPointId);
                    if (pickupPoint != null)
                        return pickupPoint.Address;
                }
            }
            catch { }

            return "Не указан";
        }

        private string GetStatusText(string status)
        {
            if (status == "new") return "Новый";
            else if (status == "processing") return "В обработке";
            else if (status == "ready") return "Готов к выдаче";
            else if (status == "delivered") return "Завершен";
            else if (status == "cancelled") return "Отменен";
            else return status;
        }

        private Color GetStatusColor(string status)
        {
            if (status == "new") return Color.LightBlue;
            else if (status == "processing") return Color.LightYellow;
            else if (status == "ready") return Color.LightGreen;
            else if (status == "delivered") return Color.LightGray;
            else if (status == "cancelled") return Color.LightCoral;
            else return Color.White;
        }

        private void ApplyStatusStyling()
        {
            if (_order == null) return;

            panelMain.BackColor = GetStatusColor(_order.Status);
            SetForeColorForPanel(Color.Black);
        }

        private void SetForeColorForPanel(Color color)
        {
            foreach (Control control in panelMain.Controls)
            {
                if (control is Label label)
                {
                    label.ForeColor = color;
                }
            }
        }

        private void PanelMain_Click(object sender, EventArgs e)
        {
            OnCardClick();
        }

        private void PanelMain_DoubleClick(object sender, EventArgs e)
        {
            OnCardDoubleClick();
        }

        protected virtual void OnCardClick()
        {
            CardClick?.Invoke(this, new OrderCardClickEventArgs(_order));
        }

        protected virtual void OnCardDoubleClick()
        {
            CardDoubleClick?.Invoke(this, new OrderCardClickEventArgs(_order));
        }

        public string GetOrderInfo()
        {
            if (_order == null) return "";

            string productArticle = GetProductArticleFromOrder();
            return $"Заказ #{_order.OrderNumber} | Артикул: {productArticle} | {GetStatusText(_order.Status)}";
        }
    }

    public class OrderCardClickEventArgs : EventArgs
    {
        public Orders Order { get; }

        public OrderCardClickEventArgs(Orders order)
        {
            Order = order;
        }
    }
}