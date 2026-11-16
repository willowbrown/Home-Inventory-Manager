namespace Home_Inventory_Manager
{
    partial class ListEditorForm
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
            NameList = new ListView();
            colName = new ColumnHeader();
            colCount = new ColumnHeader();
            AddBtn = new Button();
            RenameBtn = new Button();
            DeleteBtn = new Button();
            CloseBtn = new Button();
            SuspendLayout();
            //
            // NameList
            //
            NameList.Columns.AddRange(new ColumnHeader[] { colName, colCount });
            NameList.FullRowSelect = true;
            NameList.HideSelection = false;
            NameList.Location = new Point(12, 12);
            NameList.MultiSelect = false;
            NameList.Name = "NameList";
            NameList.Size = new Size(300, 330);
            NameList.TabIndex = 0;
            NameList.UseCompatibleStateImageBehavior = false;
            NameList.View = View.Details;
            NameList.SelectedIndexChanged += NameList_SelectedIndexChanged;
            NameList.DoubleClick += RenameBtn_Click;
            //
            // colName
            //
            colName.Text = "Name";
            colName.Width = 200;
            //
            // colCount
            //
            colCount.Text = "Items";
            colCount.TextAlign = HorizontalAlignment.Right;
            colCount.Width = 70;
            //
            // AddBtn
            //
            AddBtn.Location = new Point(324, 12);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(100, 28);
            AddBtn.TabIndex = 1;
            AddBtn.Text = "Add...";
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            //
            // RenameBtn
            //
            RenameBtn.Location = new Point(324, 46);
            RenameBtn.Name = "RenameBtn";
            RenameBtn.Size = new Size(100, 28);
            RenameBtn.TabIndex = 2;
            RenameBtn.Text = "Rename...";
            RenameBtn.UseVisualStyleBackColor = true;
            RenameBtn.Click += RenameBtn_Click;
            //
            // DeleteBtn
            //
            DeleteBtn.Location = new Point(324, 80);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(100, 28);
            DeleteBtn.TabIndex = 3;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            //
            // CloseBtn
            //
            CloseBtn.DialogResult = DialogResult.OK;
            CloseBtn.Location = new Point(324, 314);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(100, 28);
            CloseBtn.TabIndex = 4;
            CloseBtn.Text = "Close";
            CloseBtn.UseVisualStyleBackColor = true;
            //
            // ListEditorForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = CloseBtn;
            ClientSize = new Size(436, 354);
            Controls.Add(NameList);
            Controls.Add(AddBtn);
            Controls.Add(RenameBtn);
            Controls.Add(DeleteBtn);
            Controls.Add(CloseBtn);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ListEditorForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit List";
            ResumeLayout(false);
        }

        #endregion

        private ListView NameList;
        private ColumnHeader colName;
        private ColumnHeader colCount;
        private Button AddBtn;
        private Button RenameBtn;
        private Button DeleteBtn;
        private Button CloseBtn;
    }
}
