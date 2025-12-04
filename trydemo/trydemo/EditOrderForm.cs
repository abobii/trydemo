using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace trydemo
{
    public partial class EditOrderForm : Form
    {
        private Orders _order;
        private RomanovTryDemoEntities _context;
        private bool _isNewOrder = false;

        public EditOrderForm(Orders order = null)
        {
            InitializeComponent();
            _context = new RomanovTryDemoEntities();

            if (order == null)
            {
                // Новый заказ
                _order = new Orders();
                _isNewOrder = true;
                this.Text = "Добавление нового заказа";
                btnDelete.Visible = false;
                LoadPickupPoints();
                SetDefaultDates();
            }
            else
            {
                // Редактирование существующего
                _order = order;
                _isNewOrder = false;
                this.Text = "Редактирование заказа #" + order.OrderNumber;
                LoadOrderData();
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

        private void LoadPickupPoints()
        {
            try
            {
                var pickupPoints = _context.PickupPoints.ToList();
                cmbPickupPoint.DataSource = pickupPoints;
                cmbPickupPoint.DisplayMember = "Address";
                cmbPickupPoint.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пунктов выдачи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultDates()
        {
            dtpOrderDate.Value = DateTime.Now;
            dtpDeliveryDate.Value = DateTime.Now.AddDays(3);
        }

        private void LoadOrderData()
        {
            try
            {
                // OrderNumber - это int, преобразуем в string
                txtOrderNumber.Text = _order.OrderNumber.ToString();

                // Устанавливаем статус
                string statusText = GetStatusText(_order.Status);
                for (int i = 0; i < cmbStatus.Items.Count; i++)
                {
                    if (cmbStatus.Items[i].ToString() == statusText)
                    {
                        cmbStatus.SelectedIndex = i;
                        break;
                    }
                }

                // OrderDate - НЕ nullable, просто присваиваем
                dtpOrderDate.Value = _order.OrderDate;

                // DeliveryDate - nullable, проверяем
                if (_order.DeliveryDate.HasValue)
                    dtpDeliveryDate.Value = _order.DeliveryDate.Value;

                // Пункт выдачи
                LoadPickupPoints();
                // PickupPointId - НЕ nullable
                cmbPickupPoint.SelectedValue = _order.PickupPointId;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private string GetStatusValue(string text)
        {
            if (text == "Новый") return "new";
            else if (text == "В обработке") return "processing";
            else if (text == "Готов к выдаче") return "ready";
            else if (text == "Завершен") return "delivered";
            else if (text == "Отменен") return "cancelled";
            else return text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                // Сохраняем данные
                // OrderNumber - это int, парсим из текста
                if (!int.TryParse(txtOrderNumber.Text.Trim(), out int orderNumber))
                {
                    MessageBox.Show("Номер заказа должен быть числом", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOrderNumber.Focus();
                    return;
                }
                _order.OrderNumber = orderNumber;

                string selectedStatus = cmbStatus.SelectedItem != null ? cmbStatus.SelectedItem.ToString() : "new";
                _order.Status = GetStatusValue(selectedStatus);

                // OrderDate - НЕ nullable
                _order.OrderDate = dtpOrderDate.Value;

                // DeliveryDate - nullable
                _order.DeliveryDate = dtpDeliveryDate.Value;

                if (cmbPickupPoint.SelectedValue != null)
                {
                    object selectedValue = cmbPickupPoint.SelectedValue;
                    if (selectedValue is int)
                    {
                        _order.PickupPointId = (int)selectedValue;
                    }
                    else if (int.TryParse(selectedValue.ToString(), out int pickupId))
                    {
                        _order.PickupPointId = pickupId;
                    }
                }

                if (_isNewOrder)
                {
                    // Добавляем новый заказ
                    _context.Orders.Add(_order);
                }
                else
                {
                    // Обновляем существующий
                    var existingOrder = _context.Orders.Find(_order.Id);
                    if (existingOrder != null)
                    {
                        existingOrder.OrderNumber = _order.OrderNumber;
                        existingOrder.Status = _order.Status;
                        existingOrder.OrderDate = _order.OrderDate;
                        existingOrder.DeliveryDate = _order.DeliveryDate;
                        existingOrder.PickupPointId = _order.PickupPointId;
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Заказ успешно сохранен", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateData()
        {
            // Проверка номера заказа
            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Введите номер заказа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrderNumber.Focus();
                return false;
            }

            // Проверка что номер заказа - число
            if (!int.TryParse(txtOrderNumber.Text.Trim(), out _))
            {
                MessageBox.Show("Номер заказа должен быть числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrderNumber.Focus();
                return false;
            }

            // Проверка даты выдачи
            if (dtpDeliveryDate.Value < dtpOrderDate.Value)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDeliveryDate.Focus();
                return false;
            }

            return true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить заказ:\n" +
                $"Номер: {_order.OrderNumber}\nСтатус: {GetStatusText(_order.Status)}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Проверяем, есть ли детали заказа
                    var orderDetails = _context.OrderDetails
                        .Where(od => od.OrderId == _order.Id)
                        .ToList();

                    // Удаляем детали заказа
                    foreach (var detail in orderDetails)
                    {
                        _context.OrderDetails.Remove(detail);
                    }

                    // Удаляем заказ
                    var orderToDelete = _context.Orders.Find(_order.Id);
                    if (orderToDelete != null)
                    {
                        _context.Orders.Remove(orderToDelete);
                        _context.SaveChanges();

                        MessageBox.Show("Заказ успешно удален", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка",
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