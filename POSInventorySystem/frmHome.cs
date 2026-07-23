using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace POSInventorySystem.Model
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new POSDataContext())
                {
                    // Fetch product data from the database
                    var productList = from p in db.Products
                                      join c in db.Categories on p.pCatID equals c.catID
                                      select new
                                      {
                                          p.proID,
                                          p.pName,
                                          c.catName,
                                          p.pCost,
                                          p.pPrice
                                      };

                    if (!productList.Any())
                    {
                        MessageBox.Show("No products found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Set PDF file path (Desktop)
                    string pdfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ProductListReport.pdf");

                    // Create PDF document
                    using (PdfWriter writer = new PdfWriter(pdfPath))
                    using (PdfDocument pdf = new PdfDocument(writer))
                    using (Document document = new Document(pdf))
                    {
                        document.Add(new Paragraph("Product List Report").SetTextAlignment(TextAlignment.CENTER).SetFontSize(18));
                        document.Add(new Paragraph($"Generated on: {DateTime.Now}").SetTextAlignment(TextAlignment.RIGHT));

                        // Create table
                        Table table = new Table(new float[] { 1, 3, 2, 2, 2 }).UseAllAvailableWidth();

                        // Add table headers
                        table.AddHeaderCell("Product ID");
                        table.AddHeaderCell("Product Name");
                        table.AddHeaderCell("Category");
                        table.AddHeaderCell("Cost");
                        table.AddHeaderCell("Price");

                        // Add data rows
                        foreach (var item in productList)
                        {
                            table.AddCell(item.proID.ToString());
                            table.AddCell(item.pName);
                            table.AddCell(item.catName);
                            table.AddCell(item.pCost.ToString());
                            table.AddCell(item.pPrice.ToString());

                        }

                        document.Add(table);
                        document.Add(new Paragraph("End of Report").SetTextAlignment(TextAlignment.CENTER));
                    }

                    // Notify user
                    MessageBox.Show($"Report successfully downloaded to: {pdfPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
