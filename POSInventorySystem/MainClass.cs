using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using System.IO;

namespace POSInventorySystem
{
    class MainClass
    {
        public static readonly string con_string = "Server=DESKTOP-ID26GS5;Database=POS;Integrated Security=True;";
        public  static SqlConnection con=new SqlConnection(con_string);
       
           
        public static bool IsValidUser(string user, string pass)
        {
            bool isValid = false;
            string qry = @"SELECT * FROM users WHERE uUsername = '"+user+"'and uPass= '"+pass+"' ";

            SqlCommand cmd = new SqlCommand(qry,con);  
            DataTable dt=new DataTable();
            SqlDataAdapter da=new SqlDataAdapter(cmd);
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                isValid = true;
                USER = dt.Rows[0]["uName"].ToString();
                Byte[] imageArray = (byte[])dt.Rows[0]["uImage"];
                byte[] imageByteArray = imageArray;
                IMG=Image.FromStream(new MemoryStream(imageByteArray)); 
            }

            
              
                
            
            return isValid;
        }

        public static void StopBuffering(Panel ctr, bool doubleBuffer)
        {
            try
            {

                typeof(Control).InvokeMember(
                    "DoubleBuffered",                            
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,  
                    null,                                        
                    ctr,                                         
                    new object[] { doubleBuffer }                
                );
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
     
        public static void LoadData(string qry, DataGridView gv, ListBox lb)
        {
            gv.CellFormatting += new DataGridViewCellFormattingEventHandler(gv_CellFormating);
            try
            {
                SqlConnection con = new SqlConnection(con_string);
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                for (int i = 0; i < lb.Items.Count; i++)
                {
                    string colName1 = ((DataGridViewColumn)lb.Items[i]).Name;
                    gv.Columns[colName1].DataPropertyName = dt.Columns[i].ToString();
                }

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                
            }
        }
        private static void gv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            Guna.UI2.WinForms.Guna2DataGridView gv = (Guna.UI2.WinForms.Guna2DataGridView)sender;
            int count = 0;
            foreach (DataGridViewRow row in gv.Rows)
            {

                count++;
                row.Cells[0].Value = count;



            }
        }
        public static string user;
        public static string USER
        {
            get { return user; }
            private set { user = value; }
        }
        public static Image img;

        public static Image IMG
        {
            get { return img; }
            private set { img = value; }
        }

        private static void  gv_CellFormating(object sender,DataGridViewCellFormattingEventArgs e)
        {
            Guna.UI2.WinForms.Guna2DataGridView gv = (Guna.UI2.WinForms.Guna2DataGridView)sender;
            int count = 0;

            foreach (DataGridViewRow row in gv.Rows)
            {
                count++;
                row.Cells[0].Value=count;

            }
           // return isva
        }
        public static void BlurBackground(Form Model)
        {
            Form Background=new Form();
            using (Model)
            {
                Background.StartPosition = FormStartPosition.Manual;
                Background.FormBorderStyle = FormBorderStyle.None; 
                Background.Opacity = 0.5d;
                Background.BackColor = Color.Black;
                Background.Size=MainScreen.Instance.Size;
                Background.Location=MainScreen.Instance.Location;
                Background.Show();
                Model.Owner = Background;   
                Model.ShowDialog(Background);
                Background.Dispose();   
            }
        }

        public static bool Validation(Form f)
        {
            bool isValid = true;  
            int count = 0;

            foreach (Control c in f.Controls)
            {
                
                if (c is Guna.UI2.WinForms.Guna2TextBox t && t.Tag != null && !string.IsNullOrWhiteSpace(t.Tag.ToString()))
                {
                    if (string.IsNullOrWhiteSpace(t.Text)) 
                    {
                        t.BorderColor = Color.Red;
                        t.FocusedState.BorderColor = Color.Red;
                        t.HoverState.BorderColor = Color.Red;
                        count++;
                    }
                    else
                    {
                        t.BorderColor = Color.FromArgb(213, 218, 223);
                        t.FocusedState.BorderColor = Color.FromArgb(95, 61, 204);
                        t.HoverState.BorderColor = Color.FromArgb(95, 61, 204);
                    }
                }
            }


            if (count > 0)
            {
                isValid = false;
            }
            else
            {
                isValid = true;
            }

            return isValid;
        }

        public static void CBFill(string qry, ComboBox cb)
        {
            SqlCommand cmd = new SqlCommand(qry, con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cb.DisplayMember = "name";
            cb.ValueMember = "id";
            cb.DataSource = dt;
            cb.SelectedIndex = -1;
        }

        public static int SQL(string query, Hashtable parameters)
        {
            int result = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(con_string))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (parameters != null)
                        {
                            foreach (DictionaryEntry param in parameters)
                            {
                                // Ensuring correct data type handling
                                if (param.Value is byte[])
                                    cmd.Parameters.Add(param.Key.ToString(), SqlDbType.VarBinary).Value = param.Value;
                                else
                                    cmd.Parameters.AddWithValue(param.Key.ToString(), param.Value);
                            }
                        }

                        con.Open();
                        result = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return result; 
        }


        public static DataTable GetDataTable(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(con_string))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            return dt;
        }

      
    }
}
