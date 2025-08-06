namespace ISA
{
    partial class Dashbord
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashbord));
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(251, 191, 36);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(86, 229);
            button1.Name = "button1";
            button1.Size = new Size(151, 47);
            button1.TabIndex = 0;
            button1.Text = "Product";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(41, 25);
            label1.Name = "label1";
            label1.Size = new Size(240, 41);
            label1.TabIndex = 1;
            label1.Text = "ISA DASHBORD";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(251, 191, 36);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(86, 297);
            button2.Name = "button2";
            button2.Size = new Size(151, 47);
            button2.TabIndex = 2;
            button2.Text = "Supplier";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(251, 191, 36);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(86, 163);
            button3.Name = "button3";
            button3.Size = new Size(151, 47);
            button3.TabIndex = 3;
            button3.Text = "Customer";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(251, 191, 36);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(86, 98);
            button4.Name = "button4";
            button4.Size = new Size(151, 47);
            button4.TabIndex = 4;
            button4.Text = "Staff";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(251, 191, 36);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Location = new Point(86, 369);
            button5.Name = "button5";
            button5.Size = new Size(151, 47);
            button5.TabIndex = 5;
            button5.Text = "ImportDetail";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(251, 191, 36);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Location = new Point(86, 445);
            button6.Name = "button6";
            button6.Size = new Size(151, 47);
            button6.TabIndex = 6;
            button6.Text = "InvoiceDetail";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(251, 191, 36);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Location = new Point(86, 519);
            button7.Name = "button7";
            button7.Size = new Size(151, 47);
            button7.TabIndex = 7;
            button7.Text = "Payment";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // Dashbord
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(328, 596);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Dashbord";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashbord";
            Load += Dashbord_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
    }
}