namespace Home_Inventory_Manager
{
    partial class RepairForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblProblemDate = new Label();
            ProblemDatePicker = new DateTimePicker();
            lblRepairDate = new Label();
            RepairDatePicker = new DateTimePicker();
            lblNotRepaired = new Label();
            lblProblem = new Label();
            ProblemBox = new TextBox();
            lblService = new Label();
            ServiceBox = new TextBox();
            lblMaterials = new Label();
            MaterialsBox = new TextBox();
            lblLabor = new Label();
            LaborBox = new TextBox();
            OKBtn = new Button();
            CancelBtn = new Button();
            SuspendLayout();
            //
            // lblProblemDate
            //
            lblProblemDate.Location = new Point(12, 15);
            lblProblemDate.Name = "lblProblemDate";
            lblProblemDate.Size = new Size(130, 20);
            lblProblemDate.Text = "Problem noticed:";
            lblProblemDate.TextAlign = ContentAlignment.MiddleRight;
            //
            // ProblemDatePicker
            //
            ProblemDatePicker.Format = DateTimePickerFormat.Short;
            ProblemDatePicker.Location = new Point(148, 14);
            ProblemDatePicker.Name = "ProblemDatePicker";
            ProblemDatePicker.ShowCheckBox = true;
            ProblemDatePicker.Size = new Size(150, 23);
            ProblemDatePicker.TabIndex = 0;
            //
            // lblRepairDate
            //
            lblRepairDate.Location = new Point(12, 47);
            lblRepairDate.Name = "lblRepairDate";
            lblRepairDate.Size = new Size(130, 20);
            lblRepairDate.Text = "Date repaired:";
            lblRepairDate.TextAlign = ContentAlignment.MiddleRight;
            //
            // RepairDatePicker
            //
            RepairDatePicker.Checked = false;
            RepairDatePicker.Format = DateTimePickerFormat.Short;
            RepairDatePicker.Location = new Point(148, 46);
            RepairDatePicker.Name = "RepairDatePicker";
            RepairDatePicker.ShowCheckBox = true;
            RepairDatePicker.Size = new Size(150, 23);
            RepairDatePicker.TabIndex = 1;
            //
            // lblNotRepaired
            //
            lblNotRepaired.ForeColor = SystemColors.GrayText;
            lblNotRepaired.Location = new Point(304, 47);
            lblNotRepaired.Name = "lblNotRepaired";
            lblNotRepaired.Size = new Size(200, 20);
            lblNotRepaired.Text = "(leave unticked if not fixed yet)";
            lblNotRepaired.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblProblem
            //
            lblProblem.Location = new Point(12, 79);
            lblProblem.Name = "lblProblem";
            lblProblem.Size = new Size(130, 20);
            lblProblem.Text = "What was wrong:";
            lblProblem.TextAlign = ContentAlignment.MiddleRight;
            //
            // ProblemBox
            //
            ProblemBox.Location = new Point(148, 78);
            ProblemBox.Name = "ProblemBox";
            ProblemBox.Size = new Size(356, 23);
            ProblemBox.TabIndex = 2;
            //
            // lblService
            //
            lblService.Location = new Point(12, 111);
            lblService.Name = "lblService";
            lblService.Size = new Size(130, 20);
            lblService.Text = "Work done / by whom:";
            lblService.TextAlign = ContentAlignment.MiddleRight;
            //
            // ServiceBox
            //
            ServiceBox.AcceptsReturn = true;
            ServiceBox.Location = new Point(148, 110);
            ServiceBox.Multiline = true;
            ServiceBox.Name = "ServiceBox";
            ServiceBox.ScrollBars = ScrollBars.Vertical;
            ServiceBox.Size = new Size(356, 90);
            ServiceBox.TabIndex = 3;
            //
            // lblMaterials
            //
            lblMaterials.Location = new Point(12, 211);
            lblMaterials.Name = "lblMaterials";
            lblMaterials.Size = new Size(130, 20);
            lblMaterials.Text = "Parts / materials cost:";
            lblMaterials.TextAlign = ContentAlignment.MiddleRight;
            //
            // MaterialsBox
            //
            MaterialsBox.Location = new Point(148, 210);
            MaterialsBox.Name = "MaterialsBox";
            MaterialsBox.Size = new Size(110, 23);
            MaterialsBox.TabIndex = 4;
            MaterialsBox.TextAlign = HorizontalAlignment.Right;
            //
            // lblLabor
            //
            lblLabor.Location = new Point(12, 243);
            lblLabor.Name = "lblLabor";
            lblLabor.Size = new Size(130, 20);
            lblLabor.Text = "Labor cost:";
            lblLabor.TextAlign = ContentAlignment.MiddleRight;
            //
            // LaborBox
            //
            LaborBox.Location = new Point(148, 242);
            LaborBox.Name = "LaborBox";
            LaborBox.Size = new Size(110, 23);
            LaborBox.TabIndex = 5;
            LaborBox.TextAlign = HorizontalAlignment.Right;
            //
            // OKBtn
            //
            OKBtn.Location = new Point(348, 285);
            OKBtn.Name = "OKBtn";
            OKBtn.Size = new Size(75, 28);
            OKBtn.TabIndex = 6;
            OKBtn.Text = "OK";
            OKBtn.UseVisualStyleBackColor = true;
            OKBtn.Click += OKBtn_Click;
            //
            // CancelBtn
            //
            CancelBtn.DialogResult = DialogResult.Cancel;
            CancelBtn.Location = new Point(429, 285);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(75, 28);
            CancelBtn.TabIndex = 7;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = true;
            //
            // RepairForm
            //
            AcceptButton = OKBtn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = CancelBtn;
            ClientSize = new Size(520, 326);
            Controls.Add(lblProblemDate);
            Controls.Add(ProblemDatePicker);
            Controls.Add(lblRepairDate);
            Controls.Add(RepairDatePicker);
            Controls.Add(lblNotRepaired);
            Controls.Add(lblProblem);
            Controls.Add(ProblemBox);
            Controls.Add(lblService);
            Controls.Add(ServiceBox);
            Controls.Add(lblMaterials);
            Controls.Add(MaterialsBox);
            Controls.Add(lblLabor);
            Controls.Add(LaborBox);
            Controls.Add(OKBtn);
            Controls.Add(CancelBtn);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RepairForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Repair";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProblemDate;
        private DateTimePicker ProblemDatePicker;
        private Label lblRepairDate;
        private DateTimePicker RepairDatePicker;
        private Label lblNotRepaired;
        private Label lblProblem;
        private TextBox ProblemBox;
        private Label lblService;
        private TextBox ServiceBox;
        private Label lblMaterials;
        private TextBox MaterialsBox;
        private Label lblLabor;
        private TextBox LaborBox;
        private Button OKBtn;
        private Button CancelBtn;
    }
}
