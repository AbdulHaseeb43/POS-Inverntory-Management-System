using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GLib;


namespace POSInventorySystem.Model
{
    public partial class frmSaleAdd : Sample
    {

        public frmSaleAdd()
        {
            InitializeComponent();
            //this.AutoSize = true;
            //this.AutoSizeMode = AutoSizeMode.GrowAndShrink;

        }
        public int id = 0;
        public int cusID = 0;
        public int total;
        public double tot;

        private void frmSaleAdd_Load(object sender, EventArgs e)
        {
            string qry = "Select cusID 'id' , cusName 'name' from Customer";
            MainClass.CBFill(qry, cust);
            if (cusID > 0)
            {
                cust.SelectedValue = cusID;
                LoadForEdit();
                TOTALBILL();
               // ClearForm();    

            }
            LoadProductsFromDatabase();
        }
        public void AddItems(string id, string name, string price, Image pimage, string cost)
        {
            var w = new usProduct()
            {
                PName = name,
                Price = price,
                PImage = pimage,
                PCost = cost,
                id = Convert.ToInt32(id)
            };

            flowLayoutPanel1.Controls.Add(w);

            w.onSelect += (ss, ee) =>
            {
                var wdg = (usProduct)ss;
                foreach (DataGridViewRow item in guna2DataGridView1.Rows)
                {
                    if (Convert.ToInt32(item.Cells["dgvproid"].Value) == wdg.id)
                    {
                        item.Cells["dgvqty"].Value = int.Parse(item.Cells["dgvqty"].Value.ToString()) + 1;
                        item.Cells["dgvAmount"].Value = int.Parse(item.Cells["dgvqty"].Value.ToString())
                                                        * int.Parse(item.Cells["dgvPrice"].Value.ToString());
                        TOTALBILL();
                        return;
                    }
                }

                
                guna2DataGridView1.Rows.Add(new object[]
                {
            0, wdg.id, wdg.PName, 1, wdg.Price, wdg.Price, wdg.PCost
                });
                TOTALBILL();
            };
            //TOTALBILL();

        }
        public void TOTALBILL()
        {
            tot = 0;
            label6.Text = "";
            foreach (DataGridViewRow item in guna2DataGridView1.Rows)
            {
                tot += double.Parse(item.Cells["dgvAmount"].Value.ToString());
            
            }
            label6.Text = tot.ToString("N2");
            total = (int)tot;
            // MessageBox.Show(" " + label6.Text);
        }
        private void LoadProductsFromDatabase()
        {
            string qry = "Select * From Product";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Byte[] imageArray = (byte[])row["PImage"];
                    byte[] imageByteArray = imageArray;
                    AddItems(row["proID"].ToString(), row["pName"].ToString(), row["pPrice"].ToString(),
    Image.FromStream(new MemoryStream(imageArray)), row["pCost"].ToString());

                }
            }
        }
        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            guna2DataGridView1.Rows.Clear();
            txtdate.Value = System.DateTime.Now;
            cust.SelectedIndex = 0;
            cust.SelectedIndex = -1;
            label6.Text = "0.00";
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            foreach (var item in flowLayoutPanel1.Controls)
            {
                var pro = (usProduct)item;
                pro.Visible = pro.PName.ToLower().Contains(txtsearch.Text.Trim().ToLower());
            }
        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string qry = "Select * from Product where pBarcode like '" + txtbarcode.Text + "'";
                SqlCommand cmd = new SqlCommand(qry, MainClass.con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    foreach (DataGridViewRow item in guna2DataGridView1.Rows)
                    {
                        if (Convert.ToInt32(item.Cells["dgvproid"].Value) == int.Parse(row["proID"].ToString()))
                        {
                            item.Cells["dgvqty"].Value = int.Parse(item.Cells["dgvqty"].Value.ToString()) + 1;
                            item.Cells["dgvAmount"].Value = int.Parse(item.Cells["dgvqty"].Value.ToString()) *
                                int.Parse(item.Cells["dgvPrice"].Value.ToString());
                            TOTALBILL();
                            txtbarcode.Text = "";
                            return;
                        }
                    }

                    guna2DataGridView1.Rows.Add(new object[] {
        0,
        row["proID"].ToString(),
        row["pName"].ToString(),
        1,
        row["pPrice"].ToString(),
        row["pPrice"].ToString(),
        row["pCost"].ToString()
    });
                }


            }
            }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!MainClass.Validation(this))
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                guna2MessageDialog1.Show("Validation failed!");
                return;
            }

            using (SqlConnection con = new SqlConnection(MainClass.con_string))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    
                    string qryMain;
                    if (id == 0)
                    {
                        qryMain = @"INSERT INTO tblMain (mdate, mType, mSupCusID)
                            VALUES (@date, @type, @supID);
                            SELECT SCOPE_IDENTITY();";
                    }
                    else
                    {
                        qryMain = @"UPDATE tblMain 
                            SET mdate = @date, mType = @type, mSupCusID = @supID
                            WHERE MainID = @id;";
                    }

                    using (SqlCommand cmdMain = new SqlCommand(qryMain, con, transaction))
                    {
                        cmdMain.Parameters.AddWithValue("@id", id);
                        cmdMain.Parameters.AddWithValue("@date", txtdate.Value.Date);
                        cmdMain.Parameters.AddWithValue("@type", "SAL");
                        cmdMain.Parameters.AddWithValue("@supID", Convert.ToInt32(cust.SelectedValue));

                        if (id == 0)
                        {
                            id = Convert.ToInt32(cmdMain.ExecuteScalar());  // Get new ID
                        }
                        else
                        {
                            cmdMain.ExecuteNonQuery();
                        }
                    }

                    
                    string customer = cust.Text;
                    decimal totalAmount = guna2DataGridView1.Rows.Cast<DataGridViewRow>()
                        .Sum(row => Convert.ToDecimal(row.Cells["dgvAmount"].Value ?? 0));
                    string pid = string.Join(", ", guna2DataGridView1.Rows.Cast<DataGridViewRow>()
      .Where(row => row.Cells["dgvproid"].Value != null)
      .Select(row => row.Cells["dgvproid"].Value.ToString()));


                    string salesQuery = @"INSERT INTO Sales (customer, salAmount, saldate,productid)
                                  VALUES (@customer, @salAmount, @saldate, @productid)";

                    using (SqlCommand cmdSales = new SqlCommand(salesQuery, con, transaction))
                    {
                        cmdSales.Parameters.AddWithValue("@customer", customer);
                        cmdSales.Parameters.AddWithValue("@salAmount", totalAmount);
                        cmdSales.Parameters.AddWithValue("@saldate", txtdate.Value.Date);
                        cmdSales.Parameters.AddWithValue("@productid", pid);
                        cmdSales.ExecuteNonQuery();
                    }

            
                    foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                    {
                        if (row.Cells["dgvproid"].Value == null) continue;

                        int did = Convert.ToInt32(row.Cells["dgvid"].Value ?? 0);
                        string qryDetails;

                        if (did == 0)
                        {
                            qryDetails = @"INSERT INTO tblDetails (dMainID, productID, qty, price, amount, cost)
                                   VALUES (@mID, @proID, @qty, @price, @amount, @cost)";
                        }
                        else
                        {
                            qryDetails = @"UPDATE tblDetails
                                   SET dMainID = @mID, productID = @proID, qty = @qty, price = @price, 
                                       amount = @amount, cost = @cost
                                   WHERE detailsID = @id";
                        }

                        using (SqlCommand cmdDetails = new SqlCommand(qryDetails, con, transaction))
                        {
                            cmdDetails.Parameters.AddWithValue("@id", did);
                            cmdDetails.Parameters.AddWithValue("@mID", id);
                            cmdDetails.Parameters.AddWithValue("@proID", Convert.ToInt32(row.Cells["dgvproid"].Value));
                            cmdDetails.Parameters.AddWithValue("@qty", Convert.ToInt32(row.Cells["dgvqty"].Value));
                            cmdDetails.Parameters.AddWithValue("@price", Convert.ToDouble(row.Cells["dgvPrice"].Value));
                            cmdDetails.Parameters.AddWithValue("@amount", Convert.ToDouble(row.Cells["dgvAmount"].Value));
                            cmdDetails.Parameters.AddWithValue("@cost", Convert.ToDouble(row.Cells["dgvcost"].Value));

                            cmdDetails.ExecuteNonQuery();
                        }
                    }
                    SubQty();
                    
                    transaction.Commit();

                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    guna2MessageDialog1.Show("Data saved successfully!");

                    btnPrintLabel_Click(sender, e);
                    ClearForm();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool SubQty()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                    {
                        if (row.Cells["dgvproid"].Value == null || row.Cells["dgvqty"].Value == null)
                        {
                            MessageBox.Show("Error: Invalid product ID or quantity. Please select valid values.",
                                            "Stock Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            transaction.Rollback();
                            return false;
                        }
                        int productId = Convert.ToInt32(row.Cells["dgvproid"].Value);
                        int qty = Convert.ToInt32(row.Cells["dgvqty"].Value);

                        if (productId <= 0 || qty <= 0)
                        {
                            MessageBox.Show($"Error: Invalid product ID {productId} or quantity {qty}.",
                                            "Stock Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            transaction.Rollback();
                            return false;
                        }

                        string checkStockQuery = @"
SELECT ISNULL(SUM(CAST(qty AS INT)), 0), MAX(productname)
FROM QTYRATE
WHERE productID = @productID";

                        using (SqlCommand checkStockCmd = new SqlCommand(checkStockQuery, con, transaction))
                        {
                            checkStockCmd.Parameters.AddWithValue("@productID", productId);

                            using (SqlDataReader reader = checkStockCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int availableStock = reader.GetInt32(0);
                                    string productName = reader.IsDBNull(1) ? "Unknown Product" : reader.GetString(1);

                                    if (availableStock < qty)
                                    {
                                        guna2MessageDialog1.Show($"Error: Insufficient stock for '{productName}' (Product ID: {productId}). Available: {availableStock}, Required: {qty}.");

                                     
                                        guna2DataGridView1.Rows.Remove(row);

                                        transaction.Rollback();
                                        return false;
                                    }
                                }
                            }
                        }



                        string updateQuery = @"
                WITH StockCTE AS (
                    SELECT qtyID, qty
                    FROM QTYRATE
                    WHERE productID = @productID
                )
                UPDATE StockCTE
                SET qty = 
                    CASE 
                        WHEN StockCTE.qty >= @qty THEN StockCTE.qty - @qty
                        ELSE 0
                    END
                FROM StockCTE
                JOIN QTYRATE AS Q ON StockCTE.qtyID = Q.qtyID
                WHERE Q.productID = @productID;
                ";

                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction))
                        {
                            updateCmd.Parameters.AddWithValue("@productID", productId);
                            updateCmd.Parameters.AddWithValue("@qty", qty);

                            int rowsAffected = updateCmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                guna2MessageDialog1.Show($"Error: Unable to update stock for Product ID {productId}.");
                                transaction.Rollback();
                                return false;
                            }
                        }
                    }

                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }




        private void btnPrintLabel_Click(object sender, EventArgs e)
        {
            /*try { 

            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            // Directly print without preview or save dialog
            printDocument.Print();
        }
    catch (Exception ex)
    {
        MessageBox.Show($"Error while printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }*/

           
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDocument
            };

            previewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                Font headerFont = new Font("Arial", 18, FontStyle.Bold);
                Font subHeaderFont = new Font("Arial", 14, FontStyle.Bold);
                Font regularFont = new Font("Arial", 12);
                Font boldFont = new Font("Arial", 12, FontStyle.Bold);
                int yPos = 20;
                int leftMargin = 10;

                
                g.DrawString("AA AH AR Shopping Mall", headerFont, Brushes.Black, new PointF(leftMargin + 70, yPos));
                yPos += 30;
                g.DrawString("Abbottabad", regularFont, Brushes.Black, new PointF(leftMargin + 40, yPos));
                yPos += 20;
                g.DrawString("Ph: 0332822889", regularFont, Brushes.Black, new PointF(leftMargin + 100, yPos));
                yPos += 30;

                
                g.DrawString("Sales Receipt", subHeaderFont, Brushes.Black, new PointF(leftMargin + 110, yPos));
                yPos += 30;
                g.DrawString($"Date: {System.DateTime.Now:dd MMM yyyy}    Time: {System.DateTime.Now:hh:mm tt}", regularFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 20;
                g.DrawString($"  Shift: MOR", regularFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 30;

                
                string customerName = cust.Text;
                g.DrawString($"Cashier: {customerName}", regularFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 30;

                
                g.DrawString("Description                     Qty      Price      Amount", boldFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 20;
                g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + 400, yPos); 
                yPos += 10;

                
                foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                {
                    if (row.Cells["dgvproduct"].Value == null) continue;

                    string productName = row.Cells["dgvproduct"].FormattedValue.ToString();
                    string qty = row.Cells["dgvqty"].FormattedValue.ToString();
                    string price = row.Cells["dgvPrice"].FormattedValue.ToString();
                    string amount = row.Cells["dgvAmount"].FormattedValue.ToString();

                    
                    g.DrawString(productName.PadRight(18), regularFont, Brushes.Black, new PointF(leftMargin, yPos));
                    g.DrawString(qty.PadRight(5), regularFont, Brushes.Black, new PointF(leftMargin + 190, yPos));
                    g.DrawString(price.PadRight(7), regularFont, Brushes.Black, new PointF(leftMargin + 240, yPos));
                    g.DrawString(amount, regularFont, Brushes.Black, new PointF(leftMargin + 310, yPos));
                    yPos += 20;
                }

                
                yPos += 10;
                g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + 400, yPos);
                yPos += 10;

                g.DrawString($"Sub Total: ₨ {total:0.00}", boldFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 20;
                g.DrawString("POS Service Fee: ₨ 1.00", boldFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 20;
                g.DrawString($"Grand Total: ₨ {(total + 1.00):0.00}", boldFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 20;
                g.DrawString($"Payment: ₨ {txtrev.Text}", boldFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 20;
                g.DrawString($"Change: ₨ {txtchange.Text}", boldFont, Brushes.Black, new PointF(leftMargin, yPos));
                yPos += 30;



                g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + 400, yPos);
                yPos += 20;
                g.DrawString("THANK YOU FOR YOUR KIND VISIT!", regularFont, Brushes.Black, new PointF(leftMargin + 60, yPos));
                yPos += 70;






                Font smallFont = new Font("Arial", 7);
                g.DrawString("This software is made by UBZ SOFTWARES - 03329024349", smallFont, Brushes.Black, new PointF(leftMargin + 80, yPos));



            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while printing: " + ex.Message);
            }

        }





        private void ClearForm()
        {
            id = 0;
            txtrev.Text = "";
            txtchange.Text = "";
            cusID = 0;
            //txtname.Clear();
            txtsearch.Clear();
            label6.Text = "0.00";
           // cust.SelectedIndex = -1;
            guna2DataGridView1.Rows.Clear();

        }


        private void LoadForEdit()
        {
            string qry = "Select * from tblDetails inner join Product on proID=productID where dMainID = " + id + " ";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                string did;
                string pid;
                string pname;
                string qty;
                string cost;
                string amt;
                string salcost;

                did = row["detailsID"].ToString();
                pname = row["pName"].ToString();
                pid = row["proID"].ToString();
                qty = row["qty"].ToString();
                salcost = row["price"].ToString();
                amt = row["amount"].ToString();
                cost = row["cost"].ToString();

                
                guna2DataGridView1.Rows.Add(did, pid, pname, qty, salcost, amt, cost);
            }
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentCell.OwningColumn.Name == "dgvDel")
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.YesNo;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;

                if (guna2MessageDialog1.Show("Are you sure you want to delete?") == DialogResult.Yes)
                {
                    int rowi = guna2DataGridView1.CurrentCell.RowIndex;
                    int id = Convert.ToInt32(guna2DataGridView1.Rows[rowi].Cells["dgvid"].Value);

                    string qry = "DELETE FROM tblMain WHERE MainID = " + id + "";
                    string qry2 = "DELETE FROM tblDetails WHERE dMainID = " + id + "";
                    guna2DataGridView1.Rows.RemoveAt(rowi);
                    Hashtable ht = new Hashtable();
                    MainClass.SQL(qry, ht);

                    if (MainClass.SQL(qry2, ht) > 0)
                    {
                      //  guna2DataGridView1.Rows.RemoveAt(rowi);
                        guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                        guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                        guna2MessageDialog1.Show("Deleted successfully.");
                    }

                    TOTALBILL();
                }
            

        }

    }

        private void guna2DataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                
                if (e.ColumnIndex == guna2DataGridView1.Columns["dgvqty"].Index)
                {
                    
                    int qty = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["dgvqty"].Value);
                    decimal price = Convert.ToDecimal(guna2DataGridView1.Rows[e.RowIndex].Cells["dgvPrice"].Value);

                    
                    decimal amount = qty * price;

                    
                    guna2DataGridView1.Rows[e.RowIndex].Cells["dgvAmount"].Value = amount;

                    
                   
                }
                TOTALBILL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input. Please enter a valid quantity.\n" + ex.Message);
            }
        }

        private void txtchange_TextChanged(object sender, EventArgs e)
        {
        }

        public int rec;
        public int chg;
        private void txtrev_TextChanged(object sender, EventArgs e)
        {

            try
            {

                decimal totalBill = decimal.Parse(total.ToString());


                decimal receivedAmount = 0;

                if (!string.IsNullOrEmpty(txtrev.Text) && decimal.TryParse(txtrev.Text, out receivedAmount))
                {

                    decimal change = receivedAmount - totalBill;


                    txtchange.Text = change.ToString("N2");
            
                }

                else
                {

                    txtchange.Text = string.Empty;
                }
               // rec = Convert.ToInt32(txtrev.Text);
                //chg = Convert.ToInt32(txtchange.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating change: " + ex.Message);
            }
        }


      private void guna2GradientButton1_Click(object sender, EventArgs e)
{
            try
            {
                using (var db = new POSDataContext())
                {
                    foreach (DataGridViewRow row in guna2DataGridView1.SelectedRows)
                    {
                        string productId = row.Cells["dgvproid"]?.Value?.ToString()?.Trim() ?? string.Empty;
                        int returnQty = Convert.ToInt32(row.Cells["dgvqty"]?.Value ?? 0);
                        decimal saleAmount = Convert.ToDecimal(row.Cells["dgvamount"]?.Value ?? 0);

                        if (string.IsNullOrEmpty(productId) || returnQty <= 0)
                        {
                            guna2MessageDialog1.Show("Invalid product ID or quantity.");
                            continue;
                        }

                        
                        var qtyRate = db.QTYRATEs.FirstOrDefault(q => q.productID.Trim() == productId);
                        if (qtyRate != null)
                        {
                            int currentQty = Convert.ToInt32(qtyRate.qty);
                            qtyRate.qty = (currentQty + returnQty).ToString();
                        }
                        else
                        {
                            guna2MessageDialog1.Show($"QTYRATE not found for Product ID '{productId}'.");
                            continue;
                        }

                    
                        var sale = db.Sales.FirstOrDefault(s => s.productid == productId);
                        if (sale != null)
                        {
                            decimal currentAmount = Convert.ToDecimal(sale.salAmount ?? "0");
                            sale.salAmount = (currentAmount - saleAmount).ToString();
                        }
                        else
                        {
                            guna2MessageDialog1.Show("not found");
                        }
                    }

                    
                    db.SubmitChanges();
                    ClearForm();
                    guna2MessageDialog1.Show("Quantity and sale amount updated successfully.");
                }
            }
            catch (Exception ex)
            {
                guna2MessageDialog1.Show($"An error occurred: {ex.Message}");
            }


        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1 ();
            form1.ShowDialog();
            this.Hide();
           // this.Close();
        }

        private void txtrev_KeyPress(object sender, KeyPressEventArgs e)
        {
          //  if (e.KeyChar == (char)Keys.Enter)  
           // {
             //   e.Handled = true;  
              //  btnPrintLabel_Click(sender, e);
            //}
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_2(object sender, EventArgs e)
        {
            if (!MainClass.Validation(this))
            {
                guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                guna2MessageDialog1.Show("Validation failed!");
                return;
            }

            using (SqlConnection con = new SqlConnection(MainClass.con_string))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {

                    string qryMain;
                    if (id == 0)
                    {
                        qryMain = @"INSERT INTO tblMain (mdate, mType, mSupCusID)
                            VALUES (@date, @type, @supID);
                            SELECT SCOPE_IDENTITY();";
                    }
                    else
                    {
                        qryMain = @"UPDATE tblMain 
                            SET mdate = @date, mType = @type, mSupCusID = @supID
                            WHERE MainID = @id;";
                    }

                    using (SqlCommand cmdMain = new SqlCommand(qryMain, con, transaction))
                    {
                        cmdMain.Parameters.AddWithValue("@id", id);
                        cmdMain.Parameters.AddWithValue("@date", txtdate.Value.Date);
                        cmdMain.Parameters.AddWithValue("@type", "SAL");
                        cmdMain.Parameters.AddWithValue("@supID", Convert.ToInt32(cust.SelectedValue));

                        if (id == 0)
                        {
                            id = Convert.ToInt32(cmdMain.ExecuteScalar());  // Get new ID
                        }
                        else
                        {
                            cmdMain.ExecuteNonQuery();
                        }
                    }


                    string customer = cust.Text;
                    decimal totalAmount = guna2DataGridView1.Rows.Cast<DataGridViewRow>()
                        .Sum(row => Convert.ToDecimal(row.Cells["dgvAmount"].Value ?? 0));
                    string pid = string.Join(", ", guna2DataGridView1.Rows.Cast<DataGridViewRow>()
      .Where(row => row.Cells["dgvproid"].Value != null)
      .Select(row => row.Cells["dgvproid"].Value.ToString()));


                    string salesQuery = @"INSERT INTO Sales (customer, salAmount, saldate,productid)
                                  VALUES (@customer, @salAmount, @saldate, @productid)";

                    using (SqlCommand cmdSales = new SqlCommand(salesQuery, con, transaction))
                    {
                        cmdSales.Parameters.AddWithValue("@customer", customer);
                        cmdSales.Parameters.AddWithValue("@salAmount", totalAmount);
                        cmdSales.Parameters.AddWithValue("@saldate", txtdate.Value.Date);
                        cmdSales.Parameters.AddWithValue("@productid", pid);
                        cmdSales.ExecuteNonQuery();
                    }


                    foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                    {
                        if (row.Cells["dgvproid"].Value == null) continue;

                        int did = Convert.ToInt32(row.Cells["dgvid"].Value ?? 0);
                        string qryDetails;

                        if (did == 0)
                        {
                            qryDetails = @"INSERT INTO tblDetails (dMainID, productID, qty, price, amount, cost)
                                   VALUES (@mID, @proID, @qty, @price, @amount, @cost)";
                        }
                        else
                        {
                            qryDetails = @"UPDATE tblDetails
                                   SET dMainID = @mID, productID = @proID, qty = @qty, price = @price, 
                                       amount = @amount, cost = @cost
                                   WHERE detailsID = @id";
                        }

                        using (SqlCommand cmdDetails = new SqlCommand(qryDetails, con, transaction))
                        {
                            cmdDetails.Parameters.AddWithValue("@id", did);
                            cmdDetails.Parameters.AddWithValue("@mID", id);
                            cmdDetails.Parameters.AddWithValue("@proID", Convert.ToInt32(row.Cells["dgvproid"].Value));
                            cmdDetails.Parameters.AddWithValue("@qty", Convert.ToInt32(row.Cells["dgvqty"].Value));
                            cmdDetails.Parameters.AddWithValue("@price", Convert.ToDouble(row.Cells["dgvPrice"].Value));
                            cmdDetails.Parameters.AddWithValue("@amount", Convert.ToDouble(row.Cells["dgvAmount"].Value));
                            cmdDetails.Parameters.AddWithValue("@cost", Convert.ToDouble(row.Cells["dgvcost"].Value));

                            cmdDetails.ExecuteNonQuery();
                        }
                    }
                    SubQty();

                    transaction.Commit();

                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    guna2MessageDialog1.Show("Data saved successfully!");

                    btnPrintLabel_Click(sender, e);
                    ClearForm();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
