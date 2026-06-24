namespace Store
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            addToolStripMenuItem = new ToolStripMenuItem();
            productToolStripMenuItem1 = new ToolStripMenuItem();
            suplierToolStripMenuItem = new ToolStripMenuItem();
            typeOfProductToolStripMenuItem = new ToolStripMenuItem();
            productToolStripMenuItem = new ToolStripMenuItem();
            productToolStripMenuItem2 = new ToolStripMenuItem();
            suplierToolStripMenuItem1 = new ToolStripMenuItem();
            typeOfProductToolStripMenuItem1 = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            productToolStripMenuItem3 = new ToolStripMenuItem();
            suplierToolStripMenuItem2 = new ToolStripMenuItem();
            typeOfProductToolStripMenuItem2 = new ToolStripMenuItem();
            contextMenuStrip1 = new ContextMenuStrip(components);
            dataGridView1 = new DataGridView();
            ShowAll = new Button();
            ShowAllType = new Button();
            ShowAllSupliers = new Button();
            ProductMaxCount = new Button();
            button1 = new Button();
            ProductMinCost = new Button();
            ProductMaxCost = new Button();
            ShowBySome = new Button();
            ShowBySomeSuplier = new Button();
            OldestProduct = new Button();
            ShowAverage = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            comboBox2 = new ComboBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { addToolStripMenuItem, productToolStripMenuItem, deleteToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1190, 28);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { productToolStripMenuItem1, suplierToolStripMenuItem, typeOfProductToolStripMenuItem });
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(51, 24);
            addToolStripMenuItem.Text = "Add";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // productToolStripMenuItem1
            // 
            productToolStripMenuItem1.Name = "productToolStripMenuItem1";
            productToolStripMenuItem1.Size = new Size(224, 26);
            productToolStripMenuItem1.Text = "Product";
            productToolStripMenuItem1.Click += productToolStripMenuItem1_Click;
            productToolStripMenuItem1.TextChanged += productToolStripMenuItem1_TextChanged;
            // 
            // suplierToolStripMenuItem
            // 
            suplierToolStripMenuItem.Name = "suplierToolStripMenuItem";
            suplierToolStripMenuItem.Size = new Size(224, 26);
            suplierToolStripMenuItem.Text = "Suplier";
            suplierToolStripMenuItem.Click += suplierToolStripMenuItem_Click;
            // 
            // typeOfProductToolStripMenuItem
            // 
            typeOfProductToolStripMenuItem.Name = "typeOfProductToolStripMenuItem";
            typeOfProductToolStripMenuItem.Size = new Size(224, 26);
            typeOfProductToolStripMenuItem.Text = "Type of product";
            typeOfProductToolStripMenuItem.Click += typeOfProductToolStripMenuItem_Click;
            // 
            // productToolStripMenuItem
            // 
            productToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { productToolStripMenuItem2, suplierToolStripMenuItem1, typeOfProductToolStripMenuItem1 });
            productToolStripMenuItem.Name = "productToolStripMenuItem";
            productToolStripMenuItem.Size = new Size(49, 24);
            productToolStripMenuItem.Text = "Edit";
            productToolStripMenuItem.Click += productToolStripMenuItem_Click;
            // 
            // productToolStripMenuItem2
            // 
            productToolStripMenuItem2.Name = "productToolStripMenuItem2";
            productToolStripMenuItem2.Size = new Size(197, 26);
            productToolStripMenuItem2.Text = "Product";
            productToolStripMenuItem2.Click += productToolStripMenuItem2_Click;
            // 
            // suplierToolStripMenuItem1
            // 
            suplierToolStripMenuItem1.Name = "suplierToolStripMenuItem1";
            suplierToolStripMenuItem1.Size = new Size(197, 26);
            suplierToolStripMenuItem1.Text = "Suplier";
            suplierToolStripMenuItem1.Click += suplierToolStripMenuItem1_Click;
            // 
            // typeOfProductToolStripMenuItem1
            // 
            typeOfProductToolStripMenuItem1.Name = "typeOfProductToolStripMenuItem1";
            typeOfProductToolStripMenuItem1.Size = new Size(197, 26);
            typeOfProductToolStripMenuItem1.Text = "Type of product";
            typeOfProductToolStripMenuItem1.Click += typeOfProductToolStripMenuItem1_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { productToolStripMenuItem3, suplierToolStripMenuItem2, typeOfProductToolStripMenuItem2 });
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(67, 24);
            deleteToolStripMenuItem.Text = "Delete";
            // 
            // productToolStripMenuItem3
            // 
            productToolStripMenuItem3.Name = "productToolStripMenuItem3";
            productToolStripMenuItem3.Size = new Size(197, 26);
            productToolStripMenuItem3.Text = "Product";
            productToolStripMenuItem3.Click += productToolStripMenuItem3_Click;
            // 
            // suplierToolStripMenuItem2
            // 
            suplierToolStripMenuItem2.Name = "suplierToolStripMenuItem2";
            suplierToolStripMenuItem2.Size = new Size(197, 26);
            suplierToolStripMenuItem2.Text = "Suplier";
            suplierToolStripMenuItem2.Click += suplierToolStripMenuItem2_Click;
            // 
            // typeOfProductToolStripMenuItem2
            // 
            typeOfProductToolStripMenuItem2.Name = "typeOfProductToolStripMenuItem2";
            typeOfProductToolStripMenuItem2.Size = new Size(197, 26);
            typeOfProductToolStripMenuItem2.Text = "Type of product";
            typeOfProductToolStripMenuItem2.Click += typeOfProductToolStripMenuItem2_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 41);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1159, 277);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.ColumnAdded += dataGridView1_ColumnAdded;
            // 
            // ShowAll
            // 
            ShowAll.BackColor = Color.MediumAquamarine;
            ShowAll.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 238);
            ShowAll.Location = new Point(12, 340);
            ShowAll.Name = "ShowAll";
            ShowAll.Size = new Size(238, 61);
            ShowAll.TabIndex = 6;
            ShowAll.Text = "Вся інформація про товар";
            ShowAll.UseVisualStyleBackColor = false;
            ShowAll.Click += button1_Click;
            // 
            // ShowAllType
            // 
            ShowAllType.BackColor = Color.MediumAquamarine;
            ShowAllType.Location = new Point(12, 418);
            ShowAllType.Name = "ShowAllType";
            ShowAllType.Size = new Size(238, 50);
            ShowAllType.TabIndex = 7;
            ShowAllType.Text = "Всі типи товарів";
            ShowAllType.UseVisualStyleBackColor = false;
            ShowAllType.Click += button2_Click;
            // 
            // ShowAllSupliers
            // 
            ShowAllSupliers.BackColor = Color.MediumAquamarine;
            ShowAllSupliers.Location = new Point(12, 491);
            ShowAllSupliers.Name = "ShowAllSupliers";
            ShowAllSupliers.Size = new Size(238, 55);
            ShowAllSupliers.TabIndex = 8;
            ShowAllSupliers.Text = "Всі постачальники";
            ShowAllSupliers.UseVisualStyleBackColor = false;
            ShowAllSupliers.Click += button1_Click_1;
            // 
            // ProductMaxCount
            // 
            ProductMaxCount.BackColor = Color.Pink;
            ProductMaxCount.Location = new Point(269, 340);
            ProductMaxCount.Name = "ProductMaxCount";
            ProductMaxCount.Size = new Size(145, 97);
            ProductMaxCount.TabIndex = 9;
            ProductMaxCount.Text = "Товар з максимальною кількістю";
            ProductMaxCount.UseVisualStyleBackColor = false;
            ProductMaxCount.Click += ProductMaxCount_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Pink;
            button1.Location = new Point(272, 463);
            button1.Name = "button1";
            button1.Size = new Size(142, 83);
            button1.TabIndex = 10;
            button1.Text = "Товар з мінімальною кількістю";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_2;
            // 
            // ProductMinCost
            // 
            ProductMinCost.BackColor = Color.LightSteelBlue;
            ProductMinCost.Location = new Point(435, 463);
            ProductMinCost.Name = "ProductMinCost";
            ProductMinCost.Size = new Size(142, 83);
            ProductMinCost.TabIndex = 11;
            ProductMinCost.Text = "Товар з мінімальною собівартістю";
            ProductMinCost.UseVisualStyleBackColor = false;
            ProductMinCost.Click += ProductMinCost_Click;
            // 
            // ProductMaxCost
            // 
            ProductMaxCost.BackColor = Color.LightSteelBlue;
            ProductMaxCost.Location = new Point(435, 340);
            ProductMaxCost.Name = "ProductMaxCost";
            ProductMaxCost.Size = new Size(142, 97);
            ProductMaxCost.TabIndex = 12;
            ProductMaxCost.Text = "Товар з максимальною собівартістю";
            ProductMaxCost.UseVisualStyleBackColor = false;
            ProductMaxCost.Click += ProductMaxCost_Click;
            // 
            // ShowBySome
            // 
            ShowBySome.BackColor = Color.LemonChiffon;
            ShowBySome.ForeColor = Color.Black;
            ShowBySome.Location = new Point(795, 449);
            ShowBySome.Name = "ShowBySome";
            ShowBySome.Size = new Size(152, 97);
            ShowBySome.TabIndex = 13;
            ShowBySome.Text = "Відображення товарів заданої категорії";
            ShowBySome.UseVisualStyleBackColor = false;
            ShowBySome.Click += ShowBySome_Click;
            // 
            // ShowBySomeSuplier
            // 
            ShowBySomeSuplier.BackColor = Color.LemonChiffon;
            ShowBySomeSuplier.Location = new Point(979, 449);
            ShowBySomeSuplier.Name = "ShowBySomeSuplier";
            ShowBySomeSuplier.Size = new Size(162, 97);
            ShowBySomeSuplier.TabIndex = 14;
            ShowBySomeSuplier.Text = "Відображення товарів заданого постачальника";
            ShowBySomeSuplier.UseVisualStyleBackColor = false;
            ShowBySomeSuplier.Click += ShowBySomeSuplier_Click;
            // 
            // OldestProduct
            // 
            OldestProduct.BackColor = Color.DarkKhaki;
            OldestProduct.Location = new Point(599, 340);
            OldestProduct.Name = "OldestProduct";
            OldestProduct.Size = new Size(178, 97);
            OldestProduct.TabIndex = 15;
            OldestProduct.Text = "Найстаріший товар на складі";
            OldestProduct.UseVisualStyleBackColor = false;
            OldestProduct.Click += OldestProduct_Click;
            // 
            // ShowAverage
            // 
            ShowAverage.BackColor = Color.Plum;
            ShowAverage.Location = new Point(599, 463);
            ShowAverage.Name = "ShowAverage";
            ShowAverage.Size = new Size(178, 83);
            ShowAverage.TabIndex = 16;
            ShowAverage.Text = "Середня кількість товарів за кожним типом товару";
            ShowAverage.UseVisualStyleBackColor = false;
            ShowAverage.Click += ShowAverage_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(795, 389);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 31);
            comboBox1.TabIndex = 17;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(795, 340);
            label1.Name = "label1";
            label1.Size = new Size(162, 23);
            label1.TabIndex = 18;
            label1.Text = "Виберіть категорію";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(968, 340);
            label2.Name = "label2";
            label2.Size = new Size(203, 23);
            label2.TabIndex = 19;
            label2.Text = "Виберіть постачальника";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(979, 389);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(162, 31);
            comboBox2.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1190, 608);
            Controls.Add(comboBox2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(ShowAverage);
            Controls.Add(OldestProduct);
            Controls.Add(ShowBySomeSuplier);
            Controls.Add(ShowBySome);
            Controls.Add(ProductMaxCost);
            Controls.Add(ProductMinCost);
            Controls.Add(button1);
            Controls.Add(ProductMaxCount);
            Controls.Add(ShowAllSupliers);
            Controls.Add(ShowAllType);
            Controls.Add(ShowAll);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            Font = new Font("Palatino Linotype", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Store";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem productToolStripMenuItem1;
        private ToolStripMenuItem suplierToolStripMenuItem;
        private ToolStripMenuItem typeOfProductToolStripMenuItem;
        private ToolStripMenuItem productToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem productToolStripMenuItem2;
        private ToolStripMenuItem suplierToolStripMenuItem1;
        private ToolStripMenuItem typeOfProductToolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem productToolStripMenuItem3;
        private ToolStripMenuItem suplierToolStripMenuItem2;
        private ToolStripMenuItem typeOfProductToolStripMenuItem2;
        private DataGridView dataGridView1;
        private Button ShowAll;
        private Button ShowAllType;
        private Button ShowAllSupliers;
        private Button ProductMaxCount;
        private Button button1;
        private Button ProductMinCost;
        private Button ProductMaxCost;
        private Button ShowBySome;
        private Button ShowBySomeSuplier;
        private Button OldestProduct;
        private Button ShowAverage;
        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private ComboBox comboBox2;
    }
}
