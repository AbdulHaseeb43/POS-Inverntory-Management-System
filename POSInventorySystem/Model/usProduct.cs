using System;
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

    public partial class usProduct : UserControl
    {
        public event EventHandler onSelect=null;
        public usProduct()
        {
            InitializeComponent();
        }

        private void txtpic_Click(object sender, EventArgs e)
        {
            onSelect?.Invoke(this,e);
        }

        public int id { get; set; }

        public string PCost { get; set; }

        public string PName
        {
            get { return lbProduct.Text; }
            set { lbProduct.Text = value; }
        }

        public string Price
        {
            get { return label2.Text; }
            set { label2.Text = value; }
        }

        public Image PImage
        {
            get { return txtpic.Image; }
            set { txtpic.Image = value; }
        }


    }
}
