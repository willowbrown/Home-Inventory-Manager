namespace Home_Inventory_Manager
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            AppAmountBox = new TextBox();
            label3 = new Label();
            DatePicker = new DateTimePicker();
            label2 = new Label();
            AppCancelBtn = new Button();
            AppOKBtn = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(469, 72);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(315, 25);
            label1.TabIndex = 0;
            label1.Text = "Enter your Home Appraisal...";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.AliceBlue;
            groupBox1.Controls.Add(AppAmountBox);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(DatePicker);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(14, 90);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(392, 159);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // AppAmountBox
            // 
            AppAmountBox.Location = new Point(217, 92);
            AppAmountBox.Margin = new Padding(4, 3, 4, 3);
            AppAmountBox.Name = "AppAmountBox";
            AppAmountBox.Size = new Size(116, 23);
            AppAmountBox.TabIndex = 3;
            AppAmountBox.TextChanged += AppAmountBox_TextChanged;
            AppAmountBox.MouseEnter += AppAmountBox_MouseEnter;
            AppAmountBox.MouseLeave += AppAmountBox_MouseLeave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(7, 97);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(133, 16);
            label3.TabIndex = 2;
            label3.Text = "Appraisal Amount:";
            // 
            // DatePicker
            // 
            DatePicker.CustomFormat = "MM/dd/yyyy";
            DatePicker.Format = DateTimePickerFormat.Custom;
            DatePicker.Location = new Point(217, 43);
            DatePicker.Margin = new Padding(4, 3, 4, 3);
            DatePicker.Name = "DatePicker";
            DatePicker.Size = new Size(116, 23);
            DatePicker.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(7, 43);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(115, 16);
            label2.TabIndex = 0;
            label2.Text = "Appraisal Date:";
            // 
            // AppCancelBtn
            // 
            AppCancelBtn.Location = new Point(308, 263);
            AppCancelBtn.Margin = new Padding(4, 3, 4, 3);
            AppCancelBtn.Name = "AppCancelBtn";
            AppCancelBtn.Size = new Size(88, 27);
            AppCancelBtn.TabIndex = 2;
            AppCancelBtn.Text = "Cancel";
            AppCancelBtn.UseVisualStyleBackColor = true;
            AppCancelBtn.Click += AppCancelBtn_Click;
            // 
            // AppOKBtn
            // 
            AppOKBtn.Enabled = false;
            AppOKBtn.Location = new Point(214, 263);
            AppOKBtn.Margin = new Padding(4, 3, 4, 3);
            AppOKBtn.Name = "AppOKBtn";
            AppOKBtn.Size = new Size(88, 27);
            AppOKBtn.TabIndex = 3;
            AppOKBtn.Text = "OK";
            AppOKBtn.UseVisualStyleBackColor = true;
            AppOKBtn.Click += AppOKBtn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(469, 350);
            ControlBox = false;
            Controls.Add(AppOKBtn);
            Controls.Add(AppCancelBtn);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "______________________________________________________________________";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker DatePicker;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox AppAmountBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button AppCancelBtn;
        private System.Windows.Forms.Button AppOKBtn;
    }
}