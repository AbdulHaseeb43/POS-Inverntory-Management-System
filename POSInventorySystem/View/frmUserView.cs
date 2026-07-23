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
//using POSInventorySystem.Resources;

namespace POSInventorySystem.View
{
    public partial class frmUserView : SimpleView
    {
        public frmUserView()
        {
            InitializeComponent();
          

            // guna2DataGridView1.Visible = true;
        }

        private void frmUserView_Load(object sender, EventArgs e)
        {
            

        }
        public override void txtsearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void  btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmUserAdd());
            LoadData();
        }
        private void LoadData()
        {
            ListBox lb=new ListBox();
            lb.Items.Add(dgvid);
            lb.Items.Add(dgvname);
            lb.Items.Add(dgvusername);
            lb.Items.Add(dgvpass);
            lb.Items.Add(dgvphon);
            string qry = @"Select userID,uName,uUsername,uPass,uPhone from 
                            users where uName like '%"+txtsearch.Text +
                            "%' order by userID  desc";
            MainClass.LoadData(qry,guna2DataGridView1,lb);

        }

       

        private void frmUserView_Load_2(object sender, EventArgs e)
        {
            LoadData();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvEdit")
            {
                frmUserAdd fm= new frmUserAdd();
                fm.id=Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                fm.txtName.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvname"].Value);
                fm.txtUsername.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvusername"].Value);
                fm.txtPhone.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvphon"].Value);
                fm.txtPassword.Text = Convert.ToString(guna2DataGridView1.CurrentRow.Cells["dgvpass"].Value);
                MainClass.BlurBackground(fm);
                LoadData();
                //fm.ShowDialog();
            }
            if(guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvDel")
            {
                int id = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["dgvid"].Value);
                string qry = "Delete from users where userID = " + id + "";
                Hashtable ht = new Hashtable();
                if (MainClass.SQL(qry, ht)>0) {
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
