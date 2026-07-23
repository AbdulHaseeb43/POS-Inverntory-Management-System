using System;
using System.Collections;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace POSInventorySystem.Model
{
    public partial class frmCategoryAdd : Form
    {
        public frmCategoryAdd()
        {
            InitializeComponent();
                guna2MessageDialog1 = new Guna.UI2.WinForms.Guna2MessageDialog();

        }

        private void frmCategoryAdd_Load(object sender, EventArgs e)
        {

        }

        public int id = 0;

      

       


        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // save btn
            //add
            if (MainClass.Validation(this) == false)
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                guna2MessageDialog1.Show("Please fill all required fields.");
                return;
            }

            string qry = "";
            Hashtable ht = new Hashtable();

            if (id == 0)
            {
                qry = "INSERT INTO [Category] (catName) VALUES (@catname)";
                ht.Add("@catname", txtCatname.Text);
            }
            else
            {
                qry = @"UPDATE [Category] 
                        SET catName = @catname
                        WHERE catID = @id";
                ht.Add("@id", id);
                ht.Add("@catname", txtCatname.Text);
            }

            if (MainClass.SQL(qry, ht) > 0)
            {
                guna2MessageDialog2.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog2.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                guna2MessageDialog2.Show("Data saved successfully!");


                id = 0;
                txtCatname.Clear();
                txtCatname.Focus();
            }
            else
            {
                MessageBox.Show("Error: Data not saved. Check SQL Execution!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCategoryAdd_Load_1(object sender, EventArgs e)
        {

        }
    }
}
