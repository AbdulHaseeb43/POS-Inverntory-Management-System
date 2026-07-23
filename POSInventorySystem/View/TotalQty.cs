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

namespace POSInventorySystem.View
{
    public partial class TotalQty : SimpleView
    {
        public TotalQty()
        {
            InitializeComponent();
         //  btnAdd_Click.Visible=false;
            btnAdd.Visible = false;
        }
        public override void txtsearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filter = txtsearch.Text.Trim();
                if (!string.IsNullOrEmpty(filter))
                {
                    (guna2DataGridView1.DataSource as DataTable).DefaultView.RowFilter = $"[Product] LIKE '%{filter}%'";
                }
                else
                {
                    (guna2DataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            Visible = false;
        }

        private void TotalQty_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();
                    string query = @"
    SELECT 
        ROW_NUMBER() OVER (ORDER BY productID) AS [Sr#], 
        productname AS [Product], 
        SUM(CONVERT(INT, qty)) AS [Quantity]
    FROM QTYRATE
    GROUP BY productID, productname";


                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                        guna2DataGridView1.DataSource = dt;
                        AddDeleteColumn();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddDeleteColumn()
        {
            if (!guna2DataGridView1.Columns.Contains("Delete"))
            {
                DataGridViewImageColumn deleteColumn = new DataGridViewImageColumn
                {
                     Name = "Delete",
                   HeaderText = "Delete",
                    Image = Properties.Resources.icons8_delete_16,
                    //ImageLayout = DataGridViewImageCellLayout.Zoom
                };

                guna2DataGridView1.Columns.Add(deleteColumn);
            }
        }
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex >= 0 && guna2DataGridView1.Columns[e.ColumnIndex].Name == "Delete" && e.RowIndex >= 0)
            {
                try
                {
                    
                    string productName = guna2DataGridView1.Rows[e.RowIndex].Cells["Product"]?.Value?.ToString();

                    if (!string.IsNullOrEmpty(productName))
                    {
                        DialogResult result = MessageBox.Show($"Are you sure you want to delete '{productName}'?",
                                                              "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes)
                        {
                            
                            using (SqlConnection con = new SqlConnection(MainClass.con_string))
                            {
                                con.Open();
                                string deleteQuery = "DELETE FROM QTYRATE WHERE productname = @productname";
                                using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                                {
                                    cmd.Parameters.AddWithValue("@productname", productName);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            
                            guna2DataGridView1.Rows.RemoveAt(e.RowIndex);

                            guna2MessageDialog1.Show("Record deleted successfully!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Product name is empty or invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        }
    
}
