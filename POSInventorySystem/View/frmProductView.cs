using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POSInventorySystem.Model;

namespace POSInventorySystem.View
{
    public partial class frmProductView : SimpleView
    {
        public frmProductView()
        {
            InitializeComponent();
        }

        private void frmProductView_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        public override void txtsearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmProductAdd());
            LoadData();
        }
        private void LoadData()
        {
            ListBox lb = new ListBox();
            lb.Items.Add(dgvid);         
            lb.Items.Add(dgvname);       
            lb.Items.Add(dgvcatid);      
            lb.Items.Add(dgvCategory);   
            lb.Items.Add(dgvbarcode);    
            lb.Items.Add(dgvCost);       
            lb.Items.Add(dgvSale);       

            string qry = @"SELECT proID, pName, pCatID, catName, pBarcode, pCost, pPrice 
                   FROM Product 
                   INNER JOIN Category ON Product.pCatID = Category.catID
                    WHERE pName LIKE '%" + txtsearch.Text + @"%'
                   ORDER BY proID DESC";

            MainClass.LoadData(qry, guna2DataGridView1, lb);
        }




        private void frmUserView_Load_2(object sender, EventArgs e)
        {
            LoadData();
        }

     
        private void guna2DataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvEdit")
            {
                frmProductAdd fm = new frmProductAdd();
                fm.id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                fm.catId = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvcatid"].Value);
                fm.txtName.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvname"].Value);
                // fm.txtBarcode.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvusername"].Value);
                fm.txtBarcode.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvbarcode"].Value);
                fm.txtCost.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvCost"].Value);
                fm.txtSalesprice.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvSale"].Value);
               // fm.guna2CirclePictureBox1.Image =
                MainClass.BlurBackground(fm);
                LoadData();
                //fm.ShowDialog();
            }
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvDel")
            {
                int id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                string qry = "Delete from Product where proID = " + id + "";
                Hashtable ht = new Hashtable();
                if (MainClass.SQL(qry, ht) > 0)
                {
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                    guna2MessageDialog1.Show("Data Deleted Successfully ");
                    LoadData();
                }
            }
        }
    }
}
