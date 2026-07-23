using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using POSInventorySystem.Model;
using POSInventorySystem.PasswordReset;
using POSInventorySystem.View;

namespace POSInventorySystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2GradientTileButton1_Click(object sender, EventArgs e)
        {
            if (MainClass.IsValidUser(txtuser.Text, txtpass.Text) == true)
            {
                MainScreen ms = new MainScreen();
                this.Hide();
                ms.Show();
            }
            else
            {
              guna2MessageDialog1.Show("Your Username or Password Is Wrong ");
                txtpass.Text = " ";
                txtuser.Text = " ";
                txtuser.Focus();

            }
        
            //this.Close();
        }


        private void label5_Click(object sender, EventArgs e)
        {
            PassSet ps=new PassSet();   
            ps.ShowDialog();
        }

        private void txtuser_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
