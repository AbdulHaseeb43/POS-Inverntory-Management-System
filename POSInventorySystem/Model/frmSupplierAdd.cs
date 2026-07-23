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
using Guna.UI2.WinForms;

namespace POSInventorySystem.Model
{
    public partial class frmSupplierAdd : Form
    {
        public frmSupplierAdd()
        {
            InitializeComponent();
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
                qry = "INSERT INTO [Supplier] (supName,supPhone,supEmail) VALUES (@supname,@supphone,@supemail)";
                ht.Add("@supName", txtName.Text);
                ht.Add("@supPhone", txtPhone.Text);
                ht.Add("@supEmail", txtEmail.Text);
            }
            else
            {
                qry = @"UPDATE [Supplier] 
        SET supName = @supname,
            supPhone = @supphone,
            supEmail = @supemail
        WHERE supID = @id";

                ht.Add("@id", id);
                ht.Add("@supName", txtName.Text);
                ht.Add("@supPhone", txtPhone.Text);
                ht.Add("@supEmail", txtEmail.Text);
            }

            if (MainClass.SQL(qry, ht) > 0)
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                guna2MessageDialog1.Show("Data saved successfully!");


                id = 0;
                txtName.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                txtName.Focus();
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
    }
}
