namespace ISA
{
    partial class FrmProduct
    {
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProduct));
            btnDelete = new Button();
            btnSearch = new Button();
            btnUpdate = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            labelgrid = new Label();
            dataGridView1 = new DataGridView();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            labelCustomer = new Label();
            label3 = new Label();
            label5 = new Label();
            txtqty = new TextBox();
            txtsup = new TextBox();
            label6 = new Label();
            txtupis = new TextBox();
            btnRefresh = new Button();
            button6 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(244, 63, 94);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Image = Properties.Resources.bin;
            btnDelete.ImageAlign = ContentAlignment.MiddleRight;
            btnDelete.Location = new Point(361, 268);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(97, 39);
            btnDelete.TabIndex = 49;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(45, 212, 191);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Image = Properties.Resources.search;
            btnSearch.ImageAlign = ContentAlignment.MiddleRight;
            btnSearch.Location = new Point(361, 80);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(97, 39);
            btnSearch.TabIndex = 48;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(56, 189, 248);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Image = Properties.Resources.update;
            btnUpdate.ImageAlign = ContentAlignment.MiddleRight;
            btnUpdate.Location = new Point(361, 219);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(97, 39);
            btnUpdate.TabIndex = 47;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(163, 230, 53);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Image = Properties.Resources.edit;
            btnEdit.ImageAlign = ContentAlignment.MiddleRight;
            btnEdit.Location = new Point(361, 172);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(97, 39);
            btnEdit.TabIndex = 46;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(74, 222, 128);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Image = Properties.Resources.add;
            btnAdd.ImageAlign = ContentAlignment.MiddleRight;
            btnAdd.Location = new Point(361, 127);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(97, 39);
            btnAdd.TabIndex = 45;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // labelgrid
            // 
            labelgrid.AutoSize = true;
            labelgrid.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelgrid.Location = new Point(58, 336);
            labelgrid.Name = "labelgrid";
            labelgrid.Size = new Size(283, 31);
            labelgrid.TabIndex = 44;
            labelgrid.Text = "Product Information List";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.HighlightText;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(45, 389);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(414, 337);
            dataGridView1.TabIndex = 43;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(167, 135);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(147, 27);
            textBox2.TabIndex = 42;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(167, 85);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(147, 27);
            textBox1.TabIndex = 41;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 145);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 40;
            label2.Text = "Product Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 96);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 39;
            label1.Text = "Product ID";
            // 
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCustomer.Location = new Point(133, 25);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(235, 31);
            labelCustomer.TabIndex = 38;
            labelCustomer.Text = "Product Information";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 197);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 50;
            label3.Text = "Quantity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 244);
            label5.Name = "label5";
            label5.Size = new Size(128, 20);
            label5.TabIndex = 52;
            label5.Text = "Unit Price in Stock";
            // 
            // txtqty
            // 
            txtqty.BorderStyle = BorderStyle.FixedSingle;
            txtqty.Location = new Point(167, 187);
            txtqty.Margin = new Padding(3, 4, 3, 4);
            txtqty.Name = "txtqty";
            txtqty.Size = new Size(147, 27);
            txtqty.TabIndex = 54;
            // 
            // txtsup
            // 
            txtsup.BorderStyle = BorderStyle.FixedSingle;
            txtsup.Location = new Point(167, 279);
            txtsup.Margin = new Padding(3, 4, 3, 4);
            txtsup.Name = "txtsup";
            txtsup.ReadOnly = true;
            txtsup.Size = new Size(147, 27);
            txtsup.TabIndex = 56;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 289);
            label6.Name = "label6";
            label6.Size = new Size(104, 20);
            label6.TabIndex = 57;
            label6.Text = "Sale Unit Price";
            // 
            // txtupis
            // 
            txtupis.BorderStyle = BorderStyle.FixedSingle;
            txtupis.Location = new Point(167, 235);
            txtupis.Margin = new Padding(3, 4, 3, 4);
            txtupis.Name = "txtupis";
            txtupis.Size = new Size(147, 27);
            txtupis.TabIndex = 58;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(251, 191, 36);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ImageAlign = ContentAlignment.MiddleRight;
            btnRefresh.Location = new Point(361, 343);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(97, 39);
            btnRefresh.TabIndex = 59;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(244, 63, 94);
            button6.FlatStyle = FlatStyle.Flat;
            button6.ImageAlign = ContentAlignment.MiddleRight;
            button6.Location = new Point(406, 17);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(97, 39);
            button6.TabIndex = 60;
            button6.Text = "Logout";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // FrmProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(148, 163, 184);
            ClientSize = new Size(515, 743);
            Controls.Add(button6);
            Controls.Add(btnRefresh);
            Controls.Add(txtupis);
            Controls.Add(label6);
            Controls.Add(txtsup);
            Controls.Add(txtqty);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdate);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(labelgrid);
            Controls.Add(dataGridView1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelCustomer);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form Product";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDelete;
        private Button btnSearch;
        private Button btnUpdate;
        private Button btnEdit;
        private Button btnAdd;
        private Label labelgrid;
        private DataGridView dataGridView1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private Label labelCustomer;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox4;
        private TextBox txtqty;
        private TextBox txtsup;
        private Label label6;
        private TextBox txtupis;
        private Button btnRefresh;
        private Button button6;
        //private TextBox textBox4;
    }
}
