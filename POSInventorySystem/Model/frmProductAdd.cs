using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace POSInventorySystem.Model
{
    public partial class frmProductAdd : Form
    {
        public frmProductAdd()
        {
            InitializeComponent();
        }

        public int id = 0; 
        public int catId = 0; 

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            if (!MainClass.Validation(this))
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                guna2MessageDialog1.Show("Please fill all fields.");
                return;
            }

            byte[] imageByteArray = null;
            if (guna2CirclePictureBox1.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    guna2CirclePictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    imageByteArray = ms.ToArray();
                }
            }
            else
            {
                MessageBox.Show("No image selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string qry;
            Hashtable ht = new Hashtable
            {
                { "@name", txtName.Text },
                { "@catID", cbCategory.SelectedValue },
                { "@barcode", txtBarcode.Text },
                { "@cost", Convert.ToDecimal(txtCost.Text) },
                { "@saleprice", Convert.ToDecimal(txtSalesprice.Text) },
                { "@image", imageByteArray }
            };

            if (id == 0) 
            {
                qry = @"INSERT INTO Product (pName, pCatID, pBarcode, pCost, pPrice, pImage) 
                        VALUES (@name, @catID, @barcode, @cost, @saleprice, @image)";
            }
            else 
            {
                qry = @"UPDATE Product 
                        SET pName = @name, 
                            pCatID = @catID, 
                            pBarcode = @barcode, 
                            pCost = @cost, 
                            pPrice = @saleprice, 
                            pImage = @image 
                        WHERE proID = @id";
                ht.Add("@id", id);
            }


            if (MainClass.SQL(qry, ht) > 0)
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                guna2MessageDialog1.Show("Data Saved Successfully!");

                ClearFields();
            }
            else
            {
                MessageBox.Show("Error: Data not saved. Check SQL Execution!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadImage()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();

                    string qry = "SELECT pImage FROM Product WHERE proID = @id";
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0 && dt.Rows[0]["pImage"] != DBNull.Value)
                            {
                                byte[] imageArray = (byte[])dt.Rows[0]["pImage"];
                                guna2CirclePictureBox1.Image = Image.FromStream(new MemoryStream(imageArray));
                            }
                            else
                            {
                                guna2CirclePictureBox1.Image = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmProductAdd_Load(object sender, EventArgs e)
        {
            string qry = "SELECT catID 'id', catName 'name' FROM Category";
            MainClass.CBFill(qry, cbCategory);

            if (id > 0)
            {
                cbCategory.SelectedValue = catId;
              LoadImage();
            }
        }

        private void ClearFields()
        {
            id = 0;
           // catId = 0;
            txtName.Clear();
            txtSalesprice.Clear();
            txtCost.Clear();
            txtBarcode.Clear();
            guna2CirclePictureBox1.Image = POSInventorySystem.Properties.Resources.icons8_user_100;
            txtName.Focus();
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public string filePath = " ";
        Byte[] imageByteArray;
        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

                filePath = openFileDialog.FileName;
                guna2CirclePictureBox1.Image = new Bitmap(filePath);
            }
        }
    }
}
