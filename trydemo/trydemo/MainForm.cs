using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace trydemo
{
    public partial class MainForm : Form
    {
        private RomanovTryDemoEntities _context;
        private List<Products> _allProducts;
        private List<Orders> _allOrders;
        private string _imagesPath;
        private ContextMenuStrip _productContextMenu;
        private ContextMenuStrip _orderContextMenu;
        private Products _selectedProduct;
        private Orders _selectedOrder;
        private Users _currentUser;
        private Label lblUserInfo;
        private Label lblAccessLevel;

        public MainForm()
        {
            try
            {
                InitializeComponent();

                // Отладочное сообщение
                MessageBox.Show("Конструктор MainForm начал работу", "Отладка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _currentUser = LoginForm.CurrentUser;
                _imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

                // Проверяем, что _currentUser не null
                if (_currentUser == null)
                {
                    MessageBox.Show("Ошибка: пользователь не авторизован", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                MessageBox.Show($"Пользователь: {_currentUser.FullName}, Роль: {_currentUser.Role}",
                    "Отладка", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Сначала создаем метки пользователя
                InitializeUserLabels();

                // Затем применяем права
                ApplyUserPermissions();

                // Инициализируем папку изображений
                InitializeImagesFolder();

                // Запускаем таймер
                timerRefresh.Start();

                // Создаем контекстные меню
                CreateContextMenus();

                // Применяем шрифт
                SetFontToTimesNewRoman(this);

                // Назначаем контекстные меню
                if (_productContextMenu != null)
                    flowLayoutPanel.ContextMenuStrip = _productContextMenu;

                if (_orderContextMenu != null && tabOrders != null && tabOrders.Enabled)
                    flowLayoutPanelOrders.ContextMenuStrip = _orderContextMenu;

                // Подписываемся на события
                flowLayoutPanel.MouseDown += flowLayoutPanel_MouseDown;

                if (flowLayoutPanelOrders != null)
                    flowLayoutPanelOrders.MouseDown += flowLayoutPanelOrders_MouseDown;

                MessageBox.Show("Конструктор MainForm завершил работу успешно", "Отладка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании формы: {ex.Message}\n\n" +
                    $"Подробности: {ex.InnerException?.Message}\n\n" +
                    $"StackTrace: {ex.StackTrace}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void InitializeUserLabels()
        {
            // Создаем метки для информации о пользователе
            lblUserInfo = new Label();
            lblAccessLevel = new Label();

            // Настройка lblUserInfo
            lblUserInfo.Dock = DockStyle.Top;
            lblUserInfo.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.DarkBlue;
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            lblUserInfo.Padding = new Padding(0, 0, 20, 0);
            lblUserInfo.Height = 25;
            lblUserInfo.BackColor = Color.FromArgb(240, 240, 240);

            // Настройка lblAccessLevel
            lblAccessLevel.Dock = DockStyle.Bottom;
            lblAccessLevel.Font = new Font("Times New Roman", 9F);
            lblAccessLevel.TextAlign = ContentAlignment.MiddleLeft;
            lblAccessLevel.Padding = new Padding(20, 0, 0, 0);
            lblAccessLevel.Height = 25;
            lblAccessLevel.BackColor = Color.FromArgb(240, 240, 240);

            // Добавляем их на форму
            this.Controls.Add(lblUserInfo);
            this.Controls.Add(lblAccessLevel);

            // Перемещаем остальные контролы
            panelHeader.Location = new Point(0, lblUserInfo.Height);
            panelHeader.Height = 40;
            tabControl.Location = new Point(0, panelHeader.Top + panelHeader.Height);
            tabControl.Height = this.Height - panelHeader.Height - panelStatus.Height - lblUserInfo.Height - lblAccessLevel.Height;
            panelStatus.Location = new Point(0, this.Height - panelStatus.Height - lblAccessLevel.Height);
        }

        private void CreateContextMenus()
        {
            // Контекстное меню для товаров
            _productContextMenu = new ContextMenuStrip();

            var addProductItem = new ToolStripMenuItem("Добавить товар");
            var editProductItem = new ToolStripMenuItem("Редактировать");
            var deleteProductItem = new ToolStripMenuItem("Удалить");
            var viewProductItem = new ToolStripMenuItem("Просмотреть детали");

            addProductItem.Click += AddProduct_Click;
            editProductItem.Click += EditProduct_Click;
            deleteProductItem.Click += DeleteProduct_Click;
            viewProductItem.Click += ViewProduct_Click;

            _productContextMenu.Items.AddRange(new ToolStripItem[]
            {
                addProductItem,
                new ToolStripSeparator(),
                editProductItem,
                viewProductItem,
                new ToolStripSeparator(),
                deleteProductItem
            });

            // Контекстное меню для заказов
            _orderContextMenu = new ContextMenuStrip();

            var addOrderItem = new ToolStripMenuItem("Добавить заказ");
            var editOrderItem = new ToolStripMenuItem("Редактировать");
            var deleteOrderItem = new ToolStripMenuItem("Удалить");
            var viewOrderDetailsItem = new ToolStripMenuItem("Детали заказа");

            addOrderItem.Click += добавитьЗаказToolStripMenuItem_Click;
            editOrderItem.Click += EditOrder_Click;
            deleteOrderItem.Click += DeleteOrder_Click;
            viewOrderDetailsItem.Click += ViewOrderDetails_Click;

            _orderContextMenu.Items.AddRange(new ToolStripItem[]
            {
                addOrderItem,
                new ToolStripSeparator(),
                editOrderItem,
                viewOrderDetailsItem,
                new ToolStripSeparator(),
                deleteOrderItem
            });
        }

        private void InitializeImagesFolder()
        {
            try
            {
                if (!Directory.Exists(_imagesPath))
                {
                    Directory.CreateDirectory(_imagesPath);
                    lblStatus.Text = "Создана папка для изображений: " + _imagesPath;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка создания папки изображений: " + ex.Message;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            InitializeUserPanel();
        }

        private void InitializeUserPanel()
        {
            // Добавляем кнопку выхода в заголовок
            Button btnLogout = new Button();
            btnLogout.Text = "Выйти";
            btnLogout.Font = new Font("Times New Roman", 9F);
            btnLogout.Size = new Size(80, 30);
            btnLogout.Location = new Point(panelHeader.Width - 90, 5);
            btnLogout.Click += (s, ev) => выходИзАккаунтаToolStripMenuItem_Click(s, ev);
            panelHeader.Controls.Add(btnLogout);
        }

        private void SetFontToTimesNewRoman(Control control)
        {
            control.Font = new Font("Times New Roman", control.Font.Size, control.Font.Style);
            foreach (Control child in control.Controls)
            {
                SetFontToTimesNewRoman(child);
            }
        }

        private void ApplyUserPermissions()
        {
            // Обновляем заголовок с указанием роли
            lblUserInfo.Text = $"{_currentUser.FullName} | {_currentUser.Role}";

            // Применяем права доступа в зависимости от роли
            switch (_currentUser.Role)
            {
                case "Администратор":
                    // Админ видит всё
                    EnableAdminFeatures();
                    break;

                case "Менеджер":
                    // Менеджер может только редактировать существующие
                    EnableManagerFeatures();
                    break;

                case "Авторизированный клиент":
                    // Клиент может только смотреть
                    EnableClientFeatures();
                    break;

                case "Неавторизованный пользователь":
                    // Гость имеет минимальные права
                    EnableGuestFeatures();
                    break;

                default:
                    EnableGuestFeatures();
                    break;
            }
        }

        private void EnableAdminFeatures()
        {
            // Все вкладки доступны
            tabProducts.Enabled = true;
            tabOrders.Enabled = true;

            // Все пункты меню доступны
            добавитьТоварToolStripMenuItem.Enabled = true;
            просмотрЗаказовToolStripMenuItem.Enabled = true;
            добавитьЗаказToolStripMenuItem.Enabled = true;

            // Контекстные меню - проверяем существование элементов
            if (_productContextMenu != null && _productContextMenu.Items.Count > 0)
            {
                _productContextMenu.Items[0].Enabled = true; // Добавить товар

                if (_productContextMenu.Items.Count > 2)
                    _productContextMenu.Items[2].Enabled = true; // Редактировать

                if (_productContextMenu.Items.Count > 6)
                    _productContextMenu.Items[6].Enabled = true; // Удалить
            }

            if (_orderContextMenu != null && _orderContextMenu.Items.Count > 0)
            {
                _orderContextMenu.Items[0].Enabled = true; // Добавить заказ

                if (_orderContextMenu.Items.Count > 2)
                    _orderContextMenu.Items[2].Enabled = true; // Редактировать

                if (_orderContextMenu.Items.Count > 6)
                    _orderContextMenu.Items[6].Enabled = true; // Удалить
            }

            lblAccessLevel.Text = "Уровень доступа: Полный (Администратор)";
            lblAccessLevel.ForeColor = Color.Green;
        }

        private void EnableManagerFeatures()
        {
            // Все вкладки доступны
            tabProducts.Enabled = true;
            tabOrders.Enabled = true;

            // Менеджер не может добавлять новые заказы, только редактировать существующие
            добавитьТоварToolStripMenuItem.Enabled = false;
            добавитьЗаказToolStripMenuItem.Enabled = false;
            просмотрЗаказовToolStripMenuItem.Enabled = true;

            // Контекстные меню - проверяем существование элементов
            if (_productContextMenu != null && _productContextMenu.Items.Count > 0)
            {
                _productContextMenu.Items[0].Enabled = false; // Не может добавлять товары

                if (_productContextMenu.Items.Count > 2)
                    _productContextMenu.Items[2].Enabled = true;  // Может редактировать

                if (_productContextMenu.Items.Count > 6)
                    _productContextMenu.Items[6].Enabled = false; // Не может удалять
            }

            if (_orderContextMenu != null && _orderContextMenu.Items.Count > 0)
            {
                _orderContextMenu.Items[0].Enabled = false; // Не может добавлять заказы

                if (_orderContextMenu.Items.Count > 2)
                    _orderContextMenu.Items[2].Enabled = true;  // Может редактировать

                if (_orderContextMenu.Items.Count > 6)
                    _orderContextMenu.Items[6].Enabled = false; // Не может удалять
            }

            lblAccessLevel.Text = "Уровень доступа: Ограниченный (Менеджер)";
            lblAccessLevel.ForeColor = Color.Orange;
        }

        private void EnableClientFeatures()
        {
            // Клиент видит только товары
            tabProducts.Enabled = true;
            tabOrders.Enabled = false;
            tabControl.TabPages.Remove(tabOrders);

            // Только просмотр товаров
            добавитьТоварToolStripMenuItem.Enabled = false;
            просмотрЗаказовToolStripMenuItem.Enabled = false;
            добавитьЗаказToolStripMenuItem.Enabled = false;

            // Контекстное меню только для просмотра - проверяем существование элементов
            if (_productContextMenu != null && _productContextMenu.Items.Count > 0)
            {
                _productContextMenu.Items[0].Enabled = false; // Не может добавлять

                if (_productContextMenu.Items.Count > 2)
                    _productContextMenu.Items[2].Enabled = false; // Не может редактировать

                if (_productContextMenu.Items.Count > 6)
                    _productContextMenu.Items[6].Enabled = false; // Не может удалять
            }

            // Убираем меню заказов
            заказыToolStripMenuItem.Visible = false;

            lblAccessLevel.Text = "Уровень доступа: Только просмотр (Клиент)";
            lblAccessLevel.ForeColor = Color.Blue;
        }

        private void EnableGuestFeatures()
        {
            // Гость видит только товары
            tabProducts.Enabled = true;
            tabOrders.Enabled = false;
            tabControl.TabPages.Remove(tabOrders);

            // Только просмотр
            добавитьТоварToolStripMenuItem.Enabled = false;
            просмотрЗаказовToolStripMenuItem.Enabled = false;
            добавитьЗаказToolStripMenuItem.Enabled = false;

            // Убираем контекстное меню
            flowLayoutPanel.ContextMenuStrip = null;

            // Убираем меню заказов
            заказыToolStripMenuItem.Visible = false;
            действияToolStripMenuItem.Visible = false;

            lblAccessLevel.Text = "Уровень доступа: Гость (Только просмотр товаров)";
            lblAccessLevel.ForeColor = Color.Gray;
        }

        private void LoadProducts()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Загрузка товаров...";
                Application.DoEvents();

                _context = new RomanovTryDemoEntities();
                _allProducts = _context.Products.ToList();

                lblStatus.Text = $"Загружено {_allProducts.Count} товаров";
                DisplayProducts();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка загрузки товаров";
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}\n\n" +
                    $"Подробности: {ex.InnerException?.Message}",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void LoadOrders()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Загрузка заказов...";
                Application.DoEvents();

                _context = new RomanovTryDemoEntities();
                _allOrders = _context.Orders.ToList();

                lblStatus.Text = $"Загружено {_allOrders.Count} заказов";
                DisplayOrders();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка загрузки заказов";
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void DisplayProducts()
        {
            flowLayoutPanel.SuspendLayout();
            flowLayoutPanel.Controls.Clear();

            if (_allProducts == null || !_allProducts.Any())
            {
                Label emptyLabel = new Label
                {
                    Text = "Товары не найдены",
                    Font = new Font("Times New Roman", 14),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    Height = 50
                };
                flowLayoutPanel.Controls.Add(emptyLabel);
                flowLayoutPanel.ResumeLayout();
                return;
            }

            foreach (var product in _allProducts)
            {
                var productCard = new ProductCard
                {
                    Width = 375,
                    Height = 228,
                    Margin = new Padding(5),
                    Product = product
                };

                productCard.CardClick += ProductCard_Click;
                productCard.CardDoubleClick += ProductCard_DoubleClick;
                productCard.ContextMenuEditRequested += ProductCard_EditRequested;
                productCard.ContextMenuDeleteRequested += ProductCard_DeleteRequested;

                flowLayoutPanel.Controls.Add(productCard);
            }

            int highDiscountCount = _allProducts.Count(p => p.Discount > 15);
            int outOfStockCount = _allProducts.Count(p => p.Quantity == 0);

            string stats = $"Товаров: {_allProducts.Count}";
            if (highDiscountCount > 0)
                stats += $", Скидка >15%: {highDiscountCount}";
            if (outOfStockCount > 0)
                stats += $", Нет в наличии: {outOfStockCount}";

            lblStatus.Text = stats;
            flowLayoutPanel.ResumeLayout();
        }

        private void DisplayOrders()
        {
            flowLayoutPanelOrders.SuspendLayout();
            flowLayoutPanelOrders.Controls.Clear();

            if (_allOrders == null || !_allOrders.Any())
            {
                Label emptyLabel = new Label
                {
                    Text = "Заказы не найдены",
                    Font = new Font("Times New Roman", 14),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    Height = 50
                };
                flowLayoutPanelOrders.Controls.Add(emptyLabel);
                flowLayoutPanelOrders.ResumeLayout();
                return;
            }

            foreach (var order in _allOrders)
            {
                var orderCard = new OrderCard
                {
                    Width = 400,
                    Height = 180,
                    Margin = new Padding(10),
                    Order = order
                };

                orderCard.CardClick += OrderCard_Click;
                orderCard.CardDoubleClick += OrderCard_DoubleClick;

                flowLayoutPanelOrders.Controls.Add(orderCard);
            }

            int newOrders = _allOrders.Count(o => o.Status == "new");
            int processingOrders = _allOrders.Count(o => o.Status == "processing");
            int readyOrders = _allOrders.Count(o => o.Status == "ready");
            int deliveredOrders = _allOrders.Count(o => o.Status == "delivered");

            string stats = $"Всего заказов: {_allOrders.Count}";
            if (newOrders > 0) stats += $", Новые: {newOrders}";
            if (processingOrders > 0) stats += $", В обработке: {processingOrders}";
            if (readyOrders > 0) stats += $", Готовы: {readyOrders}";
            if (deliveredOrders > 0) stats += $", Выданы: {deliveredOrders}";

            lblStatus.Text = stats;
            flowLayoutPanelOrders.ResumeLayout();
        }

        #region Обработчики товаров
        private void ProductCard_EditRequested(object sender, ProductCardClickEventArgs e)
        {
            _selectedProduct = e.Product;
            EditProduct_Click(sender, e);
        }

        private void ProductCard_DeleteRequested(object sender, ProductCardClickEventArgs e)
        {
            _selectedProduct = e.Product;
            DeleteProduct_Click(sender, e);
        }

        private void ProductCard_Click(object sender, ProductCardClickEventArgs e)
        {
            if (e.Product == null) return;

            _selectedProduct = e.Product;

            foreach (Control control in flowLayoutPanel.Controls)
            {
                if (control is ProductCard card)
                {
                    card.BackColor = Color.White;
                }
            }

            if (sender is ProductCard clickedCard)
            {
                clickedCard.BackColor = ColorTranslator.FromHtml("#00FA9A");
            }

            if (sender is ProductCard cardInfo)
            {
                lblStatus.Text = cardInfo.GetProductInfo();
            }
        }

        private void ProductCard_DoubleClick(object sender, ProductCardClickEventArgs e)
        {
            if (e.Product == null) return;
            ShowProductDetails(e.Product);
        }

        private void ShowProductDetails(Products product)
        {
            string details = $"ДЕТАЛЬНАЯ ИНФОРМАЦИЯ О ТОВАРЕ\n\n" +
                           $"Артикул: {product.ArticleNumber}\n" +
                           $"Наименование: {product.Name}\n" +
                           $"Категория: {product.Category}\n" +
                           $"Производитель: {product.Manufacturer}\n" +
                           $"Поставщик: {product.Supplier}\n" +
                           $"Описание: {product.Description}\n" +
                           $"Цена: {product.Price:N0} ₽\n" +
                           $"Скидка: {product.Discount}%\n";

            if (product.Discount > 0)
            {
                decimal finalPrice = product.Price * (100 - product.Discount) / 100;
                details += $"Итоговая цена: {finalPrice:N0} ₽\n";
            }

            details += $"Ед. измерения: {product.Unit}\n" +
                      $"На складе: {product.Quantity} шт.";

            if (product.Quantity == 0)
            {
                details += " ⚠";
            }

            MessageBox.Show(details, $"Товар: {product.Name}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            // Только админ может добавлять товары
            if (_currentUser.Role != "Администратор")
            {
                MessageBox.Show("Только администратор может добавлять товары", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var editForm = new EditProductForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void EditProduct_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка прав для менеджера/админа
            if (_currentUser.Role != "Администратор" && _currentUser.Role != "Менеджер")
            {
                MessageBox.Show("У вас нет прав для редактирования товаров", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var editForm = new EditProductForm(_selectedProduct))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void DeleteProduct_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Только админ может удалять
            if (_currentUser.Role != "Администратор")
            {
                MessageBox.Show("Только администратор может удалять товары", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить товар:\n" +
                $"{_selectedProduct.Name}\nАртикул: {_selectedProduct.ArticleNumber}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var context = new RomanovTryDemoEntities())
                    {
                        var productToDelete = context.Products.Find(_selectedProduct.Id);
                        if (productToDelete != null)
                        {
                            var orderDetails = context.OrderDetails
                                .Where(od => od.ProductId == _selectedProduct.Id)
                                .ToList();

                            if (orderDetails.Any())
                            {
                                MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            context.Products.Remove(productToDelete);
                            context.SaveChanges();

                            MessageBox.Show("Товар успешно удален", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadProducts();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления товара: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ViewProduct_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            ShowProductDetails(_selectedProduct);
        }

        private void flowLayoutPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var point = flowLayoutPanel.PointToClient(Cursor.Position);
                foreach (Control control in flowLayoutPanel.Controls)
                {
                    if (control is ProductCard card && control.Bounds.Contains(point))
                    {
                        ProductCard_Click(card, new ProductCardClickEventArgs(card.Product));
                        break;
                    }
                }

                _productContextMenu.Show(Cursor.Position);
            }
        }
        #endregion

        #region Обработчики заказов
        private void OrderCard_Click(object sender, OrderCardClickEventArgs e)
        {
            if (e.Order == null) return;

            _selectedOrder = e.Order;

            foreach (Control control in flowLayoutPanelOrders.Controls)
            {
                if (control is OrderCard card)
                {
                    card.BackColor = Color.White;
                }
            }

            if (sender is OrderCard clickedCard)
            {
                clickedCard.BackColor = ColorTranslator.FromHtml("#00FA9A");
            }

            if (sender is OrderCard cardInfo)
            {
                lblStatus.Text = cardInfo.GetOrderInfo();
            }
        }

        private void OrderCard_DoubleClick(object sender, OrderCardClickEventArgs e)
        {
            if (e.Order == null) return;
            ShowOrderDetails(e.Order);
        }

        private void ShowOrderDetails(Orders order)
        {
            string statusText = GetStatusText(order.Status);
            string details = $"ДЕТАЛЬНАЯ ИНФОРМАЦИЯ О ЗАКАЗЕ\n\n" +
                           $"Номер заказа: #{order.OrderNumber}\n" +
                           $"Статус: {statusText}\n" +
                           $"Дата заказа: {order.OrderDate.ToString("dd.MM.yyyy")}\n" +
                           $"Дата выдачи: {(order.DeliveryDate.HasValue ? order.DeliveryDate.Value.ToString("dd.MM.yyyy") : "Не указана")}\n";

            // Получаем адрес пункта выдачи
            try
            {
                using (var context = new RomanovTryDemoEntities())
                {
                    var pickupPoint = context.PickupPoints.Find(order.PickupPointId);
                    if (pickupPoint != null)
                    {
                        details += $"Пункт выдачи: {pickupPoint.Address}\n";
                    }
                }
            }
            catch { }

            MessageBox.Show(details, $"Заказ #{order.OrderNumber}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string GetStatusText(string status)
        {
            if (string.IsNullOrEmpty(status)) return "Новый";

            switch (status.ToLower())
            {
                case "new": return "Новый";
                case "processing": return "В обработке";
                case "ready": return "Готов к выдаче";
                case "delivered": return "Выдан";
                case "completed": return "Завершен";
                case "cancelled": return "Отменен";
                default: return status;
            }
        }

        private void EditOrder_Click(object sender, EventArgs e)
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Менеджер и админ могут редактировать
            if (_currentUser.Role != "Администратор" && _currentUser.Role != "Менеджер")
            {
                MessageBox.Show("У вас нет прав для редактирования заказов", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var editForm = new EditOrderForm(_selectedOrder))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void DeleteOrder_Click(object sender, EventArgs e)
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Только админ может удалять заказы
            if (_currentUser.Role != "Администратор")
            {
                MessageBox.Show("Только администратор может удалять заказы", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить заказ:\n" +
                $"Номер: {_selectedOrder.OrderNumber}\nСтатус: {GetStatusText(_selectedOrder.Status)}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var context = new RomanovTryDemoEntities())
                    {
                        var orderToDelete = context.Orders.Find(_selectedOrder.Id);
                        if (orderToDelete != null)
                        {
                            // Удаляем детали заказа
                            var orderDetails = context.OrderDetails
                                .Where(od => od.OrderId == _selectedOrder.Id)
                                .ToList();

                            foreach (var detail in orderDetails)
                            {
                                context.OrderDetails.Remove(detail);
                            }

                            context.Orders.Remove(orderToDelete);
                            context.SaveChanges();

                            MessageBox.Show("Заказ успешно удален", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadOrders();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ViewOrderDetails_Click(object sender, EventArgs e)
        {
            if (_selectedOrder == null) return;
            ShowOrderDetails(_selectedOrder);
        }

        private void flowLayoutPanelOrders_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var point = flowLayoutPanelOrders.PointToClient(Cursor.Position);
                foreach (Control control in flowLayoutPanelOrders.Controls)
                {
                    if (control is OrderCard card && control.Bounds.Contains(point))
                    {
                        OrderCard_Click(card, new OrderCardClickEventArgs(card.Order));
                        break;
                    }
                }

                _orderContextMenu.Show(Cursor.Position);
            }
        }
        #endregion

        #region Обработчики меню
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void обновитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabProducts)
                LoadProducts();
            else if (tabControl.SelectedTab == tabOrders)
                LoadOrders();
        }

        private void добавитьТоварToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddProduct_Click(sender, e);
        }

        private void просмотрЗаказовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabOrders;
            if (_allOrders == null)
                LoadOrders();
        }

        private void добавитьЗаказToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Только админ может добавлять заказы
            if (_currentUser.Role != "Администратор")
            {
                MessageBox.Show("Только администратор может добавлять заказы", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var editForm = new EditOrderForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    if (tabControl.SelectedTab == tabOrders)
                        LoadOrders();
                    else
                        tabControl.SelectedTab = tabOrders;
                }
            }
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Каталог товаров - Обувной магазин\n\n" +
                "Версия 1.0\n" +
                "© 2024 Обувной магазин\n\n" +
                "Приложение для управления каталогом товаров.\n" +
                "Требования к оформлению:\n" +
                "- Шрифт Times New Roman\n" +
                "- Основной фон: белый\n" +
                "- Дополнительный фон: #7FFF00\n" +
                "- Цвет акцентирования: #00FA9A",
                "О программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void выходИзАккаунтаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?",
                "Выход из аккаунта",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                new LoginForm().Show();
            }
        }
        #endregion

        #region Обработчики вкладок и таймера
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabOrders && _allOrders == null)
            {
                LoadOrders();
            }
            else if (tabControl.SelectedTab == tabProducts && _allProducts == null)
            {
                LoadProducts();
            }

            UpdateTitle();
        }

        private void UpdateTitle()
        {
            if (tabControl.SelectedTab == tabProducts)
            {
                lblTitle.Text = $"КАТАЛОГ ТОВАРОВ ({(_allProducts?.Count ?? 0)} товаров)";
            }
            else if (tabControl.SelectedTab == tabOrders)
            {
                lblTitle.Text = $"УПРАВЛЕНИЕ ЗАКАЗАМИ ({(_allOrders?.Count ?? 0)} заказов)";
            }
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            if (_context != null)
            {
                try
                {
                    if (tabControl.SelectedTab == tabProducts)
                    {
                        var count = _context.Products.Count();
                        lblTitle.Text = $"КАТАЛОГ ТОВАРОВ ({count} товаров) [обновлено: {DateTime.Now:HH:mm:ss}]";
                    }
                    else if (tabControl.SelectedTab == tabOrders)
                    {
                        var count = _context.Orders.Count();
                        lblTitle.Text = $"УПРАВЛЕНИЕ ЗАКАЗАМИ ({count} заказов) [обновлено: {DateTime.Now:HH:mm:ss}]";
                    }
                }
                catch
                {
                    // Игнорируем ошибки
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
            timerRefresh.Stop();
        }
        #endregion
    }
}