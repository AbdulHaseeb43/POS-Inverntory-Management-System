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

namespace POSInventorySystem.Model
{
    public partial class frmCustomerAdd : Form
    {
        public frmCustomerAdd()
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
                qry = "INSERT INTO [Customer] (cusName,cusPhone,cusEmail) VALUES (@cusname,@cusphone,@cusemail)";
                ht.Add("@cusName", txtName.Text);
                ht.Add("@cusPhone", txtPhone.Text);
                ht.Add("@cusEmail", txtEmail.Text);
            }
            else
            {
                qry = @"UPDATE [Customer] 
        SET cusName = @cusname,
            cusPhone = @cusphone,
            cusEmail = @cusemail
        WHERE cusID = @id";

                ht.Add("@id", id);
                ht.Add("@cusName", txtName.Text);
                ht.Add("@cusPhone", txtPhone.Text);
                ht.Add("@cusEmail", txtEmail.Text);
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
