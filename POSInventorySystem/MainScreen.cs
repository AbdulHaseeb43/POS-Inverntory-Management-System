using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POSInventorySystem.Model;
using POSInventorySystem.View;

namespace POSInventorySystem
{
    public partial class MainScreen : Sample
    {
        static MainScreen _obj;
        public static MainScreen Instance
        {
            get { if(_obj == null) { _obj = new MainScreen(); }return _obj; }
        }
        public MainScreen()
        {
            InitializeComponent();
        }

        private void MainScreen_Load(object sender, EventArgs e)
        {
            _obj = this;
           // btnUser.PerformClick();

            label1.Text = MainClass.user;
            guna2CirclePictureBox1.Image = MainClass.img;
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void AddControl(Form ub)
        {
            this.ControlPanel.Controls.Clear();
            ub.Dock = DockStyle.Fill;
            ub.TopLevel = false;
            ControlPanel.Controls.Add(ub);
            ub.Show();

        }
        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            AddControl(new frmUserView());
        }

        private void guna2GradientTileButton2_Click(object sender, EventArgs e)
        {
            AddControl(new frmCategoryView());
        }

        private void guna2GradientTileButton7_Click(object sender, EventArgs e)
        {
            AddControl(new frmSupplierView());  
        }

        private void guna2Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientTileButton5_Click(object sender, EventArgs e)
        {
            AddControl(new frmCustomerView());
        }

        private void guna2GradientTileButton4_Click(object sender, EventArgs e)
        {
            AddControl(new frmProductView());
        }

        private void guna2GradientTileButton3_Click(object sender, EventArgs e)
        {
            AddControl(new frmPurchaseView());  
        }

        private void guna2GradientTileButton6_Click(object sender, EventArgs e)
        {
            AddControl(new frmSaleView());
        }

        private void guna2GradientTileButton8_Click(object sender, EventArgs e)
        {
            AddControl(new TotalQty());
        }

        private void guna2GradientTileButton1_Click(object sender, EventArgs e)
        {
            AddControl(new frmHomeReport());
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientTileButton9_Click(object sender, EventArgs e)
        {
            frmSaleAdd a=new frmSaleAdd();
            a.Show();
        }

        private void ControlPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
