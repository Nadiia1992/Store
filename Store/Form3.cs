using ProductContext1;
using System;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using ClassLibrary;

namespace Store
{
    public partial class Form3 : Form
    {
        private string mode;

        public Form3(string mode)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.mode = mode;

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ProductContext())
                {
                    if (mode == "Suplier")
                    {
                        comboBox1.DataSource = db.Supliers.ToList();
                        comboBox1.DisplayMember = "NameSup";
                        comboBox1.ValueMember = "Id";
                    }

                    else if (mode == "Type")
                    {
                        comboBox1.DataSource = db.TypeOfProducts.ToList();
                        comboBox1.DisplayMember = "TypeName";
                        comboBox1.ValueMember = "Id";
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
            textBox1.Text = comboBox1.Text;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    MessageBox.Show("Введіть нову назву");
                    return;
                }
                using (var db = new ProductContext())
                {
                    if (mode == "Suplier")
                    {
                        int id = (int)comboBox1.SelectedValue;

                        var supplier = db.Supliers.FirstOrDefault(s => s.Id == id);

                        if (supplier != null)
                        {
                            supplier.NameSup = textBox1.Text;
                            db.SaveChanges();

                            MessageBox.Show("Постачальника змінено");
                        }
                    }

                    else if (mode == "Type")
                    {
                        int id = (int)comboBox1.SelectedValue;

                        var type = db.TypeOfProducts.FirstOrDefault(t => t.Id == id);

                        if (type != null)
                        {
                            type.TypeName = textBox1.Text;
                            db.SaveChanges();

                            MessageBox.Show("Тип товару змінено");
                        }
                    }
                    this.DialogResult = DialogResult.OK;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
