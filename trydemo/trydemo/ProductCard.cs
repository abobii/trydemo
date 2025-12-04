using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace trydemo
{
    public partial class ProductCard : UserControl
    {
        private trydemo.Products _product;
        private string _imagesPath;
        private ContextMenuStrip _cardContextMenu;

        public event EventHandler<ProductCardClickEventArgs> CardClick;
        public event EventHandler<ProductCardClickEventArgs> CardDoubleClick;
        public event EventHandler<ProductCardClickEventArgs> ContextMenuEditRequested;
        public event EventHandler<ProductCardClickEventArgs> ContextMenuDeleteRequested;

        public ProductCard()
        {
            InitializeComponent();
            SetFontToTimesNewRoman(this);
            _imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            this.DoubleBuffered = true;
            CreateCardContextMenu();

            // Инициализация текста
            lblDescription.Text = "";
            lblManufacturer.Text = "";
            lblSupplier.Text = "";
            lblPrice.Text = "";
            lblUnit.Text = "";
            lblQuantity.Text = "";
            lblDiscount.Text = "";
            lblFinalPrice.Text = "";
            lblName.Text = "";
            lblCategory.Text = "";
        }

        private void CreateCardContextMenu()
        {
            _cardContextMenu = new ContextMenuStrip();

            var editItem = new ToolStripMenuItem("Редактировать");
            var deleteItem = new ToolStripMenuItem("Удалить");
            var viewItem = new ToolStripMenuItem("Просмотреть детали");

            editItem.Click += (s, e) => OnContextMenuAction("edit");
            deleteItem.Click += (s, e) => OnContextMenuAction("delete");
            viewItem.Click += (s, e) => OnContextMenuAction("view");

            _cardContextMenu.Items.AddRange(new ToolStripItem[]
            {
                editItem,
                viewItem,
                new ToolStripSeparator(),
                deleteItem
            });

            this.ContextMenuStrip = _cardContextMenu;
            panelMain.ContextMenuStrip = _cardContextMenu;
        }

        private void OnContextMenuAction(string action)
        {
            if (_product == null) return;

            switch (action)
            {
                case "edit":
                    OnCardClick(); // Сначала выделяем
                    ContextMenuEditRequested?.Invoke(this, new ProductCardClickEventArgs(_product));
                    break;
                case "delete":
                    OnCardClick(); // Сначала выделяем
                    ContextMenuDeleteRequested?.Invoke(this, new ProductCardClickEventArgs(_product));
                    break;
                case "view":
                    OnCardDoubleClick();
                    break;
            }
        }

        private void SetFontToTimesNewRoman(Control control)
        {
            control.Font = new Font("Times New Roman", control.Font.Size, control.Font.Style);
            foreach (Control child in control.Controls)
            {
                SetFontToTimesNewRoman(child);
            }
        }

        public trydemo.Products Product
        {
            get => _product;
            set
            {
                _product = value;
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            if (_product == null) return;

            try
            {
                // Обновляем текстовые поля
                lblName.Text = _product.Name ?? "";
                lblCategory.Text = _product.Category ?? "";

                string description = _product.Description ?? "";
                if (description.Length > 40)
                {
                    description = description.Substring(0, 37) + "...";
                }
                lblDescription.Text = description;

                lblManufacturer.Text = _product.Manufacturer ?? "";
                lblSupplier.Text = _product.Supplier ?? "";
                lblUnit.Text = _product.Unit ?? "";
                lblQuantity.Text = _product.Quantity.ToString();
                lblDiscount.Text = $"{_product.Discount}%";

                // Загружаем изображение
                LoadProductImage();

                // Обновляем отображение цены
                UpdatePriceDisplay();

                // Применяем стили
                ApplyStyling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления карточки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductImage()
        {
            try
            {
                pictureBoxPhoto.Image = null;

                if (_product == null)
                {
                    LoadPlaceholderImage();
                    return;
                }

                // Проверяем существование папки
                if (!Directory.Exists(_imagesPath))
                {
                    LoadPlaceholderImage();
                    return;
                }

                // 1. Попробуем загрузить по ID товара
                if (_product.Id > 0)
                {
                    string[] extensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };
                    foreach (string ext in extensions)
                    {
                        string imagePath = Path.Combine(_imagesPath, _product.Id.ToString() + ext);
                        if (File.Exists(imagePath))
                        {
                            pictureBoxPhoto.Image = Image.FromFile(imagePath);
                            return;
                        }
                    }
                }

                // 2. Попробуем из поля Photo (если там номер)
                if (_product.Photo != null && !string.IsNullOrEmpty(_product.Photo.ToString()))
                {
                    string photoName = _product.Photo.ToString().Trim();
                    var match = System.Text.RegularExpressions.Regex.Match(photoName, @"\d+");
                    if (match.Success)
                    {
                        string number = match.Value;
                        string[] extensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };

                        foreach (string ext in extensions)
                        {
                            string imagePath = Path.Combine(_imagesPath, number + ext);
                            if (File.Exists(imagePath))
                            {
                                pictureBoxPhoto.Image = Image.FromFile(imagePath);
                                return;
                            }
                        }
                    }
                }

                // 3. Если ничего не нашли - используем placeholder
                LoadPlaceholderImage();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки изображения для товара {_product?.Id}: {ex.Message}");
                LoadPlaceholderImage();
            }
        }

        private void LoadPlaceholderImage()
        {
            try
            {
                string placeholderPath = Path.Combine(_imagesPath, "picture.png");
                if (File.Exists(placeholderPath))
                {
                    pictureBoxPhoto.Image = Image.FromFile(placeholderPath);
                }
                else
                {
                    pictureBoxPhoto.Image = CreateDefaultPlaceholder();
                }
            }
            catch
            {
                pictureBoxPhoto.Image = CreateDefaultPlaceholder();
            }
        }

        private Image CreateDefaultPlaceholder()
        {
            Bitmap bmp = new Bitmap(68, 74);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (Font font = new Font("Times New Roman", 8))
                using (SolidBrush brush = new SolidBrush(Color.DarkGray))
                {
                    string text = "Нет фото";
                    SizeF textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                        (bmp.Width - textSize.Width) / 2,
                        (bmp.Height - textSize.Height) / 2);
                }
            }
            return bmp;
        }

        private void UpdatePriceDisplay()
        {
            if (_product == null) return;

            if (_product.Discount > 0)
            {
                decimal finalPrice = _product.Price * (100 - _product.Discount) / 100;

                lblPrice.Font = new Font("Times New Roman", 9, FontStyle.Strikeout);
                lblPrice.ForeColor = Color.Red;
                lblPrice.Text = $"{_product.Price:N0} ₽";

                lblFinalPrice.Visible = true;
                lblFinalPrice.Text = $"{finalPrice:N0} ₽";
                lblFinalPrice.ForeColor = Color.Black;
                lblFinalPrice.Font = new Font("Times New Roman", 9, FontStyle.Bold);
            }
            else
            {
                lblPrice.Font = new Font("Times New Roman", 9, FontStyle.Regular);
                lblPrice.ForeColor = Color.Black;
                lblPrice.Text = $"{_product.Price:N0} ₽";
                lblFinalPrice.Visible = false;
            }
        }

        private void ApplyStyling()
        {
            if (_product == null) return;

            panelMain.BackColor = Color.White;

            if (_product.Discount > 15)
            {
                panelMain.BackColor = ColorTranslator.FromHtml("#2E8B57");
                SetForeColorForPanel(Color.White);
            }
            else if (_product.Quantity == 0)
            {
                panelMain.BackColor = Color.FromArgb(173, 216, 230);
                SetForeColorForPanel(Color.Black);
            }
            else
            {
                SetForeColorForPanel(Color.Black);
            }
        }

        private void SetForeColorForPanel(Color color)
        {
            foreach (Control control in panelMain.Controls)
            {
                if (control is Label label)
                {
                    if (control == label3) continue;

                    if (label.Name.EndsWith("Title"))
                    {
                        label.ForeColor = (panelMain.BackColor == ColorTranslator.FromHtml("#2E8B57")) ?
                            Color.White : Color.Black;
                    }
                    else
                    {
                        label.ForeColor = color;
                    }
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
            CardClick?.Invoke(this, new ProductCardClickEventArgs(_product));
        }

        protected virtual void OnCardDoubleClick()
        {
            CardDoubleClick?.Invoke(this, new ProductCardClickEventArgs(_product));
        }

        public string GetProductInfo()
        {
            if (_product == null) return "";

            decimal finalPrice = _product.Price * (100 - _product.Discount) / 100;

            return $"{_product.Name} | {_product.Price:N0} ₽" +
                   (_product.Discount > 0 ? $" (-{_product.Discount}% = {finalPrice:N0} ₽)" : "") +
                   $" | На складе: {_product.Quantity} шт.";
        }
    }

    public class ProductCardClickEventArgs : EventArgs
    {
        public trydemo.Products Product { get; }

        public ProductCardClickEventArgs(trydemo.Products product)
        {
            Product = product;
        }
    }
}