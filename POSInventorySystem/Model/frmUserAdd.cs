using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using System.Collections;
using System.IO;
using System.Data.SqlClient;

namespace POSInventorySystem.Model
{
    public partial class frmUserAdd : Form
    {
        public frmUserAdd()
        {
            InitializeComponent();
        }

        public string filePath = " ";
        Byte[] imageByteArray;
        public int id = 0;
        private void btnUpload_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

               filePath = openFileDialog.FileName;
                guna2CirclePictureBox1.Image=new Bitmap(filePath);
            }
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            if (MainClass.Validation(this) == false)
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                guna2MessageDialog1.Show("Plz Remove");
                return;
            }
            else
            {
                string qry = "";
                if (id == 0)
                {
                    qry = "INSERT INTO [users] (uName, uUsername, uPass, uPhone, uImage) VALUES (@name, @username, @pass, @phone, @image)";
                }
                else
                {
                    qry = @"UPDATE [users] 
            SET uName = @name, 
                uUsername = @username, 
                uPass = @pass, 
                uPhone = @phone, 
                uImage = @image 
            WHERE userID = @id";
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

                
                Hashtable ht = new Hashtable
{
    { "@id", id },
    { "@name", txtName.Text },
    { "@username", txtUsername.Text },
    { "@pass", txtPassword.Text },
    { "@phone", txtPhone.Text },
    { "@image", imageByteArray }
};

                if (MainClass.SQL(qry, ht) > 0)
                {
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    guna2MessageDialog1.Show("Data Saved Successfully!");

                    
                    id = 0;
                    txtName.Clear();
                    txtPassword.Clear();
                    txtPhone.Clear();
                    txtUsername.Clear();
                    guna2CirclePictureBox1.Image = POSInventorySystem.Properties.Resources.icons8_user_100;
                    txtName.Focus();
                }

                else
                {
                    MessageBox.Show("Error: Data not saved. Check SQL Execution!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadImage()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open(); 

                    string qry = "SELECT uImage FROM users WHERE userID = @id";
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id); 

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt); 

                            if (dt.Rows.Count > 0 && dt.Rows[0]["uImage"] != DBNull.Value)
                            {
                                byte[] imageArray = (byte[])dt.Rows[0]["uImage"];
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
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUserAdd_Load(object sender, EventArgs e)
        {
            if (id > 0)
            {
                LoadImage();
            }
        }
    }
}
