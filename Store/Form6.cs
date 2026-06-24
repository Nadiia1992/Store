using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using ProductContext1;
using System.Text;
using System.Windows.Forms;

namespace Store
{
    public partial class Form6 : Form
    {

        public Form6()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        public int ProductId
        {
            get
            {
                return (int)comboBox1.SelectedValue;
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            using (var db = new ProductContext())
            {
                comboBox1.DataSource = db.Supplies.
                    Select(s => s.Product).ToList();
                comboBox1.DisplayMember = "Name";
                comboBox1.ValueMember = "Id";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
