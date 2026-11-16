using System.Windows.Forms;

namespace Home_Inventory_Manager
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            statusStrip1 = new StatusStrip();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabControl2 = new TabControl();
            tabPage3 = new TabPage();
            NotesBox = new TextBox();
            GarageBox = new TextBox();
            BathRmBox = new TextBox();
            BedRmBox = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            tabPage4 = new TabPage();
            MortgageBox = new TextBox();
            label13 = new Label();
            tabPage5 = new TabPage();
            InsuranceBox = new TextBox();
            label14 = new Label();
            tabPage6 = new TabPage();
            label17 = new Label();
            label16 = new Label();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridView1 = new DataGridView();
            DelAppBtn = new Button();
            NewAppBtn = new Button();
            tabPage7 = new TabPage();
            WarrantyBox = new TextBox();
            label15 = new Label();
            groupBox2 = new GroupBox();
            label20 = new Label();
            label19 = new Label();
            LotAreaBox = new TextBox();
            IntAreaBox = new TextBox();
            yrbltBox = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            groupBox1 = new GroupBox();
            PhoneNumBox = new MaskedTextBox();
            label18 = new Label();
            ZipBox = new TextBox();
            StateBox = new TextBox();
            CityBox = new TextBox();
            AptNoBox = new TextBox();
            label5 = new Label();
            StrtAddrBox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            NewFileBtn = new ToolStripMenuItem();
            SaveBtn = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            menuStrip2 = new MenuStrip();
            AddBtn = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            toolStripTextBox1 = new ToolStripTextBox();
            dataGridView2 = new DataGridView();
            tabControl3 = new TabControl();
            tabPage8 = new TabPage();
            menuStrip3 = new MenuStrip();
            newInvItmBtn = new ToolStripMenuItem();
            SaveInvBtn = new ToolStripMenuItem();
            delBtn = new ToolStripMenuItem();
            tabPage9 = new TabPage();
            tabPage10 = new TabPage();
            tabPage11 = new TabPage();
            FAttBox = new ListBox();
            tabPage12 = new TabPage();
            imageList2 = new ImageList(components);
            listBox1 = new ListBox();
            label21 = new Label();
            EditBtn = new Button();
            comboBox1 = new ComboBox();
            imageList1 = new ImageList(components);
            OFD = new OpenFileDialog();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabControl2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage7.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            tabPage2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            tabControl3.SuspendLayout();
            tabPage8.SuspendLayout();
            menuStrip3.SuspendLayout();
            tabPage11.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 885);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(1154, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // tabControl1
            // 
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.ImageList = imageList1;
            tabControl1.ImeMode = ImeMode.NoControl;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1154, 885);
            tabControl1.TabIndex = 5;
            tabControl1.TabStop = false;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.ActiveCaption;
            tabPage1.Controls.Add(tabControl2);
            tabPage1.Controls.Add(groupBox2);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(menuStrip1);
            tabPage1.ImageIndex = 0;
            tabPage1.Location = new Point(4, 27);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.Size = new Size(1146, 854);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Residence";
            // 
            // tabControl2
            // 
            tabControl2.Appearance = TabAppearance.FlatButtons;
            tabControl2.Controls.Add(tabPage3);
            tabControl2.Controls.Add(tabPage4);
            tabControl2.Controls.Add(tabPage5);
            tabControl2.Controls.Add(tabPage6);
            tabControl2.Controls.Add(tabPage7);
            tabControl2.Location = new Point(14, 198);
            tabControl2.Margin = new Padding(4, 3, 4, 3);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(1003, 497);
            tabControl2.TabIndex = 5;
            tabControl2.SelectedIndexChanged += tabControl2_SelectedIndexChanged;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = SystemColors.ActiveCaption;
            tabPage3.Controls.Add(NotesBox);
            tabPage3.Controls.Add(GarageBox);
            tabPage3.Controls.Add(BathRmBox);
            tabPage3.Controls.Add(BedRmBox);
            tabPage3.Controls.Add(label12);
            tabPage3.Controls.Add(label11);
            tabPage3.Controls.Add(label10);
            tabPage3.Controls.Add(label9);
            tabPage3.Location = new Point(4, 27);
            tabPage3.Margin = new Padding(4, 3, 4, 3);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(4, 3, 4, 3);
            tabPage3.Size = new Size(995, 466);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "Features";
            // 
            // NotesBox
            // 
            NotesBox.Location = new Point(136, 120);
            NotesBox.Margin = new Padding(4, 3, 4, 3);
            NotesBox.Multiline = true;
            NotesBox.Name = "NotesBox";
            NotesBox.ScrollBars = ScrollBars.Vertical;
            NotesBox.Size = new Size(818, 328);
            NotesBox.TabIndex = 3;
            NotesBox.MouseEnter += NotesBox_MouseEnter;
            NotesBox.MouseLeave += NotesBox_MouseLeave;
            // 
            // GarageBox
            // 
            GarageBox.Location = new Point(136, 88);
            GarageBox.Margin = new Padding(4, 3, 4, 3);
            GarageBox.Name = "GarageBox";
            GarageBox.Size = new Size(116, 23);
            GarageBox.TabIndex = 2;
            GarageBox.MouseEnter += GarageBox_MouseEnter;
            GarageBox.MouseLeave += GarageBox_MouseLeave;
            // 
            // BathRmBox
            // 
            BathRmBox.Location = new Point(136, 54);
            BathRmBox.Margin = new Padding(4, 3, 4, 3);
            BathRmBox.Name = "BathRmBox";
            BathRmBox.Size = new Size(116, 23);
            BathRmBox.TabIndex = 1;
            BathRmBox.MouseEnter += BathRmBox_MouseEnter;
            BathRmBox.MouseLeave += BathRmBox_MouseLeave;
            // 
            // BedRmBox
            // 
            BedRmBox.Location = new Point(136, 18);
            BedRmBox.Margin = new Padding(4, 3, 4, 3);
            BedRmBox.Name = "BedRmBox";
            BedRmBox.Size = new Size(116, 23);
            BedRmBox.TabIndex = 0;
            BedRmBox.MouseEnter += BedRmBox_MouseEnter;
            BedRmBox.MouseLeave += BedRmBox_MouseLeave;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(19, 122);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(48, 16);
            label12.TabIndex = 3;
            label12.Text = "Notes";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(19, 88);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(63, 16);
            label11.TabIndex = 2;
            label11.Text = "Garage:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(19, 54);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(85, 16);
            label10.TabIndex = 1;
            label10.Text = "Bathrooms:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(19, 18);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(82, 16);
            label9.TabIndex = 0;
            label9.Text = "Bedrooms:";
            // 
            // tabPage4
            // 
            tabPage4.BackColor = SystemColors.ActiveCaption;
            tabPage4.Controls.Add(MortgageBox);
            tabPage4.Controls.Add(label13);
            tabPage4.Location = new Point(4, 27);
            tabPage4.Margin = new Padding(4, 3, 4, 3);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(4, 3, 4, 3);
            tabPage4.Size = new Size(995, 466);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "Mortgage";
            // 
            // MortgageBox
            // 
            MortgageBox.Location = new Point(128, 15);
            MortgageBox.Margin = new Padding(4, 3, 4, 3);
            MortgageBox.Multiline = true;
            MortgageBox.Name = "MortgageBox";
            MortgageBox.Size = new Size(846, 441);
            MortgageBox.TabIndex = 1;
            MortgageBox.MouseEnter += MortgageBox_MouseEnter;
            MortgageBox.MouseLeave += MortgageBox_MouseLeave;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(19, 22);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(72, 15);
            label13.TabIndex = 0;
            label13.Text = "Mortgage:";
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage5
            // 
            tabPage5.BackColor = SystemColors.ActiveCaption;
            tabPage5.Controls.Add(InsuranceBox);
            tabPage5.Controls.Add(label14);
            tabPage5.Location = new Point(4, 27);
            tabPage5.Margin = new Padding(4, 3, 4, 3);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(4, 3, 4, 3);
            tabPage5.Size = new Size(995, 466);
            tabPage5.TabIndex = 2;
            tabPage5.Text = "Insurance";
            // 
            // InsuranceBox
            // 
            InsuranceBox.Location = new Point(128, 15);
            InsuranceBox.Margin = new Padding(4, 3, 4, 3);
            InsuranceBox.Multiline = true;
            InsuranceBox.Name = "InsuranceBox";
            InsuranceBox.Size = new Size(839, 441);
            InsuranceBox.TabIndex = 3;
            InsuranceBox.MouseEnter += InsuranceBox_MouseEnter;
            InsuranceBox.MouseLeave += InsuranceBox_MouseLeave;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(19, 22);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(78, 16);
            label14.TabIndex = 2;
            label14.Text = "Insurance:";
            // 
            // tabPage6
            // 
            tabPage6.BackColor = SystemColors.ActiveCaption;
            tabPage6.Controls.Add(label17);
            tabPage6.Controls.Add(label16);
            tabPage6.Controls.Add(chart1);
            tabPage6.Controls.Add(dataGridView1);
            tabPage6.Controls.Add(DelAppBtn);
            tabPage6.Controls.Add(NewAppBtn);
            tabPage6.Location = new Point(4, 27);
            tabPage6.Margin = new Padding(4, 3, 4, 3);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(4, 3, 4, 3);
            tabPage6.Size = new Size(995, 466);
            tabPage6.TabIndex = 3;
            tabPage6.Text = "Appraisals";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(128, 51);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(58, 16);
            label17.TabIndex = 5;
            label17.Text = "Amount";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(44, 51);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(40, 16);
            label16.TabIndex = 4;
            label16.Text = "Date";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(255, 51);
            chart1.Margin = new Padding(4, 3, 4, 3);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(720, 410);
            chart1.TabIndex = 3;
            chart1.Text = "Appairsal Chart";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.Location = new Point(18, 73);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView1.RowTemplate.ReadOnly = true;
            dataGridView1.RowTemplate.Resizable = DataGridViewTriState.False;
            dataGridView1.ScrollBars = ScrollBars.Vertical;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ShowCellErrors = false;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.ShowRowErrors = false;
            dataGridView1.Size = new Size(231, 388);
            dataGridView1.TabIndex = 2;
            // 
            // DelAppBtn
            // 
            DelAppBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DelAppBtn.Location = new Point(108, 7);
            DelAppBtn.Margin = new Padding(4, 3, 4, 3);
            DelAppBtn.Name = "DelAppBtn";
            DelAppBtn.Size = new Size(88, 27);
            DelAppBtn.TabIndex = 1;
            DelAppBtn.Text = "Delete";
            DelAppBtn.UseVisualStyleBackColor = true;
            DelAppBtn.Click += DelAppBtn_Click;
            // 
            // NewAppBtn
            // 
            NewAppBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NewAppBtn.Location = new Point(18, 7);
            NewAppBtn.Margin = new Padding(4, 3, 4, 3);
            NewAppBtn.Name = "NewAppBtn";
            NewAppBtn.Size = new Size(88, 27);
            NewAppBtn.TabIndex = 0;
            NewAppBtn.Text = "New";
            NewAppBtn.UseVisualStyleBackColor = true;
            NewAppBtn.Click += NewAppBtn_Click;
            // 
            // tabPage7
            // 
            tabPage7.BackColor = SystemColors.ActiveCaption;
            tabPage7.Controls.Add(WarrantyBox);
            tabPage7.Controls.Add(label15);
            tabPage7.Location = new Point(4, 27);
            tabPage7.Margin = new Padding(4, 3, 4, 3);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(4, 3, 4, 3);
            tabPage7.Size = new Size(995, 466);
            tabPage7.TabIndex = 4;
            tabPage7.Text = "Home Warranty";
            // 
            // WarrantyBox
            // 
            WarrantyBox.Location = new Point(128, 15);
            WarrantyBox.Margin = new Padding(4, 3, 4, 3);
            WarrantyBox.Multiline = true;
            WarrantyBox.Name = "WarrantyBox";
            WarrantyBox.Size = new Size(843, 441);
            WarrantyBox.TabIndex = 5;
            WarrantyBox.MouseEnter += WarrantyBox_MouseEnter;
            WarrantyBox.MouseLeave += WarrantyBox_MouseLeave;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(19, 22);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(73, 16);
            label15.TabIndex = 4;
            label15.Text = "Warranty:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label20);
            groupBox2.Controls.Add(label19);
            groupBox2.Controls.Add(LotAreaBox);
            groupBox2.Controls.Add(IntAreaBox);
            groupBox2.Controls.Add(yrbltBox);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Location = new Point(646, 39);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(362, 150);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Specifications";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(264, 97);
            label20.Margin = new Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new Size(19, 15);
            label20.TabIndex = 16;
            label20.Text = "ft²";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(264, 68);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(19, 15);
            label19.TabIndex = 15;
            label19.Text = "ft²";
            // 
            // LotAreaBox
            // 
            LotAreaBox.Location = new Point(170, 93);
            LotAreaBox.Margin = new Padding(4, 3, 4, 3);
            LotAreaBox.Name = "LotAreaBox";
            LotAreaBox.RightToLeft = RightToLeft.Yes;
            LotAreaBox.Size = new Size(90, 23);
            LotAreaBox.TabIndex = 8;
            LotAreaBox.MouseEnter += LotAreaBox_MouseEnter;
            LotAreaBox.MouseLeave += LotAreaBox_MouseLeave;
            // 
            // IntAreaBox
            // 
            IntAreaBox.Location = new Point(170, 63);
            IntAreaBox.Margin = new Padding(4, 3, 4, 3);
            IntAreaBox.Name = "IntAreaBox";
            IntAreaBox.RightToLeft = RightToLeft.Yes;
            IntAreaBox.Size = new Size(90, 23);
            IntAreaBox.TabIndex = 7;
            IntAreaBox.MouseEnter += IntAreaBox_MouseEnter;
            IntAreaBox.MouseLeave += IntAreaBox_MouseLeave;
            // 
            // yrbltBox
            // 
            yrbltBox.Location = new Point(170, 33);
            yrbltBox.Margin = new Padding(4, 3, 4, 3);
            yrbltBox.Name = "yrbltBox";
            yrbltBox.RightToLeft = RightToLeft.Yes;
            yrbltBox.Size = new Size(90, 23);
            yrbltBox.TabIndex = 6;
            yrbltBox.MouseEnter += yrbltBox_MouseEnter;
            yrbltBox.MouseLeave += yrbltBox_MouseLeave;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(30, 93);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(69, 16);
            label6.TabIndex = 11;
            label6.Text = "Lot Area:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(30, 63);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(96, 16);
            label7.TabIndex = 10;
            label7.Text = "Interior Area:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(30, 33);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(78, 16);
            label8.TabIndex = 9;
            label8.Text = "Year Built:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(PhoneNumBox);
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(ZipBox);
            groupBox1.Controls.Add(StateBox);
            groupBox1.Controls.Add(CityBox);
            groupBox1.Controls.Add(AptNoBox);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(StrtAddrBox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(14, 40);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(625, 150);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Address";
            // 
            // PhoneNumBox
            // 
            PhoneNumBox.Location = new Point(471, 53);
            PhoneNumBox.Margin = new Padding(4, 3, 4, 3);
            PhoneNumBox.Mask = "(999) 000-0000";
            PhoneNumBox.Name = "PhoneNumBox";
            PhoneNumBox.Size = new Size(96, 23);
            PhoneNumBox.TabIndex = 3;
            PhoneNumBox.MouseEnter += PhoneNumBox_MouseEnter;
            PhoneNumBox.MouseLeave += PhoneNumBox_MouseLeave;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(400, 55);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(53, 16);
            label18.TabIndex = 10;
            label18.Text = "Ph. No";
            // 
            // ZipBox
            // 
            ZipBox.Location = new Point(159, 113);
            ZipBox.Margin = new Padding(4, 3, 4, 3);
            ZipBox.Name = "ZipBox";
            ZipBox.Size = new Size(234, 23);
            ZipBox.TabIndex = 5;
            ZipBox.MouseEnter += ZipBox_MouseEnter;
            ZipBox.MouseLeave += ZipBox_MouseLeave;
            // 
            // StateBox
            // 
            StateBox.Location = new Point(159, 83);
            StateBox.Margin = new Padding(4, 3, 4, 3);
            StateBox.Name = "StateBox";
            StateBox.Size = new Size(234, 23);
            StateBox.TabIndex = 4;
            StateBox.MouseEnter += StateBox_MouseEnter;
            StateBox.MouseLeave += StateBox_MouseLeave;
            // 
            // CityBox
            // 
            CityBox.Location = new Point(159, 53);
            CityBox.Margin = new Padding(4, 3, 4, 3);
            CityBox.Name = "CityBox";
            CityBox.Size = new Size(234, 23);
            CityBox.TabIndex = 2;
            CityBox.MouseEnter += CityBox_MouseEnter;
            CityBox.MouseLeave += CityBox_MouseLeave;
            // 
            // AptNoBox
            // 
            AptNoBox.Location = new Point(471, 21);
            AptNoBox.Margin = new Padding(4, 3, 4, 3);
            AptNoBox.Name = "AptNoBox";
            AptNoBox.Size = new Size(61, 23);
            AptNoBox.TabIndex = 1;
            AptNoBox.MouseEnter += AptNoBox_MouseEnter;
            AptNoBox.MouseLeave += AptNoBox_MouseLeave;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(400, 24);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(58, 16);
            label5.TabIndex = 5;
            label5.Text = "Apt No:";
            // 
            // StrtAddrBox
            // 
            StrtAddrBox.Location = new Point(159, 23);
            StrtAddrBox.Margin = new Padding(4, 3, 4, 3);
            StrtAddrBox.Name = "StrtAddrBox";
            StrtAddrBox.Size = new Size(234, 23);
            StrtAddrBox.TabIndex = 0;
            StrtAddrBox.MouseEnter += StrtAddrBox_MouseEnter;
            StrtAddrBox.MouseLeave += StrtAddrBox_MouseLeave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(44, 115);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(96, 16);
            label4.TabIndex = 3;
            label4.Text = "Postal Code:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(100, 84);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(47, 16);
            label3.TabIndex = 2;
            label3.Text = "State:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(110, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(37, 16);
            label2.TabIndex = 1;
            label2.Text = "City:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(114, 16);
            label1.TabIndex = 0;
            label1.Text = "Street Address:";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { NewFileBtn, SaveBtn });
            menuStrip1.Location = new Point(4, 3);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1138, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // NewFileBtn
            // 
            NewFileBtn.Image = Properties.Resources.NewRoom1;
            NewFileBtn.Name = "NewFileBtn";
            NewFileBtn.Size = new Size(80, 20);
            NewFileBtn.Text = "New File";
            NewFileBtn.Click += NewFileBtn_Click;
            // 
            // SaveBtn
            // 
            SaveBtn.Enabled = false;
            SaveBtn.Image = Properties.Resources.savepageLarge;
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(59, 20);
            SaveBtn.Text = "Save";
            SaveBtn.Click += SaveBtn_Click;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(192, 255, 255);
            tabPage2.Controls.Add(panel1);
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Controls.Add(tabControl3);
            tabPage2.Controls.Add(listBox1);
            tabPage2.Controls.Add(label21);
            tabPage2.Controls.Add(EditBtn);
            tabPage2.Controls.Add(comboBox1);
            tabPage2.ImageIndex = 1;
            tabPage2.Location = new Point(4, 27);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.Size = new Size(1146, 851);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Inventory";
            // 
            // panel1
            // 
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(menuStrip2);
            panel1.Location = new Point(631, 29);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(500, 381);
            panel1.TabIndex = 6;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(496, 343);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // menuStrip2
            // 
            menuStrip2.Dock = DockStyle.Bottom;
            menuStrip2.Items.AddRange(new ToolStripItem[] { AddBtn, toolStripMenuItem2, toolStripMenuItem3, toolStripMenuItem4, toolStripTextBox1 });
            menuStrip2.Location = new Point(0, 350);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Padding = new Padding(7, 2, 0, 2);
            menuStrip2.Size = new Size(496, 27);
            menuStrip2.TabIndex = 0;
            menuStrip2.Text = "menuStrip2";
            // 
            // AddBtn
            // 
            AddBtn.Image = Properties.Resources.vector_icon;
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(57, 23);
            AddBtn.Text = "Add";
            AddBtn.Click += AddBtn_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Image = Properties.Resources.DeleteRoom;
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(68, 23);
            toolStripMenuItem2.Text = "Delete";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Image = Properties.Resources.left_arrow_icon;
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(28, 23);
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Image = Properties.Resources.right_arrow_icon;
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(28, 23);
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.Size = new Size(116, 23);
            toolStripTextBox1.Text = "0 of 0";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AllowUserToResizeColumns = false;
            dataGridView2.AllowUserToResizeRows = false;
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.ColumnHeadersVisible = false;
            dataGridView2.Location = new Point(212, 29);
            dataGridView2.Margin = new Padding(4, 3, 4, 3);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView2.RowTemplate.ReadOnly = true;
            dataGridView2.RowTemplate.Resizable = DataGridViewTriState.False;
            dataGridView2.ScrollBars = ScrollBars.Vertical;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.ShowCellErrors = false;
            dataGridView2.ShowCellToolTips = false;
            dataGridView2.ShowEditingIcon = false;
            dataGridView2.ShowRowErrors = false;
            dataGridView2.Size = new Size(412, 382);
            dataGridView2.TabIndex = 5;
            dataGridView2.CellClick += dataGridView2_CellClick;
            // 
            // tabControl3
            // 
            tabControl3.Controls.Add(tabPage8);
            tabControl3.Controls.Add(tabPage9);
            tabControl3.Controls.Add(tabPage10);
            tabControl3.Controls.Add(tabPage11);
            tabControl3.Controls.Add(tabPage12);
            tabControl3.ImageList = imageList2;
            tabControl3.Location = new Point(215, 418);
            tabControl3.Margin = new Padding(4, 3, 4, 3);
            tabControl3.Name = "tabControl3";
            tabControl3.SelectedIndex = 0;
            tabControl3.Size = new Size(922, 422);
            tabControl3.TabIndex = 4;
            // 
            // tabPage8
            // 
            tabPage8.BackColor = SystemColors.GradientInactiveCaption;
            tabPage8.Controls.Add(menuStrip3);
            tabPage8.ImageIndex = 0;
            tabPage8.Location = new Point(4, 71);
            tabPage8.Margin = new Padding(4, 3, 4, 3);
            tabPage8.Name = "tabPage8";
            tabPage8.Padding = new Padding(4, 3, 4, 3);
            tabPage8.Size = new Size(914, 347);
            tabPage8.TabIndex = 0;
            tabPage8.Text = "General";
            // 
            // menuStrip3
            // 
            menuStrip3.BackColor = SystemColors.ActiveCaption;
            menuStrip3.Items.AddRange(new ToolStripItem[] { newInvItmBtn, SaveInvBtn, delBtn });
            menuStrip3.Location = new Point(4, 3);
            menuStrip3.Name = "menuStrip3";
            menuStrip3.Padding = new Padding(7, 2, 0, 2);
            menuStrip3.Size = new Size(906, 24);
            menuStrip3.TabIndex = 0;
            menuStrip3.Text = "menuStrip3";
            // 
            // newInvItmBtn
            // 
            newInvItmBtn.Image = Properties.Resources.NewInventoryItem;
            newInvItmBtn.Name = "newInvItmBtn";
            newInvItmBtn.Size = new Size(139, 20);
            newInvItmBtn.Text = "New Inventory Item";
            // 
            // SaveInvBtn
            // 
            SaveInvBtn.Image = Properties.Resources.savepage;
            SaveInvBtn.Name = "SaveInvBtn";
            SaveInvBtn.Size = new Size(59, 20);
            SaveInvBtn.Text = "Save";
            // 
            // delBtn
            // 
            delBtn.Image = Properties.Resources.cancel;
            delBtn.Name = "delBtn";
            delBtn.Size = new Size(68, 20);
            delBtn.Text = "Delete";
            // 
            // tabPage9
            // 
            tabPage9.ImageIndex = 1;
            tabPage9.Location = new Point(4, 71);
            tabPage9.Margin = new Padding(4, 3, 4, 3);
            tabPage9.Name = "tabPage9";
            tabPage9.Padding = new Padding(4, 3, 4, 3);
            tabPage9.Size = new Size(914, 347);
            tabPage9.TabIndex = 1;
            tabPage9.Text = "Maintenance/Repair History";
            tabPage9.UseVisualStyleBackColor = true;
            // 
            // tabPage10
            // 
            tabPage10.ImageIndex = 2;
            tabPage10.Location = new Point(4, 71);
            tabPage10.Margin = new Padding(4, 3, 4, 3);
            tabPage10.Name = "tabPage10";
            tabPage10.Padding = new Padding(4, 3, 4, 3);
            tabPage10.Size = new Size(914, 347);
            tabPage10.TabIndex = 2;
            tabPage10.Text = "Warranty/Insurance";
            tabPage10.UseVisualStyleBackColor = true;
            // 
            // tabPage11
            // 
            tabPage11.Controls.Add(FAttBox);
            tabPage11.ImageIndex = 3;
            tabPage11.Location = new Point(4, 71);
            tabPage11.Margin = new Padding(4, 3, 4, 3);
            tabPage11.Name = "tabPage11";
            tabPage11.Padding = new Padding(4, 3, 4, 3);
            tabPage11.Size = new Size(914, 347);
            tabPage11.TabIndex = 3;
            tabPage11.Text = "File Attachments";
            tabPage11.UseVisualStyleBackColor = true;
            // 
            // FAttBox
            // 
            FAttBox.Dock = DockStyle.Fill;
            FAttBox.FormattingEnabled = true;
            FAttBox.Location = new Point(4, 3);
            FAttBox.Margin = new Padding(4, 3, 4, 3);
            FAttBox.Name = "FAttBox";
            FAttBox.Size = new Size(906, 341);
            FAttBox.TabIndex = 0;
            // 
            // tabPage12
            // 
            tabPage12.ImageIndex = 4;
            tabPage12.Location = new Point(4, 71);
            tabPage12.Margin = new Padding(4, 3, 4, 3);
            tabPage12.Name = "tabPage12";
            tabPage12.Padding = new Padding(4, 3, 4, 3);
            tabPage12.Size = new Size(914, 347);
            tabPage12.TabIndex = 4;
            tabPage12.Text = "Notes";
            tabPage12.UseVisualStyleBackColor = true;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth8Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "GeneralItems.bmp");
            imageList2.Images.SetKeyName(1, "Maintenance.bmp");
            imageList2.Images.SetKeyName(2, "Warranty.bmp");
            imageList2.Images.SetKeyName(3, "Attachment.bmp");
            imageList2.Images.SetKeyName(4, "Notes.bmp");
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(13, 130);
            listBox1.Margin = new Padding(4, 3, 4, 3);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(192, 692);
            listBox1.TabIndex = 3;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(10, 13);
            label21.Margin = new Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new Size(52, 15);
            label21.TabIndex = 2;
            label21.Text = "Filter by:";
            // 
            // EditBtn
            // 
            EditBtn.BackColor = SystemColors.ActiveCaption;
            EditBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditBtn.Location = new Point(9, 84);
            EditBtn.Margin = new Padding(4, 3, 4, 3);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(196, 39);
            EditBtn.TabIndex = 1;
            EditBtn.Text = "Edit Categories...";
            EditBtn.UseVisualStyleBackColor = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Category", "Location" });
            comboBox1.Location = new Point(9, 29);
            comboBox1.Margin = new Padding(4, 3, 4, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(195, 28);
            comboBox1.TabIndex = 0;
            comboBox1.Text = "Category";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Residence.bmp");
            imageList1.Images.SetKeyName(1, "edit-icon.bmp");
            // 
            // OFD
            // 
            OFD.Title = "Select Image from Files...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1154, 907);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Home Inventory Manager      by Wil Brown Software ";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabControl2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            tabControl3.ResumeLayout(false);
            tabPage8.ResumeLayout(false);
            tabPage8.PerformLayout();
            menuStrip3.ResumeLayout(false);
            menuStrip3.PerformLayout();
            tabPage11.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button DelAppBtn;
        private System.Windows.Forms.Button NewAppBtn;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox LotAreaBox;
        private System.Windows.Forms.TextBox IntAreaBox;
        private System.Windows.Forms.TextBox yrbltBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox ZipBox;
        private System.Windows.Forms.TextBox StateBox;
        private System.Windows.Forms.TextBox CityBox;
        private System.Windows.Forms.TextBox AptNoBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox StrtAddrBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox GarageBox;

        public TextBox textBox4 { get; private set; }

        private System.Windows.Forms.TextBox BathRmBox;
        private System.Windows.Forms.TextBox BedRmBox;
        private TextBox NotesBox;
        private TextBox MortgageBox;
        private Label label13;
        private TextBox InsuranceBox;
        private Label label14;
        private TextBox WarrantyBox;
        private Label label15;
        private Label label17;
        private Label label16;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem NewFileBtn;
        private ToolStripMenuItem SaveBtn;
        private Label label18;
        private MaskedTextBox PhoneNumBox;
        private Label label20;
        private Label label19;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private Label label21;
        private Button EditBtn;
        private DataGridView dataGridView2;
        private TabControl tabControl3;
        private TabPage tabPage8;
        private TabPage tabPage9;
        private TabPage tabPage10;
        private TabPage tabPage11;
        private TabPage tabPage12;
        private Panel panel1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem AddBtn;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripTextBox toolStripTextBox1;
        private OpenFileDialog OFD;
        private MenuStrip menuStrip3;
        private ToolStripMenuItem newInvItmBtn;
        private ToolStripMenuItem SaveInvBtn;
        private ToolStripMenuItem delBtn;
        private ImageList imageList2;
        private PictureBox pictureBox1;
        private ListBox FAttBox;
    }
}

