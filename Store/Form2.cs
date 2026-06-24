using ClassLibrary;
using ProductContext1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Store
{
    public partial class Form2 : Form
    {
        private string mode;

        public Form2(string mode)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.mode = mode;
        }

        private void typeOfProductToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    if (mode == "Product")
                    {
                        comboBox1.DataSource = db.Products
                           .Select(t => t.Name)
                           .Distinct()
                           .ToList();
                    }

                    else if (mode == "Suplier")
                    {
                        comboBox1.DataSource = db.Supliers
                            .Select(b => b.NameSup)
                            .Distinct()
                            .ToList();
                    }

                    else if (mode == "Type")
                    {
                        comboBox1.DataSource = db.TypeOfProducts
                            .Select(b => b.TypeName)
                            .Distinct()
                            .ToList();
                    }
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

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            try
            {

                using (var db = new ProductContext())
                {
                    if (mode == "Product")
                    {
                        string prod = comboBox1.Text;
                        var product = db.Products.FirstOrDefault(p => p.Name == prod);
                        if (product != null)
                        {
                            var supplies = db.Supplies.Where(s => s.ProductId == product.Id);

                            db.Supplies.RemoveRange(supplies);
                            db.Products.Remove(product);
                            db.SaveChanges();

                            MessageBox.Show("Товар видалено!");
                        }
                    }

                    else if (mode == "Suplier")
                    {
                        string sup = comboBox1.Text;
                        var suplier = db.Supliers.FirstOrDefault(r => r.NameSup == sup);
                        if (suplier != null)
                        {
                            var supplies = db.Supplies.Where(s => s.SuplierId == suplier.Id);

                            db.Supplies.RemoveRange(supplies);
                            db.Supliers.Remove(suplier);
                            db.SaveChanges();

                            MessageBox.Show("Постачальника видалено!");
                        }
                    }

                    else if (mode == "Type")
                    {
                        string typ = comboBox1.Text;
                        var type = db.TypeOfProducts.FirstOrDefault(t => t.TypeName == typ);
                        if (type != null)
                        {
                            var supplies = db.Supplies.Where(s => s.TypeOfProductId == type.Id);

                            db.Supplies.RemoveRange(supplies);
                            db.TypeOfProducts.Remove(type);
                            db.SaveChanges();

                            MessageBox.Show("Тип товару видалено!");
                        }
                    }
                }


                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        }
    }
