using System;
using ClassLibrary;
using ProductContext1;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Store
{
    
    public partial class Form5 : Form
    {
        private Product product;
        private Supply supply;
        private bool addnew;
        public Form5(Product product, Supply supply, bool addnew)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            this.product = product;
            this.supply = supply;
            this.addnew = addnew;

            if (!addnew && product != null && supply != null)

                {
                    textBox2.Text = product.Name;
                    textBox1.Text = supply.Cost.ToString();
                    numericUpDown1.Value = supply.Quantity;
                    dateTimePicker1.Value = supply.DeliveryDate;
                
                this.Text = "Редагування товару";
            }
            else
            {
                this.Text = "Додавання товару";
            }
        }
        

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    var suplierList = db.Supliers.Select(s => new { s.Id, s.NameSup }).ToList();
                    comboBox1.DataSource = suplierList;
                    comboBox1.DisplayMember = "NameSup";
                    comboBox1.ValueMember = "Id";

                    var typeList = db.TypeOfProducts.Select(t => new { t.Id, t.TypeName }).ToList();
                    comboBox2.DataSource = typeList;
                    comboBox2.DisplayMember = "TypeName";
                    comboBox2.ValueMember = "Id";
                }
                if (!addnew && supply != null)
                {
                    comboBox1.SelectedValue = supply.SuplierId;
                    comboBox2.SelectedValue = supply.TypeOfProductId;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введіть назву товару");
                return;
            }
            

            using (var db = new ProductContext())
            {
                if (addnew)
                {
                    Product p = new Product { Name = textBox2.Text };
                    db.Products.Add(p);
                    db.SaveChanges();

                    Supply s = new Supply
                    {
                        ProductId = p.Id,
                        SuplierId = (int)comboBox1.SelectedValue,
                        TypeOfProductId = (int)comboBox2.SelectedValue,
                        Quantity = (int)numericUpDown1.Value,
                        Cost = double.Parse(textBox1.Text),
                        DeliveryDate = dateTimePicker1.Value

                    };
                    db.Supplies.Add(s);

                }

                else
                {
                    product.Name = textBox2.Text;
                    supply.Cost = double.Parse(textBox1.Text);
                    supply.Quantity = (int)numericUpDown1.Value;
                    supply.DeliveryDate = dateTimePicker1.Value;
                    supply.SuplierId = (int)comboBox1.SelectedValue;
                    supply.TypeOfProductId = (int)comboBox2.SelectedValue;
                }
                db.SaveChanges();
            }
            this.DialogResult = DialogResult.OK;
        }
     
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
