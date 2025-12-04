namespace trydemo
{
    partial class ProductCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.PictureBox pictureBoxPhoto;
        private System.Windows.Forms.Label lblCategoryName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblManufacturer;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblFinalPrice;
        private System.Windows.Forms.Label lblPriceTitle;
        private System.Windows.Forms.Label lblUnitTitle;
        private System.Windows.Forms.Label lblQuantityTitle;
        private System.Windows.Forms.Label lblDiscountTitle;
        private System.Windows.Forms.Label lblDescriptionTitle;
        private System.Windows.Forms.Label lblManufacturerTitle;
        private System.Windows.Forms.Label lblSupplierTitle;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblFinalPrice = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblSupplierTitle = new System.Windows.Forms.Label();
            this.lblManufacturerTitle = new System.Windows.Forms.Label();
            this.lblDescriptionTitle = new System.Windows.Forms.Label();
            this.lblDiscountTitle = new System.Windows.Forms.Label();
            this.lblQuantityTitle = new System.Windows.Forms.Label();
            this.lblUnitTitle = new System.Windows.Forms.Label();
            this.lblPriceTitle = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pictureBoxPhoto = new System.Windows.Forms.PictureBox();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.lblFinalPrice);
            this.panelMain.Controls.Add(this.label3);
            this.panelMain.Controls.Add(this.lblName);
            this.panelMain.Controls.Add(this.lblCategory);
            this.panelMain.Controls.Add(this.lblSupplierTitle);
            this.panelMain.Controls.Add(this.lblManufacturerTitle);
            this.panelMain.Controls.Add(this.lblDescriptionTitle);
            this.panelMain.Controls.Add(this.lblDiscountTitle);
            this.panelMain.Controls.Add(this.lblQuantityTitle);
            this.panelMain.Controls.Add(this.lblUnitTitle);
            this.panelMain.Controls.Add(this.lblPriceTitle);
            this.panelMain.Controls.Add(this.lblDiscount);
            this.panelMain.Controls.Add(this.lblQuantity);
            this.panelMain.Controls.Add(this.lblUnit);
            this.panelMain.Controls.Add(this.lblPrice);
            this.panelMain.Controls.Add(this.lblSupplier);
            this.panelMain.Controls.Add(this.lblManufacturer);
            this.panelMain.Controls.Add(this.lblDescription);
            this.panelMain.Controls.Add(this.pictureBoxPhoto);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(450, 250);
            this.panelMain.TabIndex = 0;
            this.panelMain.Click += new System.EventHandler(this.PanelMain_Click);
            this.panelMain.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblFinalPrice
            // 
            this.lblFinalPrice.AutoSize = true;
            this.lblFinalPrice.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFinalPrice.Location = new System.Drawing.Point(250, 175);
            this.lblFinalPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFinalPrice.Name = "lblFinalPrice";
            this.lblFinalPrice.Size = new System.Drawing.Size(0, 15);
            this.lblFinalPrice.TabIndex = 19;
            this.lblFinalPrice.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblFinalPrice.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(218, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 17);
            this.label3.TabIndex = 22;
            this.label3.Text = "|";
            this.label3.Click += new System.EventHandler(this.PanelMain_Click);
            this.label3.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(250, 20);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(150, 17);
            this.lblName.TabIndex = 21;
            this.lblName.Text = "Наименование товара";
            this.lblName.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblName.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(90, 20);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(122, 17);
            this.lblCategory.TabIndex = 20;
            this.lblCategory.Text = "Категория товара";
            this.lblCategory.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblCategory.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblSupplierTitle
            // 
            this.lblSupplierTitle.AutoSize = true;
            this.lblSupplierTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSupplierTitle.Location = new System.Drawing.Point(90, 121);
            this.lblSupplierTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSupplierTitle.Name = "lblSupplierTitle";
            this.lblSupplierTitle.Size = new System.Drawing.Size(67, 15);
            this.lblSupplierTitle.TabIndex = 18;
            this.lblSupplierTitle.Text = "Поставщик:";
            this.lblSupplierTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblSupplierTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblManufacturerTitle
            // 
            this.lblManufacturerTitle.AutoSize = true;
            this.lblManufacturerTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblManufacturerTitle.Location = new System.Drawing.Point(90, 95);
            this.lblManufacturerTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblManufacturerTitle.Name = "lblManufacturerTitle";
            this.lblManufacturerTitle.Size = new System.Drawing.Size(89, 15);
            this.lblManufacturerTitle.TabIndex = 17;
            this.lblManufacturerTitle.Text = "Производитель:";
            this.lblManufacturerTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblManufacturerTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblDescriptionTitle
            // 
            this.lblDescriptionTitle.AutoSize = true;
            this.lblDescriptionTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDescriptionTitle.Location = new System.Drawing.Point(90, 74);
            this.lblDescriptionTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescriptionTitle.Name = "lblDescriptionTitle";
            this.lblDescriptionTitle.Size = new System.Drawing.Size(58, 15);
            this.lblDescriptionTitle.TabIndex = 16;
            this.lblDescriptionTitle.Text = "Описание:";
            this.lblDescriptionTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblDescriptionTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblDiscountTitle
            // 
            this.lblDiscountTitle.AutoSize = true;
            this.lblDiscountTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDiscountTitle.Location = new System.Drawing.Point(265, 153);
            this.lblDiscountTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountTitle.Name = "lblDiscountTitle";
            this.lblDiscountTitle.Size = new System.Drawing.Size(47, 15);
            this.lblDiscountTitle.TabIndex = 15;
            this.lblDiscountTitle.Text = "Скидка:";
            this.lblDiscountTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblDiscountTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblQuantityTitle
            // 
            this.lblQuantityTitle.AutoSize = true;
            this.lblQuantityTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuantityTitle.Location = new System.Drawing.Point(254, 184);
            this.lblQuantityTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQuantityTitle.Name = "lblQuantityTitle";
            this.lblQuantityTitle.Size = new System.Drawing.Size(60, 15);
            this.lblQuantityTitle.TabIndex = 14;
            this.lblQuantityTitle.Text = "На складе:";
            this.lblQuantityTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblQuantityTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblUnitTitle
            // 
            this.lblUnitTitle.AutoSize = true;
            this.lblUnitTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUnitTitle.Location = new System.Drawing.Point(89, 184);
            this.lblUnitTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUnitTitle.Name = "lblUnitTitle";
            this.lblUnitTitle.Size = new System.Drawing.Size(82, 15);
            this.lblUnitTitle.TabIndex = 13;
            this.lblUnitTitle.Text = "Ед. измерения:";
            this.lblUnitTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblUnitTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblPriceTitle
            // 
            this.lblPriceTitle.AutoSize = true;
            this.lblPriceTitle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPriceTitle.Location = new System.Drawing.Point(90, 153);
            this.lblPriceTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPriceTitle.Name = "lblPriceTitle";
            this.lblPriceTitle.Size = new System.Drawing.Size(35, 15);
            this.lblPriceTitle.TabIndex = 12;
            this.lblPriceTitle.Text = "Цена:";
            this.lblPriceTitle.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblPriceTitle.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDiscount.Location = new System.Drawing.Point(265, 175);
            this.lblDiscount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(0, 15);
            this.lblDiscount.TabIndex = 9;
            this.lblDiscount.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblDiscount.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuantity.Location = new System.Drawing.Point(265, 200);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(0, 15);
            this.lblQuantity.TabIndex = 7;
            this.lblQuantity.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblQuantity.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUnit.Location = new System.Drawing.Point(175, 200);
            this.lblUnit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(0, 15);
            this.lblUnit.TabIndex = 6;
            this.lblUnit.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblUnit.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPrice.Location = new System.Drawing.Point(175, 175);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(0, 15);
            this.lblPrice.TabIndex = 5;
            this.lblPrice.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblPrice.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSupplier.Location = new System.Drawing.Point(175, 130);
            this.lblSupplier.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(0, 15);
            this.lblSupplier.TabIndex = 4;
            this.lblSupplier.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblSupplier.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.AutoSize = true;
            this.lblManufacturer.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblManufacturer.Location = new System.Drawing.Point(175, 110);
            this.lblManufacturer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(0, 15);
            this.lblManufacturer.TabIndex = 3;
            this.lblManufacturer.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblManufacturer.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDescription.Location = new System.Drawing.Point(175, 90);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(0, 15);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Click += new System.EventHandler(this.PanelMain_Click);
            this.lblDescription.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // pictureBoxPhoto
            // 
            this.pictureBoxPhoto.BackColor = System.Drawing.Color.White;
            this.pictureBoxPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPhoto.Location = new System.Drawing.Point(15, 15);
            this.pictureBoxPhoto.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBoxPhoto.Name = "pictureBoxPhoto";
            this.pictureBoxPhoto.Size = new System.Drawing.Size(68, 74);
            this.pictureBoxPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPhoto.TabIndex = 0;
            this.pictureBoxPhoto.TabStop = false;
            this.pictureBoxPhoto.Click += new System.EventHandler(this.PanelMain_Click);
            this.pictureBoxPhoto.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            // 
            // ProductCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelMain);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(450, 250);
            this.Click += new System.EventHandler(this.PanelMain_Click);
            this.DoubleClick += new System.EventHandler(this.PanelMain_DoubleClick);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCategory;
    }
}
