namespace Home_Inventory_Manager
{
    partial class WarrantyDetails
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
            lblExpires = new Label();
            ExpiresPicker = new DateTimePicker();
            ExpiryStatusLabel = new Label();
            lblWarrantyPhone = new Label();
            WarrantyPhoneBox = new TextBox();
            lblManufacturerPhone = new Label();
            ManufacturerPhoneBox = new TextBox();
            lblWebsite = new Label();
            WebsiteBox = new TextBox();
            OpenWebsiteBtn = new Button();
            lblInfo = new Label();
            InfoBox = new TextBox();
            SuspendLayout();
            //
            // lblExpires
            //
            lblExpires.Location = new Point(10, 13);
            lblExpires.Name = "lblExpires";
            lblExpires.Size = new Size(125, 20);
            lblExpires.Text = "Warranty expires:";
            lblExpires.TextAlign = ContentAlignment.MiddleRight;
            //
            // ExpiresPicker
            //
            ExpiresPicker.Checked = false;
            ExpiresPicker.Format = DateTimePickerFormat.Short;
            ExpiresPicker.Location = new Point(140, 12);
            ExpiresPicker.Name = "ExpiresPicker";
            ExpiresPicker.ShowCheckBox = true;
            ExpiresPicker.Size = new Size(150, 23);
            ExpiresPicker.TabIndex = 0;
            ExpiresPicker.ValueChanged += ExpiresPicker_ValueChanged;
            //
            // ExpiryStatusLabel
            //
            ExpiryStatusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ExpiryStatusLabel.Location = new Point(300, 13);
            ExpiryStatusLabel.Name = "ExpiryStatusLabel";
            ExpiryStatusLabel.Size = new Size(300, 20);
            ExpiryStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblWarrantyPhone
            //
            lblWarrantyPhone.Location = new Point(10, 45);
            lblWarrantyPhone.Name = "lblWarrantyPhone";
            lblWarrantyPhone.Size = new Size(125, 20);
            lblWarrantyPhone.Text = "Warranty phone:";
            lblWarrantyPhone.TextAlign = ContentAlignment.MiddleRight;
            //
            // WarrantyPhoneBox
            //
            WarrantyPhoneBox.Location = new Point(140, 44);
            WarrantyPhoneBox.Name = "WarrantyPhoneBox";
            WarrantyPhoneBox.Size = new Size(150, 23);
            WarrantyPhoneBox.TabIndex = 1;
            //
            // lblManufacturerPhone
            //
            lblManufacturerPhone.Location = new Point(300, 45);
            lblManufacturerPhone.Name = "lblManufacturerPhone";
            lblManufacturerPhone.Size = new Size(135, 20);
            lblManufacturerPhone.Text = "Manufacturer phone:";
            lblManufacturerPhone.TextAlign = ContentAlignment.MiddleRight;
            //
            // ManufacturerPhoneBox
            //
            ManufacturerPhoneBox.Location = new Point(440, 44);
            ManufacturerPhoneBox.Name = "ManufacturerPhoneBox";
            ManufacturerPhoneBox.Size = new Size(150, 23);
            ManufacturerPhoneBox.TabIndex = 2;
            //
            // lblWebsite
            //
            lblWebsite.Location = new Point(10, 77);
            lblWebsite.Name = "lblWebsite";
            lblWebsite.Size = new Size(125, 20);
            lblWebsite.Text = "Warranty website:";
            lblWebsite.TextAlign = ContentAlignment.MiddleRight;
            //
            // WebsiteBox
            //
            WebsiteBox.Location = new Point(140, 76);
            WebsiteBox.Name = "WebsiteBox";
            WebsiteBox.Size = new Size(450, 23);
            WebsiteBox.TabIndex = 3;
            //
            // OpenWebsiteBtn
            //
            OpenWebsiteBtn.Location = new Point(596, 75);
            OpenWebsiteBtn.Name = "OpenWebsiteBtn";
            OpenWebsiteBtn.Size = new Size(60, 25);
            OpenWebsiteBtn.TabIndex = 4;
            OpenWebsiteBtn.Text = "Open";
            OpenWebsiteBtn.UseVisualStyleBackColor = true;
            OpenWebsiteBtn.Click += OpenWebsiteBtn_Click;
            //
            // lblInfo
            //
            lblInfo.Location = new Point(10, 109);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(125, 36);
            lblInfo.Text = "Warranty / insurance details:";
            lblInfo.TextAlign = ContentAlignment.TopRight;
            //
            // InfoBox
            //
            InfoBox.Location = new Point(140, 108);
            InfoBox.Multiline = true;
            InfoBox.Name = "InfoBox";
            InfoBox.ScrollBars = ScrollBars.Vertical;
            InfoBox.Size = new Size(516, 120);
            InfoBox.TabIndex = 5;
            //
            // WarrantyDetails
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(lblExpires);
            Controls.Add(ExpiresPicker);
            Controls.Add(ExpiryStatusLabel);
            Controls.Add(lblWarrantyPhone);
            Controls.Add(WarrantyPhoneBox);
            Controls.Add(lblManufacturerPhone);
            Controls.Add(ManufacturerPhoneBox);
            Controls.Add(lblWebsite);
            Controls.Add(WebsiteBox);
            Controls.Add(OpenWebsiteBtn);
            Controls.Add(lblInfo);
            Controls.Add(InfoBox);
            Name = "WarrantyDetails";
            Size = new Size(776, 240);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblExpires;
        private DateTimePicker ExpiresPicker;
        private Label ExpiryStatusLabel;
        private Label lblWarrantyPhone;
        private TextBox WarrantyPhoneBox;
        private Label lblManufacturerPhone;
        private TextBox ManufacturerPhoneBox;
        private Label lblWebsite;
        private TextBox WebsiteBox;
        private Button OpenWebsiteBtn;
        private Label lblInfo;
        private TextBox InfoBox;
    }
}
