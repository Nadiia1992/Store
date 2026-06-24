using ClassLibrary;
using ProductContext1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace Store
{
    public partial class Form4 : Form
    {
        private string mode;
        public Form4(string mode)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.mode = mode;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                if (mode == "Suplier")
                {
                    this.Text = "Додавання постачальника";
                    label1.Text = "Назва постачальника:";
                }
                else if (mode == "Type")
                {
                    this.Text = "Додавання типу товару";
                    label1.Text = "Назва типу товару:";
                }
            }
             catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть назву");
                return;
            }

            using (var db = new ProductContext())
            {
                if (mode == "Suplier")
                {
                    db.Supliers.Add(new Suplier { NameSup = textBox1.Text });


                    db.SaveChanges();
                    MessageBox.Show("Постачальника додано");
                }

                else if (mode == "Type")
                {
                    db.TypeOfProducts.Add(new TypeofProduct { TypeName = textBox1.Text });
                

                db.SaveChanges();
                MessageBox.Show("Тип товару додано");
            }
        }
        this.DialogResult = DialogResult.OK;
         }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
