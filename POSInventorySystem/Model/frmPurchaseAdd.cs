using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GLib;
using TheArtOfDevHtmlRenderer.Adapters.Entities;
using static DevExpress.Data.Helpers.ExpressiveSortInfo;

namespace POSInventorySystem.Model
{
    public partial class frmPurchaseAdd : Form
    {
        public frmPurchaseAdd()
        {
            InitializeComponent();
        }

        private void txtProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtProduct.SelectedIndex != -1)
            {
                GetDetails();
            }
        }
        private void GetDetails()
        {
            if (int.TryParse(txtProduct.SelectedValue?.ToString(), out int productId))
            {
                string qry = $"Select * from Product where proID = {productId}";

                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            txtCost.Text = dt.Rows[0]["pCost"].ToString();
                            Cal();
                        }

                    }
                }
            }
        }
        private void Cal()
        {
            double qty = 0;
            double cost = 0;
            double amount = 0;
            double.TryParse(txtQty.Text, out qty);
            double.TryParse(txtCost.Text, out cost);
            amount = qty * cost;
            txtAmount.Text = amount.ToString();
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            Cal();
        }
        public int id = 0;
        public int sid = 0;

        
        private void frmPurchaseAdd_Load(object sender, EventArgs e)
        {
           // txtProduct.SelectedIndexChanged -= new EventHandler(txtProduct_SelectedIndexChanged);
            string qry1 = "Select proID AS id, pName AS name from Product";
            string qry2 = "Select supID AS id, supName AS name from Supplier";

            MainClass.CBFill(qry1, txtProduct);
            MainClass.CBFill(qry2, txtsupplier);

            txtProduct.DisplayMember = "name";
            txtProduct.ValueMember = "id";

            txtsupplier.DisplayMember = "name";
            txtsupplier.ValueMember = "id";

            if (sid > 0)
            {
                txtsupplier.SelectedValue = sid;
                LoadProduct();
            }
           // txtProduct.SelectedIndexChanged -= new EventHandler(txtProduct_SelectedIndexChanged);
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string qry = "SELECT * FROM Product WHERE pBarcode = @Barcode";

                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    using (SqlCommand cmd = new SqlCommand(qry, con))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", txtBarcode.Text.Trim());

                        try
                        {
                            con.Open();
                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                txtProduct.SelectedValue = Convert.ToInt32(dt.Rows[0]["proID"]);
                                Cal();
                                txtBarcode.Text = "";
                            }
                            else
                            {
                                MessageBox.Show("Product not found for the given barcode.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtBarcode.Text = "";
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtBarcode.Text = "";
                        }
                    }
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            
            string pid = txtProduct.SelectedValue?.ToString();
            string pname = txtProduct.Text;
            string qty = txtQty.Text;
            string cost = txtCost.Text;
            string amount = txtAmount.Text;

            guna2DataGridView1.Rows.Add(0, 0, pid, pname, qty, cost, amount);

            
            using (SqlConnection con = new SqlConnection(MainClass.con_string))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string qry2 = @"
IF EXISTS (SELECT 1 FROM QTYRATE WHERE productID = @productID)
BEGIN
    UPDATE QTYRATE
    SET qty = ISNULL(qty, 0) + @qty
    WHERE productID = @productID
END
ELSE
BEGIN
    INSERT INTO QTYRATE (productname, qty, productID, dMainID)
    VALUES (@productname, @qty, @productID, @dMainID)
END";

                        using (SqlCommand cmd3 = new SqlCommand(qry2, con, transaction))
                        {
                            cmd3.Parameters.AddWithValue("@productname", pname);
                            cmd3.Parameters.AddWithValue("@qty", Convert.ToInt32(qty));
                            cmd3.Parameters.AddWithValue("@productID", pid);
                            cmd3.Parameters.AddWithValue("@dMainID", mainid);

                            cmd3.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        //MessageBox.Show("Product added and quantity updated successfully!");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }


        private void guna2DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int c = 0;
            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                c++;
                row.Cells[0].Value = c;
            }
        }
        public int mainid = 0;
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            //save

        
            if (!MainClass.Validation(this))
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                guna2MessageDialog1.Show("Please fill all fields.");
                return;
            }

            using (SqlConnection con = new SqlConnection(MainClass.con_string))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    string qry;
                    if (mainid == 0)
                    {
                        qry = @"INSERT INTO tblMain (mdate, mType, mSupCusID)
                        VALUES (@date, @type, @supID);
                        SELECT SCOPE_IDENTITY();";
                    }
                    else
                    {
                        qry = @"UPDATE tblMain 
                        SET mdate = @date, mType = @type, mSupCusID = @supID
                        WHERE mainID = @id;";
                    }

                    using (SqlCommand cmd1 = new SqlCommand(qry, con, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@id", mainid);
                        cmd1.Parameters.AddWithValue("@date", txtdate.Value.Date);
                        cmd1.Parameters.AddWithValue("@type", "PUR");
                        cmd1.Parameters.AddWithValue("@supID", Convert.ToInt32(txtsupplier.SelectedValue));

                        if (mainid == 0)
                        {
                            mainid = Convert.ToInt32(cmd1.ExecuteScalar());
                        }
                        else
                        {
                            cmd1.ExecuteNonQuery();
                        }
                    }

                    foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                    {
                        if (row.Cells["dgvproid"].Value == null) continue;

                        int did = Convert.ToInt32(row.Cells["dgvid"].Value ?? 0);
                        string qry1;

                        if (did == 0)
                        {
                            qry1 = @"INSERT INTO tblDetails (dMainID, productID, qty, price, amount, cost)
                             VALUES (@mID, @proID, @qty, @price, @amount, @cost)";
                        }
                        else
                        {
                            qry1 = @"UPDATE tblDetails 
                             SET dMainID = @mID, productID = @proID, qty = @qty, price = @price, amount = @amount, cost = @cost
                             WHERE detailsID = @id";
                        }

                        using (SqlCommand cmd2 = new SqlCommand(qry1, con, transaction))
                        {
                            cmd2.Parameters.AddWithValue("@id", did);
                            cmd2.Parameters.AddWithValue("@mID", mainid);
                            cmd2.Parameters.AddWithValue("@proID", Convert.ToInt32(row.Cells["dgvproid"].Value));
                            cmd2.Parameters.AddWithValue("@qty", Convert.ToInt32(row.Cells["dgvqty"].Value));
                            cmd2.Parameters.AddWithValue("@price", Convert.ToDouble(row.Cells["dgvCost"].Value));
                            cmd2.Parameters.AddWithValue("@amount", Convert.ToDouble(row.Cells["dgvAmount"].Value));
                            cmd2.Parameters.AddWithValue("@cost", Convert.ToDouble(row.Cells["dgvcost"].Value));

                            cmd2.ExecuteNonQuery();
                        }
                   



                        // Refresh DataGridView to show combined quantity
                        //    LoadDataGridView(); // Make sure this method fetches the latest data.
                        //






                    }

                    transaction.Commit();

                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    guna2MessageDialog1.Show("Data Saved Successfully!");

                    ClearForm();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearForm()
        {
            mainid = 0;
            sid = 0;
            txtQty.Clear();
            txtCost.Clear();
            txtAmount.Text = "0.00";
            txtPcs.Text = "";
            txtTotalCot.Text = "";
            txtProduct.SelectedIndex = -1;
        }

        




        private void LoadProduct()
        {
            string qry = "SELECT * FROM tblDetails INNER JOIN Product ON proID = productID WHERE dMainID = " + mainid;

            using (SqlConnection con = new SqlConnection(MainClass.con_string))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(qry, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow dr in dt.Rows)
                    {
                        string did = dr["detailsID"].ToString();
                        string pid = dr["productID"].ToString();
                        string pname = dr["pName"].ToString();
                        string qty = dr["qty"].ToString();
                        string cost = dr["price"].ToString();
                        string amount = dr["amount"].ToString();

                        guna2DataGridView1.Rows.Add(0, did, pid, pname, qty, cost, amount);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            // add qty
        }

        private void txtTotalCot_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int PCS=Convert.ToInt32(txtPcs.Text);
                int TotalCot= Convert.ToInt32(txtTotalCot.Text);
                int mul=PCS*TotalCot;
                txtQty.Text = " " + mul;
            }
            catch { }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
        
    

