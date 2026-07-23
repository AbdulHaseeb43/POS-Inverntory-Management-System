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
    public partial class frmCustomerView : SimpleView
    {
        public frmCustomerView()
        {
            InitializeComponent();
        }
        public override void txtsearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }
        private void frmCustomerView_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmCustomerAdd());
            LoadData();

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadData()
        {
            ListBox lb = new ListBox();
            lb.Items.Add(dgvid);      
            lb.Items.Add(dgvname);    
            lb.Items.Add(dgvphone);   
            lb.Items.Add(dgvemail);
            string qry = @"Select cusID,cusName,cusPhone,cusEmail from 
                            Customer where cusName like '%" + txtsearch.Text +
                           "%' order by cusID  desc";
            MainClass.LoadData(qry, guna2DataGridView1, lb);

        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvEdit")
            {
                frmCustomerAdd fm = new frmCustomerAdd();
                fm.id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                fm.txtName.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvname"].Value);
                fm.txtEmail.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvemail"].Value);
                fm.txtPhone.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvphone"].Value);
               // fm.txtEmail.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvpass"].Value);
                MainClass.BlurBackground(fm);
                LoadData();
                //fm.ShowDialog();
            }
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvDel")
            {
                int id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                string qry = "Delete from Customer where cusID = " + id + "";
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
