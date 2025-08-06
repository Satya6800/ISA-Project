namespace ISA
{
    partial class FrmImportDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmImportDetail));
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            combox1 = new ComboBox();
            txtName = new TextBox();
            txtSupid = new TextBox();
            comboBox2 = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtprocode = new TextBox();
            txtproname = new TextBox();
            label7 = new Label();
            txtqty = new TextBox();
            label8 = new Label();
            txtprice = new TextBox();
            label9 = new Label();
            listview = new ListView();
            btnAdd = new Button();
            btnsave = new Button();
            btnremove = new Button();
            label10 = new Label();
            txttotal = new TextBox();
            button6 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 33);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 0;
            label1.Text = "Import Date";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(14, 64);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(227, 27);
            dateTimePicker1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 111);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 2;
            label2.Text = "Staff's ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(177, 111);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 3;
            label3.Text = "Staff's Name";
            // 
            // combox1
            // 
            combox1.FlatStyle = FlatStyle.Flat;
            combox1.FormattingEnabled = true;
            combox1.Location = new Point(14, 147);
            combox1.Margin = new Padding(3, 4, 3, 4);
            combox1.Name = "combox1";
            combox1.Size = new Size(138, 28);
            combox1.TabIndex = 4;
            combox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Location = new Point(177, 147);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(131, 27);
            txtName.TabIndex = 5;
            // 
            // txtSupid
            // 
            txtSupid.BorderStyle = BorderStyle.FixedSingle;
            txtSupid.Location = new Point(16, 219);
            txtSupid.Margin = new Padding(3, 4, 3, 4);
            txtSupid.Name = "txtSupid";
            txtSupid.ReadOnly = true;
            txtSupid.Size = new Size(131, 27);
            txtSupid.TabIndex = 9;
            // 
            // comboBox2
            // 
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(179, 219);
            comboBox2.Margin = new Padding(3, 4, 3, 4);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(138, 28);
            comboBox2.TabIndex = 8;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(186, 189);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 7;
            label4.Text = "Supplier";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 189);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 6;
            label5.Text = "Supplier's ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 273);
            label6.Name = "label6";
            label6.Size = new Size(106, 20);
            label6.TabIndex = 10;
            label6.Text = "Product's code";
            // 
            // txtprocode
            // 
            txtprocode.BorderStyle = BorderStyle.FixedSingle;
            txtprocode.Location = new Point(16, 311);
            txtprocode.Margin = new Padding(3, 4, 3, 4);
            txtprocode.Name = "txtprocode";
            txtprocode.Size = new Size(98, 27);
            txtprocode.TabIndex = 11;
            txtprocode.TextChanged += txtprocode_TextChanged;
            // 
            // txtproname
            // 
            txtproname.BorderStyle = BorderStyle.FixedSingle;
            txtproname.Location = new Point(134, 311);
            txtproname.Margin = new Padding(3, 4, 3, 4);
            txtproname.Name = "txtproname";
            txtproname.Size = new Size(118, 27);
            txtproname.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(134, 273);
            label7.Name = "label7";
            label7.Size = new Size(113, 20);
            label7.TabIndex = 12;
            label7.Text = "Product's Name";
            // 
            // txtqty
            // 
            txtqty.BorderStyle = BorderStyle.FixedSingle;
            txtqty.Location = new Point(269, 312);
            txtqty.Margin = new Padding(3, 4, 3, 4);
            txtqty.Name = "txtqty";
            txtqty.Size = new Size(99, 27);
            txtqty.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(269, 275);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 14;
            label8.Text = "Quantity";
            // 
            // txtprice
            // 
            txtprice.BorderStyle = BorderStyle.FixedSingle;
            txtprice.Location = new Point(379, 312);
            txtprice.Margin = new Padding(3, 4, 3, 4);
            txtprice.Name = "txtprice";
            txtprice.Size = new Size(109, 27);
            txtprice.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(379, 275);
            label9.Name = "label9";
            label9.Size = new Size(72, 20);
            label9.TabIndex = 16;
            label9.Text = "Unit Price";
            // 
            // listview
            // 
            listview.Location = new Point(16, 361);
            listview.Margin = new Padding(3, 4, 3, 4);
            listview.Name = "listview";
            listview.Size = new Size(494, 261);
            listview.TabIndex = 18;
            listview.UseCompatibleStateImageBehavior = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(74, 222, 128);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Image = Properties.Resources.add;
            btnAdd.ImageAlign = ContentAlignment.MiddleRight;
            btnAdd.Location = new Point(520, 361);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 40);
            btnAdd.TabIndex = 19;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(163, 230, 53);
            btnsave.FlatStyle = FlatStyle.Flat;
            btnsave.Image = Properties.Resources.update;
            btnsave.ImageAlign = ContentAlignment.MiddleRight;
            btnsave.Location = new Point(521, 593);
            btnsave.Margin = new Padding(3, 4, 3, 4);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(95, 39);
            btnsave.TabIndex = 20;
            btnsave.Text = "Save";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // btnremove
            // 
            btnremove.BackColor = Color.FromArgb(244, 63, 94);
            btnremove.FlatStyle = FlatStyle.Flat;
            btnremove.Image = Properties.Resources.bin;
            btnremove.ImageAlign = ContentAlignment.MiddleRight;
            btnremove.Location = new Point(521, 409);
            btnremove.Margin = new Padding(3, 4, 3, 4);
            btnremove.Name = "btnremove";
            btnremove.Size = new Size(95, 35);
            btnremove.TabIndex = 21;
            btnremove.Text = "Remove";
            btnremove.UseVisualStyleBackColor = false;
            btnremove.Click += btnremove_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(330, 653);
            label10.Name = "label10";
            label10.Size = new Size(42, 20);
            label10.TabIndex = 22;
            label10.Text = "Total";
            // 
            // txttotal
            // 
            txttotal.BorderStyle = BorderStyle.FixedSingle;
            txttotal.Location = new Point(379, 644);
            txttotal.Margin = new Padding(3, 4, 3, 4);
            txttotal.Name = "txttotal";
            txttotal.ReadOnly = true;
            txttotal.Size = new Size(131, 27);
            txttotal.TabIndex = 23;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(244, 63, 94);
            button6.FlatStyle = FlatStyle.Flat;
            button6.ImageAlign = ContentAlignment.MiddleRight;
            button6.Location = new Point(519, 489);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(97, 39);
            button6.TabIndex = 62;
            button6.Text = "Logout";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // FrmImportDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(148, 163, 184);
            ClientSize = new Size(647, 691);
            Controls.Add(button6);
            Controls.Add(txttotal);
            Controls.Add(label10);
            Controls.Add(btnremove);
            Controls.Add(btnsave);
            Controls.Add(btnAdd);
            Controls.Add(listview);
            Controls.Add(txtprice);
            Controls.Add(label9);
            Controls.Add(txtqty);
            Controls.Add(label8);
            Controls.Add(txtproname);
            Controls.Add(label7);
            Controls.Add(txtprocode);
            Controls.Add(label6);
            Controls.Add(txtSupid);
            Controls.Add(comboBox2);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(txtName);
            Controls.Add(combox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmImportDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frm ImportDetail";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dateTimePicker1;
        private Label label2;
        private Label label3;
        private ComboBox combox1;
        private TextBox txtName;
        private TextBox txtSupid;
        private ComboBox comboBox2;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtprocode;
        private TextBox txtproname;
        private Label label7;
        private TextBox txtqty;
        private Label label8;
        private TextBox txtprice;
        private Label label9;
        private ListView listview;
        private Button btnAdd;
        private Button btnsave;
        private Button btnremove;
        private Label label10;
        private TextBox txttotal;
        private TextBox textBox1;
        private Button button6;
    }
}