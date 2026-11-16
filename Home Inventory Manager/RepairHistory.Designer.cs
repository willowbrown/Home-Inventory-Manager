namespace Home_Inventory_Manager
{
    partial class RepairHistory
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
            toolStrip1 = new ToolStrip();
            AddRepairBtn = new ToolStripButton();
            EditRepairBtn = new ToolStripButton();
            DeleteRepairBtn = new ToolStripButton();
            RepairGrid = new DataGridView();
            colProblemDate = new DataGridViewTextBoxColumn();
            colRepairDate = new DataGridViewTextBoxColumn();
            colProblem = new DataGridViewTextBoxColumn();
            colService = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            TotalLabel = new Label();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RepairGrid).BeginInit();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { AddRepairBtn, EditRepairBtn, DeleteRepairBtn });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(776, 25);
            toolStrip1.TabIndex = 0;
            //
            // AddRepairBtn
            //
            AddRepairBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            AddRepairBtn.Name = "AddRepairBtn";
            AddRepairBtn.Text = "Add Repair...";
            AddRepairBtn.Click += AddRepairBtn_Click;
            //
            // EditRepairBtn
            //
            EditRepairBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            EditRepairBtn.Name = "EditRepairBtn";
            EditRepairBtn.Text = "Edit...";
            EditRepairBtn.Click += EditRepairBtn_Click;
            //
            // DeleteRepairBtn
            //
            DeleteRepairBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DeleteRepairBtn.Name = "DeleteRepairBtn";
            DeleteRepairBtn.Text = "Delete";
            DeleteRepairBtn.Click += DeleteRepairBtn_Click;
            //
            // RepairGrid
            //
            RepairGrid.AllowUserToAddRows = false;
            RepairGrid.AllowUserToDeleteRows = false;
            RepairGrid.AllowUserToResizeRows = false;
            RepairGrid.BackgroundColor = Color.White;
            RepairGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            RepairGrid.Columns.AddRange(new DataGridViewColumn[] { colProblemDate, colRepairDate, colProblem, colService, colTotal });
            RepairGrid.Dock = DockStyle.Fill;
            RepairGrid.Location = new Point(0, 25);
            RepairGrid.MultiSelect = false;
            RepairGrid.Name = "RepairGrid";
            RepairGrid.ReadOnly = true;
            RepairGrid.RowHeadersVisible = false;
            RepairGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            RepairGrid.Size = new Size(776, 193);
            RepairGrid.TabIndex = 1;
            RepairGrid.CellDoubleClick += RepairGrid_CellDoubleClick;
            //
            // colProblemDate
            //
            colProblemDate.HeaderText = "Problem";
            colProblemDate.Name = "colProblemDate";
            colProblemDate.ReadOnly = true;
            colProblemDate.Width = 85;
            //
            // colRepairDate
            //
            colRepairDate.HeaderText = "Repaired";
            colRepairDate.Name = "colRepairDate";
            colRepairDate.ReadOnly = true;
            colRepairDate.Width = 85;
            //
            // colProblem
            //
            colProblem.HeaderText = "What was wrong";
            colProblem.Name = "colProblem";
            colProblem.ReadOnly = true;
            colProblem.Width = 200;
            //
            // colService
            //
            colService.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colService.HeaderText = "Work done";
            colService.Name = "colService";
            colService.ReadOnly = true;
            //
            // colTotal
            //
            colTotal.HeaderText = "Cost";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.Width = 90;
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //
            // TotalLabel
            //
            TotalLabel.Dock = DockStyle.Bottom;
            TotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            TotalLabel.Location = new Point(0, 218);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Padding = new Padding(4, 0, 0, 0);
            TotalLabel.Size = new Size(776, 22);
            TotalLabel.TabIndex = 2;
            TotalLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // RepairHistory
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(RepairGrid);
            Controls.Add(TotalLabel);
            Controls.Add(toolStrip1);
            Name = "RepairHistory";
            Size = new Size(776, 240);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RepairGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton AddRepairBtn;
        private ToolStripButton EditRepairBtn;
        private ToolStripButton DeleteRepairBtn;
        private DataGridView RepairGrid;
        private DataGridViewTextBoxColumn colProblemDate;
        private DataGridViewTextBoxColumn colRepairDate;
        private DataGridViewTextBoxColumn colProblem;
        private DataGridViewTextBoxColumn colService;
        private DataGridViewTextBoxColumn colTotal;
        private Label TotalLabel;
    }
}
