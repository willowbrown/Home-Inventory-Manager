namespace Home_Inventory_Manager
{
    partial class ItemDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null!;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblDescription = new Label();
            DescriptionBox = new TextBox();
            lblCategory = new Label();
            CategoryCombo = new ComboBox();
            lblLocation = new Label();
            LocationCombo = new ComboBox();
            lblBrand = new Label();
            BrandBox = new TextBox();
            lblModel = new Label();
            ModelBox = new TextBox();
            lblSerial = new Label();
            SerialBox = new TextBox();
            lblCondition = new Label();
            ConditionCombo = new ComboBox();
            lblStatus = new Label();
            StatusCombo = new ComboBox();
            lblPurchasedAt = new Label();
            PurchasedAtBox = new TextBox();
            lblPurchaseDate = new Label();
            PurchaseDatePicker = new DateTimePicker();
            lblPrice = new Label();
            PriceBox = new TextBox();
            lblCurrentValue = new Label();
            CurrentValueBox = new TextBox();
            lblReplacement = new Label();
            ReplacementBox = new TextBox();
            SuspendLayout();
            //
            // lblDescription
            //
            lblDescription.Location = new Point(10, 13);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(95, 20);
            lblDescription.Text = "Description:";
            lblDescription.TextAlign = ContentAlignment.MiddleRight;
            //
            // DescriptionBox
            //
            DescriptionBox.Location = new Point(110, 12);
            DescriptionBox.Name = "DescriptionBox";
            DescriptionBox.Size = new Size(250, 23);
            DescriptionBox.TabIndex = 0;
            //
            // lblCategory
            //
            lblCategory.Location = new Point(10, 45);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(95, 20);
            lblCategory.Text = "Category:";
            lblCategory.TextAlign = ContentAlignment.MiddleRight;
            //
            // CategoryCombo
            //
            CategoryCombo.Location = new Point(110, 44);
            CategoryCombo.Name = "CategoryCombo";
            CategoryCombo.Size = new Size(250, 23);
            CategoryCombo.TabIndex = 1;
            //
            // lblLocation
            //
            lblLocation.Location = new Point(10, 77);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(95, 20);
            lblLocation.Text = "Location:";
            lblLocation.TextAlign = ContentAlignment.MiddleRight;
            //
            // LocationCombo
            //
            LocationCombo.Location = new Point(110, 76);
            LocationCombo.Name = "LocationCombo";
            LocationCombo.Size = new Size(250, 23);
            LocationCombo.TabIndex = 2;
            //
            // lblBrand
            //
            lblBrand.Location = new Point(10, 109);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(95, 20);
            lblBrand.Text = "Brand:";
            lblBrand.TextAlign = ContentAlignment.MiddleRight;
            //
            // BrandBox
            //
            BrandBox.Location = new Point(110, 108);
            BrandBox.Name = "BrandBox";
            BrandBox.Size = new Size(250, 23);
            BrandBox.TabIndex = 3;
            //
            // lblModel
            //
            lblModel.Location = new Point(10, 141);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(95, 20);
            lblModel.Text = "Model:";
            lblModel.TextAlign = ContentAlignment.MiddleRight;
            //
            // ModelBox
            //
            ModelBox.Location = new Point(110, 140);
            ModelBox.Name = "ModelBox";
            ModelBox.Size = new Size(250, 23);
            ModelBox.TabIndex = 4;
            //
            // lblSerial
            //
            lblSerial.Location = new Point(10, 173);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(95, 20);
            lblSerial.Text = "Serial No.:";
            lblSerial.TextAlign = ContentAlignment.MiddleRight;
            //
            // SerialBox
            //
            SerialBox.Location = new Point(110, 172);
            SerialBox.Name = "SerialBox";
            SerialBox.Size = new Size(250, 23);
            SerialBox.TabIndex = 5;
            //
            // lblCondition
            //
            lblCondition.Location = new Point(10, 205);
            lblCondition.Name = "lblCondition";
            lblCondition.Size = new Size(95, 20);
            lblCondition.Text = "Condition:";
            lblCondition.TextAlign = ContentAlignment.MiddleRight;
            //
            // ConditionCombo
            //
            ConditionCombo.Items.AddRange(new object[] { "New", "Excellent", "Good", "Fair", "Poor", "Broken" });
            ConditionCombo.Location = new Point(110, 204);
            ConditionCombo.Name = "ConditionCombo";
            ConditionCombo.Size = new Size(250, 23);
            ConditionCombo.TabIndex = 6;
            //
            // lblStatus
            //
            lblStatus.Location = new Point(390, 13);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(110, 20);
            lblStatus.Text = "Status:";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            //
            // StatusCombo
            //
            StatusCombo.Items.AddRange(new object[] { "In use", "In storage", "Loaned out", "Sold", "Donated", "Lost/Stolen", "Thrown away" });
            StatusCombo.Location = new Point(505, 12);
            StatusCombo.Name = "StatusCombo";
            StatusCombo.Size = new Size(200, 23);
            StatusCombo.TabIndex = 7;
            //
            // lblPurchasedAt
            //
            lblPurchasedAt.Location = new Point(390, 45);
            lblPurchasedAt.Name = "lblPurchasedAt";
            lblPurchasedAt.Size = new Size(110, 20);
            lblPurchasedAt.Text = "Purchased at:";
            lblPurchasedAt.TextAlign = ContentAlignment.MiddleRight;
            //
            // PurchasedAtBox
            //
            PurchasedAtBox.Location = new Point(505, 44);
            PurchasedAtBox.Name = "PurchasedAtBox";
            PurchasedAtBox.Size = new Size(200, 23);
            PurchasedAtBox.TabIndex = 8;
            //
            // lblPurchaseDate
            //
            lblPurchaseDate.Location = new Point(390, 77);
            lblPurchaseDate.Name = "lblPurchaseDate";
            lblPurchaseDate.Size = new Size(110, 20);
            lblPurchaseDate.Text = "Purchase date:";
            lblPurchaseDate.TextAlign = ContentAlignment.MiddleRight;
            //
            // PurchaseDatePicker
            //
            PurchaseDatePicker.Checked = false;
            PurchaseDatePicker.Format = DateTimePickerFormat.Short;
            PurchaseDatePicker.Location = new Point(505, 76);
            PurchaseDatePicker.Name = "PurchaseDatePicker";
            PurchaseDatePicker.ShowCheckBox = true;
            PurchaseDatePicker.Size = new Size(200, 23);
            PurchaseDatePicker.TabIndex = 9;
            //
            // lblPrice
            //
            lblPrice.Location = new Point(390, 109);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(110, 20);
            lblPrice.Text = "Purchase price:";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            //
            // PriceBox
            //
            PriceBox.Location = new Point(505, 108);
            PriceBox.Name = "PriceBox";
            PriceBox.Size = new Size(120, 23);
            PriceBox.TabIndex = 10;
            PriceBox.TextAlign = HorizontalAlignment.Right;
            //
            // lblCurrentValue
            //
            lblCurrentValue.Location = new Point(390, 141);
            lblCurrentValue.Name = "lblCurrentValue";
            lblCurrentValue.Size = new Size(110, 20);
            lblCurrentValue.Text = "Current value:";
            lblCurrentValue.TextAlign = ContentAlignment.MiddleRight;
            //
            // CurrentValueBox
            //
            CurrentValueBox.Location = new Point(505, 140);
            CurrentValueBox.Name = "CurrentValueBox";
            CurrentValueBox.Size = new Size(120, 23);
            CurrentValueBox.TabIndex = 11;
            CurrentValueBox.TextAlign = HorizontalAlignment.Right;
            //
            // lblReplacement
            //
            lblReplacement.Location = new Point(390, 173);
            lblReplacement.Name = "lblReplacement";
            lblReplacement.Size = new Size(110, 20);
            lblReplacement.Text = "Replacement value:";
            lblReplacement.TextAlign = ContentAlignment.MiddleRight;
            //
            // ReplacementBox
            //
            ReplacementBox.Location = new Point(505, 172);
            ReplacementBox.Name = "ReplacementBox";
            ReplacementBox.Size = new Size(120, 23);
            ReplacementBox.TabIndex = 12;
            ReplacementBox.TextAlign = HorizontalAlignment.Right;
            //
            // ItemDetails
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(lblDescription);
            Controls.Add(DescriptionBox);
            Controls.Add(lblCategory);
            Controls.Add(CategoryCombo);
            Controls.Add(lblLocation);
            Controls.Add(LocationCombo);
            Controls.Add(lblBrand);
            Controls.Add(BrandBox);
            Controls.Add(lblModel);
            Controls.Add(ModelBox);
            Controls.Add(lblSerial);
            Controls.Add(SerialBox);
            Controls.Add(lblCondition);
            Controls.Add(ConditionCombo);
            Controls.Add(lblStatus);
            Controls.Add(StatusCombo);
            Controls.Add(lblPurchasedAt);
            Controls.Add(PurchasedAtBox);
            Controls.Add(lblPurchaseDate);
            Controls.Add(PurchaseDatePicker);
            Controls.Add(lblPrice);
            Controls.Add(PriceBox);
            Controls.Add(lblCurrentValue);
            Controls.Add(CurrentValueBox);
            Controls.Add(lblReplacement);
            Controls.Add(ReplacementBox);
            Name = "ItemDetails";
            Size = new Size(776, 240);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDescription;
        private TextBox DescriptionBox;
        private Label lblCategory;
        private ComboBox CategoryCombo;
        private Label lblLocation;
        private ComboBox LocationCombo;
        private Label lblBrand;
        private TextBox BrandBox;
        private Label lblModel;
        private TextBox ModelBox;
        private Label lblSerial;
        private TextBox SerialBox;
        private Label lblCondition;
        private ComboBox ConditionCombo;
        private Label lblStatus;
        private ComboBox StatusCombo;
        private Label lblPurchasedAt;
        private TextBox PurchasedAtBox;
        private Label lblPurchaseDate;
        private DateTimePicker PurchaseDatePicker;
        private Label lblPrice;
        private TextBox PriceBox;
        private Label lblCurrentValue;
        private TextBox CurrentValueBox;
        private Label lblReplacement;
        private TextBox ReplacementBox;
    }
}
