namespace gurwan_helnii_toli_bicig
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtSearch = new TextBox();
            label2 = new Label();
            cboLanguage = new ComboBox();
            dataGridView1 = new DataGridView();
            Англи = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            listBox1 = new ListBox();
            txtRussian = new TextBox();
            txtMongolian = new TextBox();
            txtEnglish = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            label6 = new Label();
            Gerelmaa = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Хайх:";
            label1.Click += label1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(63, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(480, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(569, 15);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 2;
            label2.Text = "Хэл:";
            // 
            // cboLanguage
            // 
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Items.AddRange(new object[] { "Бүгд", "", "Англи", "", "Монгол", "", "Орос" });
            cboLanguage.Location = new Point(611, 12);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(151, 28);
            cboLanguage.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Англи, Column2, Column3 });
            dataGridView1.Location = new Point(12, 56);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(428, 284);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Англи
            // 
            Англи.HeaderText = "Англи";
            Англи.MinimumWidth = 6;
            Англи.Name = "Англи";
            Англи.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Монгол";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Орос";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "Хоосон" });
            listBox1.Location = new Point(504, 79);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(239, 24);
            listBox1.TabIndex = 6;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // txtRussian
            // 
            txtRussian.Location = new Point(575, 366);
            txtRussian.Name = "txtRussian";
            txtRussian.Size = new Size(148, 27);
            txtRussian.TabIndex = 8;
            // 
            // txtMongolian
            // 
            txtMongolian.Location = new Point(307, 366);
            txtMongolian.Name = "txtMongolian";
            txtMongolian.Size = new Size(177, 27);
            txtMongolian.TabIndex = 9;
            // 
            // txtEnglish
            // 
            txtEnglish.Location = new Point(63, 366);
            txtEnglish.Name = "txtEnglish";
            txtEnglish.Size = new Size(151, 27);
            txtEnglish.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 366);
            label3.Name = "label3";
            label3.Size = new Size(51, 20);
            label3.TabIndex = 11;
            label3.Text = "Англи";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(238, 366);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 12;
            label4.Text = "Монгол";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(524, 369);
            label5.Name = "label5";
            label5.Size = new Size(45, 20);
            label5.TabIndex = 13;
            label5.Text = "Орос";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 404);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "＋ Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(143, 404);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 15;
            btnEdit.Text = "✎ Засах";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(277, 404);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "▣ Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(414, 404);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(99, 29);
            btnClear.TabIndex = 17;
            btnClear.Text = "\t⟳ Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(192, 255, 192);
            btnSave.Location = new Point(535, 404);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 18;
            btnSave.Text = "▣ Санах";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 451);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 19;
            statusStrip1.Text = "Нийт: 10 үг · Санасан: 0";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(168, 20);
            toolStripStatusLabel1.Text = "Нийт: 10 үг · Санасан: 0";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(128, 255, 128);
            label6.Location = new Point(504, 56);
            label6.Name = "label6";
            label6.Size = new Size(91, 20);
            label6.TabIndex = 20;
            label6.Text = "Санасан үгс";
            // 
            // Gerelmaa
            // 
            Gerelmaa.BackColor = SystemColors.GradientActiveCaption;
            Gerelmaa.Location = new Point(502, 156);
            Gerelmaa.Name = "Gerelmaa";
            Gerelmaa.Size = new Size(153, 40);
            Gerelmaa.TabIndex = 21;
            Gerelmaa.Text = "Gerelmaa";
            Gerelmaa.UseVisualStyleBackColor = false;
            Gerelmaa.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 477);
            Controls.Add(Gerelmaa);
            Controls.Add(label6);
            Controls.Add(statusStrip1);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtEnglish);
            Controls.Add(txtMongolian);
            Controls.Add(txtRussian);
            Controls.Add(listBox1);
            Controls.Add(dataGridView1);
            Controls.Add(cboLanguage);
            Controls.Add(label2);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Name = "Form1";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Гурван хэлний толь бичиг";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSearch;
        private Label label2;
        private ComboBox cboLanguage;
        private DataGridView dataGridView1;
        private ListBox listBox1;
        private TextBox txtRussian;
        private TextBox txtMongolian;
        private TextBox txtEnglish;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSave;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private DataGridViewTextBoxColumn Англи;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Label label6;
        private Button Gerelmaa;
    }
}
