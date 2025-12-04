using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace trydemo
{
    public partial class EditProductForm : Form
    {
        private Products _product;
        private RomanovTryDemoEntities _context;
        private bool _isNewProduct = false;
        private string _imagesPath;
        private string _currentImagePath = "";

        public EditProductForm(Products product = null)
        {
            InitializeComponent();
            _imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            _context = new RomanovTryDemoEntities();

            if (product == null)
            {
                // Новый товар
                _product = new Products();
                _isNewProduct = true;
                this.Text = "Добавление нового товара";
                btnDelete.Visible = false;
                LoadCategories();
                LoadManufacturers();
                LoadSuppliers();
            }
            else
            {
                // Редактирование существующего
                _product = product;
                _isNewProduct = false;
                this.Text = "Редактирование товара: " + product.Name;
                LoadProductData();
                btnDelete.Visible = true;
            }

            SetFontToTimesNewRoman(this);
        }

        private void SetFontToTimesNewRoman(Control control)
        {
            control.Font = new Font("Times New Roman", control.Font.Size, control.Font.Style);
            foreach (Control child in control.Controls)
            {
                SetFontToTimesNewRoman(child);
            }
        }


        private void LoadCategories()
        {
            try
            {
                var categories = _context.Products
                    .Select(p => p.Category)
                    .Distinct()
                    .Where(c => !string.IsNullOrEmpty(c))
                    .ToList();

                cmbCategory.Items.Clear();
                cmbCategory.Items.AddRange(categories.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadManufacturers()
        {
            try
            {
                var manufacturers = _context.Products
                    .Select(p => p.Manufacturer)
                    .Distinct()
                    .Where(m => !string.IsNullOrEmpty(m))
                    .ToList();

                cmbManufacturer.Items.Clear();
                cmbManufacturer.Items.AddRange(manufacturers.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                var suppliers = _context.Products
                    .Select(p => p.Supplier)
                    .Distinct()
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToList();

                cmbSupplier.Items.Clear();
                cmbSupplier.Items.AddRange(suppliers.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductData()
        {
            try
            {
                // Основные данные
                txtArticleNumber.Text = _product.ArticleNumber;
                txtName.Text = _product.Name;
                txtDescription.Text = _product.Description;
                txtPrice.Text = _product.Price.ToString("N2");
                txtDiscount.Text = _product.Discount.ToString("N2");
                txtQuantity.Text = _product.Quantity.ToString();
                txtUnit.Text = _product.Unit;

                // Загружаем справочники
                LoadCategories();
                LoadManufacturers();
                LoadSuppliers();

                // Устанавливаем значения из продукта
                if (!string.IsNullOrEmpty(_product.Category))
                    cmbCategory.Text = _product.Category;

                if (!string.IsNullOrEmpty(_product.Manufacturer))
                    cmbManufacturer.Text = _product.Manufacturer;

                if (!string.IsNullOrEmpty(_product.Supplier))
                    cmbSupplier.Text = _product.Supplier;

                // Загружаем изображение
                LoadProductImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductImage()
        {
            try
            {
                // Сначала сбрасываем изображение
                pictureBoxProduct.Image = null;
                _currentImagePath = "";
                lblImageInfo.Text = "Изображение: загрузка...";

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

                // 1. Пробуем загрузить по полному имени из Photo
                if (_product.Photo != null && !string.IsNullOrEmpty(_product.Photo.ToString()))
                {
                    string photoName = _product.Photo.ToString().Trim();

                    // Если это полное имя файла с расширением
                    string imagePath = Path.Combine(_imagesPath, photoName);
                    if (File.Exists(imagePath))
                    {
                        pictureBoxProduct.Image = Image.FromFile(imagePath);
                        _currentImagePath = imagePath;
                        lblImageInfo.Text = $"Изображение: {Path.GetFileName(imagePath)}";
                        return;
                    }

                    // Если это только число
                    var match = System.Text.RegularExpressions.Regex.Match(photoName, @"\d+");
                    if (match.Success)
                    {
                        string number = match.Value;
                        string[] extensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };

                        foreach (string ext in extensions)
                        {
                            imagePath = Path.Combine(_imagesPath, number + ext);
                            if (File.Exists(imagePath))
                            {
                                pictureBoxProduct.Image = Image.FromFile(imagePath);
                                _currentImagePath = imagePath;
                                lblImageInfo.Text = $"Изображение: {Path.GetFileName(imagePath)}";
                                return;
                            }
                        }
                    }
                }

                // 2. Пробуем загрузить по ID товара
                if (_product.Id > 0)
                {
                    string[] extensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };
                    foreach (string ext in extensions)
                    {
                        string imagePath = Path.Combine(_imagesPath, _product.Id.ToString() + ext);
                        if (File.Exists(imagePath))
                        {
                            pictureBoxProduct.Image = Image.FromFile(imagePath);
                            _currentImagePath = imagePath;
                            lblImageInfo.Text = $"Изображение: {Path.GetFileName(imagePath)}";
                            return;
                        }
                    }
                }

                // 3. Пробуем загрузить по артикулу
                if (!string.IsNullOrEmpty(_product.ArticleNumber))
                {
                    string[] extensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };
                    foreach (string ext in extensions)
                    {
                        string imagePath = Path.Combine(_imagesPath, _product.ArticleNumber + ext);
                        if (File.Exists(imagePath))
                        {
                            pictureBoxProduct.Image = Image.FromFile(imagePath);
                            _currentImagePath = imagePath;
                            lblImageInfo.Text = $"Изображение: {Path.GetFileName(imagePath)}";
                            return;
                        }
                    }
                }

                // 4. Если ничего не нашли - используем placeholder
                LoadPlaceholderImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    pictureBoxProduct.Image = Image.FromFile(placeholderPath);
                    _currentImagePath = placeholderPath;
                    lblImageInfo.Text = "Изображение: заглушка";
                }
                else
                {
                    pictureBoxProduct.Image = CreateDefaultPlaceholder();
                    lblImageInfo.Text = "Изображение: не задано";
                }
            }
            catch
            {
                pictureBoxProduct.Image = CreateDefaultPlaceholder();
                lblImageInfo.Text = "Изображение: ошибка загрузки";
            }
        }

        private Image CreateDefaultPlaceholder()
        {
            Bitmap bmp = new Bitmap(300, 200);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (Font font = new Font("Times New Roman", 14))
                using (SolidBrush brush = new SolidBrush(Color.DarkGray))
                {
                    string text = "Изображение\nотсутствует";
                    SizeF textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                        (bmp.Width - textSize.Width) / 2,
                        (bmp.Height - textSize.Height) / 2);
                }
            }
            return bmp;
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                openFileDialog.Title = "Выберите изображение товара";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Проверяем размер изображения
                        using (var img = Image.FromFile(openFileDialog.FileName))
                        {
                            if (img.Width > 300 || img.Height > 200)
                            {
                                MessageBox.Show("Изображение должно быть не более 300x200 пикселей",
                                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        // Загружаем изображение
                        pictureBoxProduct.Image = Image.FromFile(openFileDialog.FileName);
                        _currentImagePath = openFileDialog.FileName;
                        lblImageInfo.Text = $"Изображение: {Path.GetFileName(openFileDialog.FileName)}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                // Сохраняем данные
                _product.ArticleNumber = txtArticleNumber.Text.Trim();
                _product.Name = txtName.Text.Trim();
                _product.Description = txtDescription.Text.Trim();
                _product.Category = cmbCategory.Text.Trim();
                _product.Manufacturer = cmbManufacturer.Text.Trim();
                _product.Supplier = cmbSupplier.Text.Trim();
                _product.Price = decimal.Parse(txtPrice.Text);
                _product.Discount = decimal.Parse(txtDiscount.Text);
                _product.Quantity = int.Parse(txtQuantity.Text);
                _product.Unit = txtUnit.Text.Trim();

                // Сохраняем изображение
                SaveProductImage();

                if (_isNewProduct)
                {
                    // Добавляем новый товар
                    _context.Products.Add(_product);
                }
                else
                {
                    // Обновляем существующий
                    var existingProduct = _context.Products.Find(_product.Id);
                    if (existingProduct != null)
                    {
                        _context.Entry(existingProduct).CurrentValues.SetValues(_product);
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Товар успешно сохранен", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateData()
        {
            // Проверка артикула
            if (string.IsNullOrWhiteSpace(txtArticleNumber.Text))
            {
                MessageBox.Show("Введите артикул товара", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtArticleNumber.Focus();
                return false;
            }

            // Проверка наименования
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Проверка цены
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть положительным числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            // Проверка скидки
            if (!decimal.TryParse(txtDiscount.Text, out decimal discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100%", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscount.Focus();
                return false;
            }

            // Проверка количества
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Количество должно быть неотрицательным числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        private void SaveProductImage()
        {
            try
            {
                if (!string.IsNullOrEmpty(_currentImagePath) && File.Exists(_currentImagePath))
                {
                    // Определяем имя файла для сохранения
                    string extension = Path.GetExtension(_currentImagePath).ToLower();

                    // Сохраняем с именем = ID товара
                    string newImageName = _product.Id.ToString() + extension;
                    string destinationPath = Path.Combine(_imagesPath, newImageName);

                    // Копируем изображение
                    File.Copy(_currentImagePath, destinationPath, true);

                    // Обновляем поле Photo в базе данных (конвертируем string в byte[])
                    _product.Photo = System.Text.Encoding.UTF8.GetBytes(newImageName);

                    lblImageInfo.Text = $"Изображение сохранено: {newImageName}";
                }
                else if (_isNewProduct)
                {
                    // Для нового товара - используем placeholder
                    _product.Photo = System.Text.Encoding.UTF8.GetBytes("picture.png");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения изображения: {ex.Message}", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить товар:\n" +
                $"{_product.Name}\nАртикул: {_product.ArticleNumber}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Проверяем, есть ли товар в заказах
                    var orderDetails = _context.OrderDetails
                        .Where(od => od.ProductId == _product.Id)
                        .ToList();

                    if (orderDetails.Any())
                    {
                        MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Удаляем товар
                    var productToDelete = _context.Products.Find(_product.Id);
                    if (productToDelete != null)
                    {
                        _context.Products.Remove(productToDelete);
                        _context.SaveChanges();

                        MessageBox.Show("Товар успешно удален", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления товара: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}