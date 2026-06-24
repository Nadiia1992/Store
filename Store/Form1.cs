using ClassLibrary;
using Microsoft.EntityFrameworkCore;
using ProductContext1;
using System.Data;
using System.Runtime.Intrinsics.X86;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Store
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
           
            DataTable table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Назва товару", typeof(string));
            table.Columns.Add("Кількість товару", typeof(int));
            table.Columns.Add("Тип товару", typeof(string));
            table.Columns.Add("Постачальник товару", typeof(string));
            table.Columns.Add("Собівартість", typeof(double));
            table.Columns.Add("Дата поставки", typeof(DateTime));

            using (var db = new ProductContext())
            {
                var supplies = db.Supplies
                    .Include(s => s.Product)
                    .Include(s => s.TypeOfProduct)
                    .Include(s => s.Suplier)
                    .ToList();

                foreach (var s in supplies)
                {
                    table.Rows.Add(
                        s.Id,
                        s.Product.Name,
                        s.Quantity,
                        s.TypeOfProduct.TypeName,
                        s.Suplier.NameSup,
                        s.Cost,
                        s.DeliveryDate
                        );
                }
                comboBox1.DataSource = db.TypeOfProducts
                .Select(t => t.TypeName)
                .Distinct()
                .ToList();

                comboBox2.DataSource = db.Supliers
                .Select(r => r.NameSup)
                .Distinct()
                .ToList();
            }
            dataGridView1.DataSource = table;


        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripDropDownButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void productToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                Form5 frm = new Form5(null, null, true);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void suplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Form4 f = new Form4("Suplier");
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)

        {
            try
            {
                using (var db = new ProductContext())
                {
                    var query = db.Supplies
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Suplier.NameSup,
                            s.Quantity,
                            s.Cost,
                            s.DeliveryDate
                        })
                        .ToList();

                    dataGridView1.DataSource = query;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    var query = db.Supliers
                        .Select(t => new
                        {
                            t.NameSup
                        })
                        .Distinct()
                        .ToList();

                    dataGridView1.DataSource = query;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    var query = db.TypeOfProducts
                        .Select(t => new
                        {
                            t.TypeName
                        })
                        .Distinct()
                        .ToList();

                    dataGridView1.DataSource = query;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductMaxCount_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    dataGridView1.DataSource = db.Supplies
                        .OrderByDescending(s => s.Quantity)
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Suplier.NameSup,
                            s.Quantity

                        })
                        .Take(1)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    dataGridView1.DataSource = db.Supplies
                        .OrderBy(s => s.Quantity)
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Suplier.NameSup,
                            s.Quantity

                        })
                        .Take(1)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductMinCost_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    dataGridView1.DataSource = db.Supplies
                        .OrderBy(s => s.Cost)
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Suplier.NameSup,
                            s.Cost

                        })
                        .Take(1)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowBySomeSuplier_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(comboBox2.Text))
                {
                    MessageBox.Show("Виберіть постачальника!");
                    return;
                }

                using (var db = new ProductContext())
                {
                    string suplier = comboBox2.Text;

                    var query = db.Supplies
                        .Where(s => s.Suplier.NameSup == suplier)
                        .Select(s => new
                        {
                            s.Id,
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Quantity,
                            s.Cost,
                            s.Suplier.NameSup,
                            s.DeliveryDate
                        })
                        .ToList();

                    dataGridView1.DataSource = query;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void OldestProduct_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    dataGridView1.DataSource = db.Supplies
                        .OrderBy(s => s.DeliveryDate)
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Suplier.NameSup,
                            s.DeliveryDate

                        })
                        .Take(1)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void typeOfProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Form4 f = new Form4("Type");
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProductMaxCost_Click(object sender, EventArgs e)
        {
            try {
                using (var db = new ProductContext())
                {
                    dataGridView1.DataSource = db.Supplies
                        .OrderByDescending(s => s.Cost)
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Suplier.NameSup,
                            s.Cost

                        })
                        .Take(1)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowAverage_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    var query = db.Supplies
                        .GroupBy(s => s.TypeOfProduct.TypeName)
                        .Select(t => new
                        {
                            TypeName = t.Key,
                            AvgQuantity = t.Average(s => s.Quantity)
                        })

                        .ToList();

                    dataGridView1.DataSource = query;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ShowBySome_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(comboBox1.Text))
                {
                    MessageBox.Show("Выберите категорию!");
                    return;
                }

                using (var db = new ProductContext())
                {
                    string category = comboBox1.Text;

                    var query = db.Supplies
                        .Where(s => s.TypeOfProduct.TypeName == category)
                        .Select(s => new
                        {
                            s.Product.Name,
                            s.TypeOfProduct.TypeName,
                            s.Quantity,
                            s.Cost,
                            s.Suplier.NameSup,
                            s.DeliveryDate
                        })
                        .ToList();

                    dataGridView1.DataSource = query;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void productToolStripMenuItem1_TextChanged(object sender, EventArgs e)
        {

        }

        private void productToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            try
            {
                Form2 frm = new Form2("Product");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void suplierToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                Form2 frm = new Form2("Suplier");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void typeOfProductToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            
            Form2 frm = new Form2("Type");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void suplierToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form f = new Form3("Suplier");

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void typeOfProductToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form f = new Form3("Type");

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void productToolStripMenuItem2_Click(object sender, EventArgs e)
        {
     
            Form6 f = new Form6();
            if (f.ShowDialog() == DialogResult.OK)
            {
                int productId = f.ProductId;

                using (var db = new ProductContext())
                {
                    var product = db.Products.FirstOrDefault(p => p.Id == productId);
                    var supply = db.Supplies.FirstOrDefault(s => s.ProductId == productId);

                    Form5 frm = new Form5(product, supply, false);

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            db.SaveChanges();

                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }
        }
    }
}

