namespace ISA
{
    partial class FrmPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPayment));
            txtpaycode = new TextBox();
            label1 = new Label();
            label2 = new Label();
            dateTimePicker = new DateTimePicker();
            txtstaffname = new TextBox();
            cbostaffid = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            cboordcode = new ComboBox();
            label3 = new Label();
            btnpay = new Button();
            label6 = new Label();
            txtdeposit = new TextBox();
            txttotal = new TextBox();
            label7 = new Label();
            label8 = new Label();
            button6 = new Button();
            txtremain = new TextBox();
            SuspendLayout();
            // 
            // txtpaycode
            // 
            txtpaycode.BorderStyle = BorderStyle.FixedSingle;
            txtpaycode.Location = new Point(14, 68);
            txtpaycode.Margin = new Padding(3, 4, 3, 4);
            txtpaycode.Name = "txtpaycode";
            txtpaycode.Size = new Size(114, 27);
            txtpaycode.TabIndex = 0;
            txtpaycode.TextChanged += txtpaycode_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 32);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 1;
            label1.Text = "Payment Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(177, 32);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 2;
            label2.Text = "Payment Date";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(177, 68);
            dateTimePicker.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(244, 27);
            dateTimePicker.TabIndex = 3;
            // 
            // txtstaffname
            // 
            txtstaffname.BorderStyle = BorderStyle.FixedSingle;
            txtstaffname.Location = new Point(177, 165);
            txtstaffname.Margin = new Padding(3, 4, 3, 4);
            txtstaffname.Name = "txtstaffname";
            txtstaffname.ReadOnly = true;
            txtstaffname.Size = new Size(131, 27);
            txtstaffname.TabIndex = 56;
            // 
            // cbostaffid
            // 
            cbostaffid.FlatStyle = FlatStyle.Flat;
            cbostaffid.FormattingEnabled = true;
            cbostaffid.Location = new Point(14, 165);
            cbostaffid.Margin = new Padding(3, 4, 3, 4);
            cbostaffid.Name = "cbostaffid";
            cbostaffid.Size = new Size(114, 28);
            cbostaffid.TabIndex = 55;
            cbostaffid.SelectedIndexChanged += cbostaffid_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(177, 129);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 54;
            label4.Text = "Staff's Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 129);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 53;
            label5.Text = "Staff's ID";
            // 
            // cboordcode
            // 
            cboordcode.FlatStyle = FlatStyle.Flat;
            cboordcode.FormattingEnabled = true;
            cboordcode.Location = new Point(343, 165);
            cboordcode.Margin = new Padding(3, 4, 3, 4);
            cboordcode.Name = "cboordcode";
            cboordcode.Size = new Size(114, 28);
            cboordcode.TabIndex = 58;
            cboordcode.SelectedIndexChanged += cboordcode_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(344, 129);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 57;
            label3.Text = "Order Code";
            // 
            // btnpay
            // 
            btnpay.BackColor = Color.FromArgb(74, 222, 128);
            btnpay.FlatStyle = FlatStyle.Flat;
            btnpay.Image = Properties.Resources.wallet;
            btnpay.ImageAlign = ContentAlignment.MiddleRight;
            btnpay.Location = new Point(343, 343);
            btnpay.Margin = new Padding(3, 4, 3, 4);
            btnpay.Name = "btnpay";
            btnpay.Size = new Size(113, 47);
            btnpay.TabIndex = 60;
            btnpay.Text = "Payment";
            btnpay.TextAlign = ContentAlignment.MiddleLeft;
            btnpay.UseVisualStyleBackColor = false;
            btnpay.Click += btnpay_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(177, 227);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 62;
            label6.Text = "Deposit";
            // 
            // txtdeposit
            // 
            txtdeposit.BorderStyle = BorderStyle.FixedSingle;
            txtdeposit.Location = new Point(177, 263);
            txtdeposit.Margin = new Padding(3, 4, 3, 4);
            txtdeposit.Name = "txtdeposit";
            txtdeposit.Size = new Size(131, 27);
            txtdeposit.TabIndex = 61;
            // 
            // txttotal
            // 
            txttotal.BorderStyle = BorderStyle.FixedSingle;
            txttotal.Location = new Point(14, 263);
            txttotal.Margin = new Padding(3, 4, 3, 4);
            txttotal.Name = "txttotal";
            txttotal.Size = new Size(131, 27);
            txttotal.TabIndex = 63;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 227);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 65;
            label7.Text = "Total";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(343, 227);
            label8.Name = "label8";
            label8.Size = new Size(59, 20);
            label8.TabIndex = 66;
            label8.Text = "Remain";
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(244, 63, 94);
            button6.FlatStyle = FlatStyle.Flat;
            button6.ImageAlign = ContentAlignment.MiddleRight;
            button6.Location = new Point(211, 343);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(97, 47);
            button6.TabIndex = 67;
            button6.Text = "Logout";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // txtremain
            // 
            txtremain.BorderStyle = BorderStyle.FixedSingle;
            txtremain.Location = new Point(343, 263);
            txtremain.Margin = new Padding(3, 4, 3, 4);
            txtremain.Name = "txtremain";
            txtremain.Size = new Size(114, 27);
            txtremain.TabIndex = 68;
            // 
            // FrmPayment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(148, 163, 184);
            ClientSize = new Size(495, 425);
            Controls.Add(txtremain);
            Controls.Add(button6);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txttotal);
            Controls.Add(label6);
            Controls.Add(txtdeposit);
            Controls.Add(btnpay);
            Controls.Add(cboordcode);
            Controls.Add(label3);
            Controls.Add(txtstaffname);
            Controls.Add(cbostaffid);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(dateTimePicker);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtpaycode);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmPayment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPayment";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtpaycode;
        private Label label1;
        private Label label2;
        private DateTimePicker dateTimePicker;
        private TextBox txtstaffname;
        private ComboBox cbostaffid;
        private Label label4;
        private Label label5;
        private ComboBox cboordcode;
        private Label label3;
        private Button btnpay;
        private Label label6;
        private TextBox txtdeposit;
        private TextBox txttotal;
        private Label label7;
        private Label label8;
        private Button button6;
        private TextBox txtremain;
    }
}