namespace ISA
{
    partial class FrmInvoiceDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmInvoiceDetail));
            txttotal = new TextBox();
            label10 = new Label();
            listView = new ListView();
            txtprice = new TextBox();
            label9 = new Label();
            txtqty = new TextBox();
            label8 = new Label();
            txtproname = new TextBox();
            label7 = new Label();
            txtprocode = new TextBox();
            label6 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label1 = new Label();
            textBox2 = new TextBox();
            comboBox2 = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            comboBox1 = new ComboBox();
            btnremove = new Button();
            btnsave = new Button();
            btnAdd = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // txttotal
            // 
            txttotal.BorderStyle = BorderStyle.FixedSingle;
            txttotal.Location = new Point(383, 653);
            txttotal.Margin = new Padding(3, 4, 3, 4);
            txttotal.Name = "txttotal";
            txttotal.ReadOnly = true;
            txttotal.Size = new Size(116, 27);
            txttotal.TabIndex = 47;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(338, 663);
            label10.Name = "label10";
            label10.Size = new Size(42, 20);
            label10.TabIndex = 46;
            label10.Text = "Total";
            // 
            // listView
            // 
            listView.Location = new Point(24, 371);
            listView.Margin = new Padding(3, 4, 3, 4);
            listView.Name = "listView";
            listView.Size = new Size(475, 261);
            listView.TabIndex = 42;
            listView.UseCompatibleStateImageBehavior = false;
            // 
            // txtprice
            // 
            txtprice.BorderStyle = BorderStyle.FixedSingle;
            txtprice.Location = new Point(387, 321);
            txtprice.Margin = new Padding(3, 4, 3, 4);
            txtprice.Name = "txtprice";
            txtprice.Size = new Size(109, 27);
            txtprice.TabIndex = 41;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(387, 284);
            label9.Name = "label9";
            label9.Size = new Size(72, 20);
            label9.TabIndex = 40;
            label9.Text = "Unit Price";
            // 
            // txtqty
            // 
            txtqty.BorderStyle = BorderStyle.FixedSingle;
            txtqty.Location = new Point(277, 321);
            txtqty.Margin = new Padding(3, 4, 3, 4);
            txtqty.Name = "txtqty";
            txtqty.Size = new Size(99, 27);
            txtqty.TabIndex = 39;
            txtqty.TextChanged += txtqty_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(277, 284);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 38;
            label8.Text = "Quantity";
            // 
            // txtproname
            // 
            txtproname.BorderStyle = BorderStyle.FixedSingle;
            txtproname.Location = new Point(142, 320);
            txtproname.Margin = new Padding(3, 4, 3, 4);
            txtproname.Name = "txtproname";
            txtproname.Size = new Size(118, 27);
            txtproname.TabIndex = 37;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(142, 283);
            label7.Name = "label7";
            label7.Size = new Size(113, 20);
            label7.TabIndex = 36;
            label7.Text = "Product's Name";
            // 
            // txtprocode
            // 
            txtprocode.BorderStyle = BorderStyle.FixedSingle;
            txtprocode.Location = new Point(24, 320);
            txtprocode.Margin = new Padding(3, 4, 3, 4);
            txtprocode.Name = "txtprocode";
            txtprocode.Size = new Size(98, 27);
            txtprocode.TabIndex = 35;
            txtprocode.TextChanged += txtprocode_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 283);
            label6.Name = "label6";
            label6.Size = new Size(106, 20);
            label6.TabIndex = 34;
            label6.Text = "Product's code";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(185, 143);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(131, 27);
            textBox1.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(185, 107);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 27;
            label3.Text = "Customer's Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 107);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 26;
            label2.Text = "Customer's ID";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(22, 60);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(227, 27);
            dateTimePicker1.TabIndex = 25;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 29);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 24;
            label1.Text = "Invoice Date";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(185, 220);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(131, 27);
            textBox2.TabIndex = 52;
            // 
            // comboBox2
            // 
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(22, 220);
            comboBox2.Margin = new Padding(3, 4, 3, 4);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(138, 28);
            comboBox2.TabIndex = 51;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(185, 184);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 50;
            label4.Text = "Staff's Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 184);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 49;
            label5.Text = "Staff's ID";
            // 
            // comboBox1
            // 
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(22, 143);
            comboBox1.Margin = new Padding(3, 4, 3, 4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(138, 28);
            comboBox1.TabIndex = 53;
            // 
            // btnremove
            // 
            btnremove.BackColor = Color.FromArgb(244, 63, 94);
            btnremove.FlatStyle = FlatStyle.Flat;
            btnremove.Image = Properties.Resources.bin;
            btnremove.ImageAlign = ContentAlignment.MiddleRight;
            btnremove.Location = new Point(517, 411);
            btnremove.Margin = new Padding(3, 4, 3, 4);
            btnremove.Name = "btnremove";
            btnremove.Size = new Size(95, 35);
            btnremove.TabIndex = 56;
            btnremove.Text = "Remove";
            btnremove.UseVisualStyleBackColor = false;
            btnremove.Click += btnremove_Click_1;
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(163, 230, 53);
            btnsave.FlatStyle = FlatStyle.Flat;
            btnsave.Image = Properties.Resources.update;
            btnsave.ImageAlign = ContentAlignment.MiddleRight;
            btnsave.Location = new Point(517, 595);
            btnsave.Margin = new Padding(3, 4, 3, 4);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(95, 39);
            btnsave.TabIndex = 55;
            btnsave.Text = "Save";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(74, 222, 128);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Image = Properties.Resources.add;
            btnAdd.ImageAlign = ContentAlignment.MiddleRight;
            btnAdd.Location = new Point(515, 363);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 40);
            btnAdd.TabIndex = 54;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(244, 63, 94);
            button6.FlatStyle = FlatStyle.Flat;
            button6.ImageAlign = ContentAlignment.MiddleRight;
            button6.Location = new Point(517, 492);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(97, 39);
            button6.TabIndex = 63;
            button6.Text = "Logout";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // FrmInvoiceDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(148, 163, 184);
            ClientSize = new Size(625, 701);
            Controls.Add(button6);
            Controls.Add(btnremove);
            Controls.Add(btnsave);
            Controls.Add(btnAdd);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(comboBox2);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(txttotal);
            Controls.Add(label10);
            Controls.Add(listView);
            Controls.Add(txtprice);
            Controls.Add(label9);
            Controls.Add(txtqty);
            Controls.Add(label8);
            Controls.Add(txtproname);
            Controls.Add(label7);
            Controls.Add(txtprocode);
            Controls.Add(label6);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmInvoiceDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmInvoiceDetail";
            Load += FrmInvoiceDetail_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txttotal;
        private Label label10;
        private ListView listView;
        private TextBox txtprice;
        private Label label9;
        private TextBox txtqty;
        private Label label8;
        private TextBox txtproname;
        private Label label7;
        private TextBox txtprocode;
        private Label label6;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private Label label1;
        private TextBox txtcusid;
        private TextBox textBox2;
        private ComboBox comboBox2;
        private Label label4;
        private Label label5;
        private ComboBox comboBox1;
        private Button btnremove;
        private Button btnsave;
        private Button btnAdd;
        private Button button6;
    }
}