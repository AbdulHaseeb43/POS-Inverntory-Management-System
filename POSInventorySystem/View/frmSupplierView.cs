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
    public partial class frmSupplierView : SimpleView
    {
        public frmSupplierView()
        {
            InitializeComponent();
        }
        public override void txtsearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void frmSupplierView_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmSupplierAdd());
            LoadData();


        }
        private void LoadData()
        {
            ListBox lb = new ListBox();
            lb.Items.Add(dgvid);
            lb.Items.Add(dgvname);
             lb.Items.Add(dgvuserphone);
           // lb.Items.Add(dgvpass);
            lb.Items.Add(dgvemail);
            string qry = @"Select supID,supName,supPhone,supEmail from 
                            Supplier where supName like '%" + txtsearch.Text +
                            "%' order by supID  desc";
            MainClass.LoadData(qry, guna2DataGridView1, lb);

        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvEdit")
            {
                frmSupplierAdd fm = new frmSupplierAdd();
                fm.id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                fm.txtName.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvname"].Value);
                fm.txtPhone.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvuserphone"].Value);
                fm.txtEmail.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvemail"].Value);
                MainClass.BlurBackground(fm);
                LoadData();
            }

            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvDel")
            {
                int id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                string qry = "DELETE FROM Supplier WHERE supID = @id";

                Hashtable ht = new Hashtable();
                ht.Add("@id", id);

                if (MainClass.SQL(qry, ht) > 0)
                {
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                    guna2MessageDialog1.Show("Data Deleted Successfully.");
                    LoadData();
                }
                else
                {
                    guna2MessageDialog1.Show("Failed to delete data.");
                }
            }
        }
    }
}
