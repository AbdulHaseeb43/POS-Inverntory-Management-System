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

namespace POSInventorySystem
{
    public partial class SimpleView : Sample
    {
        public SimpleView()
        {
            InitializeComponent();
        }

        public virtual void txtsearch_Click(object sender, EventArgs e)
        {

        }

        public virtual void btnAdd_Click(object sender, EventArgs e)
        {
            frmUserAdd frmUserAdd = new frmUserAdd();
            frmUserAdd.ShowDialog();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SimpleView_Load(object sender, EventArgs e)
        {

        }

        public virtual void txtsearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
