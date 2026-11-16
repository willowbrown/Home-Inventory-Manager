namespace Home_Inventory_Manager
{
    partial class AttachmentsPanel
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
            AddFilesBtn = new ToolStripButton();
            OpenFileBtn = new ToolStripButton();
            SaveCopyBtn = new ToolStripButton();
            DeleteFileBtn = new ToolStripButton();
            FileList = new ListView();
            colName = new ColumnHeader();
            colType = new ColumnHeader();
            colSize = new ColumnHeader();
            colAdded = new ColumnHeader();
            HintLabel = new Label();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { AddFilesBtn, OpenFileBtn, SaveCopyBtn, DeleteFileBtn });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(776, 25);
            toolStrip1.TabIndex = 0;
            //
            // AddFilesBtn
            //
            AddFilesBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            AddFilesBtn.Name = "AddFilesBtn";
            AddFilesBtn.Text = "Attach Files...";
            AddFilesBtn.Click += AddFilesBtn_Click;
            //
            // OpenFileBtn
            //
            OpenFileBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            OpenFileBtn.Name = "OpenFileBtn";
            OpenFileBtn.Text = "Open";
            OpenFileBtn.Click += OpenFileBtn_Click;
            //
            // SaveCopyBtn
            //
            SaveCopyBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            SaveCopyBtn.Name = "SaveCopyBtn";
            SaveCopyBtn.Text = "Save a Copy...";
            SaveCopyBtn.Click += SaveCopyBtn_Click;
            //
            // DeleteFileBtn
            //
            DeleteFileBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            DeleteFileBtn.Name = "DeleteFileBtn";
            DeleteFileBtn.Text = "Delete";
            DeleteFileBtn.Click += DeleteFileBtn_Click;
            //
            // FileList
            //
            FileList.AllowDrop = true;
            FileList.Columns.AddRange(new ColumnHeader[] { colName, colType, colSize, colAdded });
            FileList.Dock = DockStyle.Fill;
            FileList.FullRowSelect = true;
            FileList.Location = new Point(0, 25);
            FileList.MultiSelect = false;
            FileList.Name = "FileList";
            FileList.Size = new Size(776, 193);
            FileList.TabIndex = 1;
            FileList.UseCompatibleStateImageBehavior = false;
            FileList.View = View.Details;
            FileList.SelectedIndexChanged += FileList_SelectedIndexChanged;
            FileList.DragDrop += FileList_DragDrop;
            FileList.DragEnter += FileList_DragEnter;
            FileList.DoubleClick += FileList_DoubleClick;
            //
            // colName
            //
            colName.Text = "File";
            colName.Width = 360;
            //
            // colType
            //
            colType.Text = "Type";
            colType.Width = 70;
            //
            // colSize
            //
            colSize.Text = "Size";
            colSize.TextAlign = HorizontalAlignment.Right;
            colSize.Width = 90;
            //
            // colAdded
            //
            colAdded.Text = "Attached";
            colAdded.Width = 140;
            //
            // HintLabel
            //
            HintLabel.Dock = DockStyle.Bottom;
            HintLabel.ForeColor = SystemColors.GrayText;
            HintLabel.Location = new Point(0, 218);
            HintLabel.Name = "HintLabel";
            HintLabel.Padding = new Padding(4, 0, 0, 0);
            HintLabel.Size = new Size(776, 22);
            HintLabel.TabIndex = 2;
            HintLabel.Text = "Tip: you can drag files from File Explorer onto this list. Double-click a file to open it.";
            HintLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // AttachmentsPanel
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(FileList);
            Controls.Add(HintLabel);
            Controls.Add(toolStrip1);
            Name = "AttachmentsPanel";
            Size = new Size(776, 240);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton AddFilesBtn;
        private ToolStripButton OpenFileBtn;
        private ToolStripButton SaveCopyBtn;
        private ToolStripButton DeleteFileBtn;
        private ListView FileList;
        private ColumnHeader colName;
        private ColumnHeader colType;
        private ColumnHeader colSize;
        private ColumnHeader colAdded;
        private Label HintLabel;
    }
}
