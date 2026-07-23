using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POSInventorySystem.Model;

namespace POSInventorySystem.View
{
    public partial class frmSaleView : SimpleView
    {
        public frmSaleView()
        {
            InitializeComponent();
        }

        private void frmSaleView_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        public override void txtsearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            frmSaleAdd frmSaleAdd = new frmSaleAdd();
            frmSaleAdd.ShowDialog();
            LoadData();
        }
        private void LoadData()
        {
            ListBox lb = new ListBox();
            lb.Items.Add(dgvid);
            lb.Items.Add(dgvdate);
            lb.Items.Add(dgvcusid);
            lb.Items.Add(dgvCustomer);
            lb.Items.Add(dgvAmount);
            string qry = @"
SELECT dMainID, mdate, m.mSupCusID, c.cusName, SUM(d.amount) FROM tblMain m
INNER JOIN tblDetails d ON d.dMainID = m.MainID
INNER JOIN Customer c ON c.cusID = m.mSupCusID
WHERE m.mType = 'SAL' AND cusName like '%" +txtsearch.Text+ "%' "+" GROUP BY dMainID, mdate, m.mSupCusID, c.cusName";
          
            MainClass.LoadData(qry, guna2DataGridView1, lb);

        }



        private void frmUserView_Load_2(object sender, EventArgs e)
        {
            LoadData();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void guna2DataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvEdit")
            {
                frmSaleAdd fm = new frmSaleAdd();
                fm.id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                fm.cusID = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvcusid"].Value);

                fm.ShowDialog();
                LoadData();
                //fm.ShowDialog();
            }
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvDel")
            {
                int id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                string qry = "Delete from tblMain where MainID = " + id + "";
                string qry1 = "Delete from tblDetails where dMainID = " + id + "";
                Hashtable ht = new Hashtable();
                MainClass.SQL(qry, ht);
                if (MainClass.SQL(qry1, ht) > 0)
                {
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                    guna2MessageDialog1.Show("Data Deleted Successfully ");
                    LoadData();
                }
            }
        }
      

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
