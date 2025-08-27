namespace KeysShop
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtinvNum = new TextBox();
            textBox2 = new TextBox();
            label5 = new Label();
            txtinvNam = new TextBox();
            label6 = new Label();
            label7 = new Label();
            txtPrice = new TextBox();
            label8 = new Label();
            txtItems = new TextBox();
            label9 = new Label();
            label10 = new Label();
            cbxItems = new ComboBox();
            dgvInvoice = new DataGridView();
            colItems = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colSubTotal = new DataGridViewTextBoxColumn();
            txtTotalprice = new TextBox();
            label11 = new Label();
            btnAdd = new Button();
            btnPrint = new Button();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoice).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Yellow;
            label1.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 93);
            label1.Name = "label1";
            label1.Size = new Size(579, 57);
            label1.TabIndex = 0;
            label1.Text = "طباعة الفاتورة - المفتاح المصري";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._8e1890f695c4ad3f84c783ebfdf9f10a_removebg_preview;
            pictureBox1.Location = new Point(1096, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(350, 262);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(505, 11);
            label2.Name = "label2";
            label2.Size = new Size(366, 50);
            label2.TabIndex = 2;
            label2.Text = "بِسْمِ اللَّهِ الرَّحْمَنِ الرَّحِيمِ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(467, 61);
            label3.Name = "label3";
            label3.Size = new Size(453, 20);
            label3.TabIndex = 3;
            label3.Text = "__________________________________________________________________________";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 163);
            label4.Name = "label4";
            label4.Size = new Size(176, 41);
            label4.TabIndex = 4;
            label4.Text = "رقم الفاتورة :";
            // 
            // txtinvNum
            // 
            txtinvNum.BorderStyle = BorderStyle.FixedSingle;
            txtinvNum.Cursor = Cursors.IBeam;
            txtinvNum.Font = new Font("Segoe UI", 18F);
            txtinvNum.ForeColor = Color.Red;
            txtinvNum.Location = new Point(202, 163);
            txtinvNum.Name = "txtinvNum";
            txtinvNum.Size = new Size(321, 47);
            txtinvNum.TabIndex = 6;
            txtinvNum.Text = "0000123";
            txtinvNum.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Cursor = Cursors.IBeam;
            textBox2.Font = new Font("Segoe UI", 18F);
            textBox2.ForeColor = Color.Blue;
            textBox2.Location = new Point(769, 163);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(321, 47);
            textBox2.TabIndex = 8;
            textBox2.TextAlign = HorizontalAlignment.Center;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(568, 163);
            label5.Name = "label5";
            label5.Size = new Size(195, 41);
            label5.TabIndex = 7;
            label5.Text = "تاريخ الفاتورة :";
            // 
            // txtinvNam
            // 
            txtinvNam.BorderStyle = BorderStyle.FixedSingle;
            txtinvNam.Cursor = Cursors.IBeam;
            txtinvNam.Font = new Font("Segoe UI", 18F);
            txtinvNam.Location = new Point(202, 228);
            txtinvNam.Name = "txtinvNam";
            txtinvNam.Size = new Size(888, 47);
            txtinvNam.TabIndex = 10;
            txtinvNam.TextAlign = HorizontalAlignment.Center;
            txtinvNam.TextChanged += textBox3_TextChanged;
            txtinvNam.KeyDown += txtinvNam_KeyDown;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(20, 228);
            label6.Name = "label6";
            label6.Size = new Size(169, 41);
            label6.TabIndex = 9;
            label6.Text = "الى السيد   :";
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label7.Location = new Point(47, 278);
            label7.Name = "label7";
            label7.Size = new Size(1385, 57);
            label7.TabIndex = 11;
            label7.Text = resources.GetString("label7.Text");
            // 
            // txtPrice
            // 
            txtPrice.BackColor = SystemColors.ControlLightLight;
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Cursor = Cursors.IBeam;
            txtPrice.Font = new Font("Segoe UI", 18F);
            txtPrice.Location = new Point(161, 403);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(292, 47);
            txtPrice.TabIndex = 13;
            txtPrice.TextAlign = HorizontalAlignment.Center;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(47, 403);
            label8.Name = "label8";
            label8.Size = new Size(108, 41);
            label8.TabIndex = 12;
            label8.Text = "السعر :";
            // 
            // txtItems
            // 
            txtItems.BorderStyle = BorderStyle.FixedSingle;
            txtItems.Cursor = Cursors.IBeam;
            txtItems.Font = new Font("Segoe UI", 18F);
            txtItems.Location = new Point(575, 403);
            txtItems.Name = "txtItems";
            txtItems.Size = new Size(307, 47);
            txtItems.TabIndex = 15;
            txtItems.Text = "1";
            txtItems.TextAlign = HorizontalAlignment.Center;
            txtItems.TextChanged += txtItems_TextChanged;
            txtItems.KeyDown += txtItems_KeyDown;
            txtItems.KeyPress += txtItems_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(459, 407);
            label9.Name = "label9";
            label9.Size = new Size(110, 41);
            label9.TabIndex = 14;
            label9.Text = "الكمية :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(47, 335);
            label10.Name = "label10";
            label10.Size = new Size(122, 41);
            label10.TabIndex = 16;
            label10.Text = "الصنف :";
            // 
            // cbxItems
            // 
            cbxItems.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbxItems.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbxItems.Font = new Font("Segoe UI", 18F);
            cbxItems.FormattingEnabled = true;
            cbxItems.Location = new Point(175, 335);
            cbxItems.Name = "cbxItems";
            cbxItems.Size = new Size(707, 49);
            cbxItems.TabIndex = 17;
            cbxItems.SelectedIndexChanged += cbxItems_SelectedIndexChanged;
            cbxItems.KeyDown += cbxItems_KeyDown;
            // 
            // dgvInvoice
            // 
            dgvInvoice.AllowUserToAddRows = false;
            dgvInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInvoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoice.Columns.AddRange(new DataGridViewColumn[] { colItems, colQuantity, colPrice, colSubTotal });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvInvoice.DefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoice.Location = new Point(31, 456);
            dgvInvoice.Name = "dgvInvoice";
            dgvInvoice.RowHeadersWidth = 51;
            dgvInvoice.Size = new Size(1385, 407);
            dgvInvoice.TabIndex = 18;
            dgvInvoice.CellBeginEdit += dgvInvoice_CellBeginEdit;
            dgvInvoice.CellContentClick += dataGridView1_CellContentClick;
            dgvInvoice.CellEndEdit += dgvInvoice_CellEndEdit;
            // 
            // colItems
            // 
            colItems.HeaderText = "الصنف";
            colItems.MinimumWidth = 6;
            colItems.Name = "colItems";
            colItems.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "الكمية";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            // 
            // colPrice
            // 
            colPrice.HeaderText = "السعر";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colSubTotal
            // 
            colSubTotal.HeaderText = "الاجمالي";
            colSubTotal.MinimumWidth = 6;
            colSubTotal.Name = "colSubTotal";
            colSubTotal.ReadOnly = true;
            // 
            // txtTotalprice
            // 
            txtTotalprice.BackColor = Color.FromArgb(0, 0, 192);
            txtTotalprice.BorderStyle = BorderStyle.FixedSingle;
            txtTotalprice.Cursor = Cursors.IBeam;
            txtTotalprice.Font = new Font("Segoe UI", 22F);
            txtTotalprice.ForeColor = Color.Yellow;
            txtTotalprice.Location = new Point(902, 388);
            txtTotalprice.Name = "txtTotalprice";
            txtTotalprice.Size = new Size(277, 56);
            txtTotalprice.TabIndex = 20;
            txtTotalprice.Text = "0";
            txtTotalprice.TextAlign = HorizontalAlignment.Center;
            txtTotalprice.TextChanged += txtTotalprice_TextChanged;
            txtTotalprice.KeyPress += txtTotalprice_KeyPress;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Red;
            label11.Location = new Point(961, 335);
            label11.Name = "label11";
            label11.Size = new Size(139, 41);
            label11.TabIndex = 19;
            label11.Text = "الاجمالي :";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Highlight;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Segoe UI", 14F);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(1185, 335);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(114, 109);
            btnAdd.TabIndex = 21;
            btnAdd.Text = "اضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = SystemColors.Highlight;
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.FlatStyle = FlatStyle.Popup;
            btnPrint.Font = new Font("Segoe UI", 14F);
            btnPrint.ForeColor = SystemColors.ButtonHighlight;
            btnPrint.Location = new Point(1305, 335);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(111, 109);
            btnPrint.TabIndex = 23;
            btnPrint.Text = "طباعة";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1433, 889);
            Controls.Add(btnPrint);
            Controls.Add(btnAdd);
            Controls.Add(txtTotalprice);
            Controls.Add(label11);
            Controls.Add(dgvInvoice);
            Controls.Add(cbxItems);
            Controls.Add(label10);
            Controls.Add(txtItems);
            Controls.Add(label9);
            Controls.Add(txtPrice);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtinvNam);
            Controls.Add(label6);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(txtinvNum);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "المفتاح المصري";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtinvNum;
        private TextBox textBox2;
        private Label label5;
        private TextBox txtinvNam;
        private Label label6;
        private Label label7;
        private TextBox txtPrice;
        private Label label8;
        private TextBox txtItems;
        private Label label9;
        private Label label10;
        private ComboBox cbxItems;
        private DataGridView dgvInvoice;
        private TextBox txtTotalprice;
        private Label label11;
        private Button btnAdd;
        private Button btnPrint;
        private DataGridViewTextBoxColumn colItems;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colSubTotal;
        private PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}
