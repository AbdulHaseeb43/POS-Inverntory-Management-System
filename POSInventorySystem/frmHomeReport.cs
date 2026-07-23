using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using iTextSharp.text;
using iTextSharp.text.pdf;


namespace POSInventorySystem
{
    public partial class frmHomeReport : Form
    {
        public frmHomeReport()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new POSDataContext())
                {
                    var productList = (from p in db.Products
                                       join c in db.Categories on p.pCatID equals c.catID
                                       select new
                                       {
                                           p.proID,
                                           p.pName,
                                           CategoryName = c.catName,
                                           p.pCost,
                                           p.pPrice
                                       }).ToList();

                    if (!productList.Any())
                    {
                        MessageBox.Show("No products found.");
                        return;
                    }

                    
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                        saveFileDialog.Title = "Save Product List PDF";
                        saveFileDialog.FileName = $"ProductList_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            string pdfPath = saveFileDialog.FileName;
                            GeneratePdf(pdfPath, productList);
                            MessageBox.Show($"PDF successfully saved to:\n{pdfPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.GetType()} - {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void GeneratePdf(string filePath, dynamic productList)
        {
            try
            {
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4, 10, 10, 10, 10);
                    PdfWriter writer = PdfWriter.GetInstance(document, stream);
                    document.Open();

                    
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                    Paragraph title = new Paragraph("Products List", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    };
                    document.Add(title);
                    document.Add(new Paragraph("\n"));

                    
                    PdfPTable table = new PdfPTable(5)
                    {
                        WidthPercentage = 100
                    };
                    table.SetWidths(new float[] { 1, 3, 2, 2, 2 });

                    
                    AddCellToHeader(table, "ID");
                    AddCellToHeader(table, "Product Name");
                    AddCellToHeader(table, "Category");
                    AddCellToHeader(table, "Purchase Price");
                    AddCellToHeader(table, "Sale Price");

                    
                    foreach (var item in productList)
                    {
                        AddCellToBody(table, item.proID.ToString());
                        AddCellToBody(table, item.pName);
                        AddCellToBody(table, item.CategoryName);
                        AddCellToBody(table, $"{item.pCost:0.00}");
                        AddCellToBody(table, $"{item.pPrice:0.00}");
                    }

                    document.Add(table);
                    document.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCellToHeader(PdfPTable table, string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text))
            {
                BackgroundColor = new BaseColor(100, 149, 237), 
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            };
            table.AddCell(cell);
        }

        private void AddCellToBody(PdfPTable table, string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            };
            table.AddCell(cell);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new POSDataContext())
                {
                    var supplierList = (from s in db.Suppliers
                                        select new
                                        {
                                            s.supID,
                                            s.supName,
                                            s.supPhone,
                                            s.supEmail
                                        }).ToList();

                    if (!supplierList.Any())
                    {
                        MessageBox.Show("No suppliers found.");
                        return;
                    }

                    
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                        saveFileDialog.Title = "Save Supplier List PDF";
                        saveFileDialog.FileName = $"SupplierList_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            string pdfPath = saveFileDialog.FileName;
                            GenerateSupplierPdf(pdfPath, supplierList);
                            MessageBox.Show($"PDF successfully saved to:\n{pdfPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateSupplierPdf(string filePath, dynamic supplierList)
        {
            try
            {
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4, 10, 10, 10, 10);
                    PdfWriter.GetInstance(document, stream);
                    document.Open();

                
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                    Paragraph title = new Paragraph("Supplier List", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    };
                    document.Add(title);
                    document.Add(new Paragraph("\n"));

                
                    PdfPTable table = new PdfPTable(4)
                    {
                        WidthPercentage = 100
                    };
                    table.SetWidths(new float[] { 1, 3, 2, 3 });

                
                    AddCellToHeader(table, "ID");
                    AddCellToHeader(table, "Name");
                    AddCellToHeader(table, "Phone");
                    AddCellToHeader(table, "Email");

                
                    foreach (var supplier in supplierList)
                    {
                        AddCellToBody(table, supplier.supID.ToString());
                        AddCellToBody(table, supplier.supName);
                        AddCellToBody(table, supplier.supPhone);
                        AddCellToBody(table, supplier.supEmail);
                    }

                    document.Add(table);
                    document.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fromDate = guna2DateTimePicker1.Value.Date;
                DateTime toDate = guna2DateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1);

                using (var db = new POSDataContext())
                {
                    var salesList = (from s in db.tblDetails
                                     join p in db.Products on s.productID equals p.proID
                                     join m in db.tblMains on s.dMainID equals m.MainID
                                     join c in db.Customers on m.mSupCusID equals c.cusID.ToString() into custGroup
                                     from c in custGroup.DefaultIfEmpty()
                                     where m.mdate >= fromDate && m.mdate <= toDate
                                     select new
                                     {
                                         saleDate = m.mdate,
                                         productName = p.pName,
                                         customerName = m.mSupCusID == "0" ? "Cash" : (c != null ? c.cusName : "Unknown"),
                                         quantity = s.qty,  
                                         s.price,
                                         Amount = s.qty * s.price
                                     }).ToList();




                    if (!salesList.Any())
                    {
                        MessageBox.Show("No sales found for the selected date range.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                        saveFileDialog.Title = "Save Sales Report PDF";
                        saveFileDialog.FileName = $"SalesReport_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            string pdfPath = saveFileDialog.FileName;
                            GenerateSalesPdf(pdfPath, salesList, fromDate, toDate);
                            MessageBox.Show($"Sales report successfully saved to:\n{pdfPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateSalesPdf(string filePath, dynamic salesList, DateTime fromDate, DateTime toDate)
        {
            try
            {
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4, 10, 10, 10, 10);
                    PdfWriter.GetInstance(document, stream);
                    document.Open();

                    
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    Paragraph title = new Paragraph($"Sale Report\nFrom {fromDate:dd/MM/yyyy} To {toDate:dd/MM/yyyy}", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    };
                    document.Add(title);
                    document.Add(new Paragraph("\n"));

                    
                    PdfPTable table = new PdfPTable(6)
                    {
                        WidthPercentage = 100
                    };
                    table.SetWidths(new float[] { 1.5f, 3, 3, 1, 1.5f, 2 });

                    
                    AddCellToHeader(table, "Date");
                    AddCellToHeader(table, "Product Name");
                    AddCellToHeader(table, "Customer Name");
                    AddCellToHeader(table, "Qty");
                    AddCellToHeader(table, "Price");
                    AddCellToHeader(table, "Amount");

                    
                    int totalQty = 0;
                    decimal totalAmount = 0;
                    foreach (var sale in salesList)
                    {
                        AddCellToBody(table, sale.saleDate.ToString("dd/MM/yy"));
                        AddCellToBody(table, sale.productName ?? "N/A");
                        AddCellToBody(table, sale.customerName ?? "Cash");
                        AddCellToBody(table, sale.quantity.ToString());
                        AddCellToBody(table, $"{sale.price:0.00}");
                        AddCellToBody(table, $"{sale.Amount:0.00}");

                      

                        totalQty += sale.quantity;
                        totalAmount += (decimal)sale.Amount;


                    }

                    
                    PdfPCell totalCell = new PdfPCell(new Phrase("Total", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)))
                    {
                        Colspan = 3,
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 5
                    };
                    table.AddCell(totalCell);

                    AddCellToBody(table, totalQty.ToString());
                    AddCellToBody(table, ""); 
                    AddCellToBody(table, $"{totalAmount:0.00}");

                    document.Add(table);
                    document.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string folderPath = Path.Combine(desktopPath, "Reports");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            DateTime fromDate = guna2DateTimePicker1.Value.Date;
            DateTime toDate = guna2DateTimePicker2.Value.Date;
            string filePath = Path.Combine(folderPath, "PurchaseReport.pdf");


            using (var db = new POSDataContext())
            {
                var purchasesList = (from m in db.tblMains
                                     join d in db.tblDetails on m.MainID equals d.dMainID
                                     join p in db.Products on d.productID equals p.proID
                                     join s in db.Suppliers on m.mSupCusID equals s.supID.ToString()
                                     where m.mType == "PUR" && m.mdate >= fromDate && m.mdate <= toDate
                                     select new
                                     {
                                         PurchaseDate = m.mdate,
                                         ProductName = p.pName,
                                         SupplierName = s.supName ?? "N/A",
                                         Qty = d.qty,
                                         Price = d.price,
                                         Amount = d.amount
                                     }).ToList();


                if (purchasesList.Any())
                {
                    GeneratePurchasesPdf1(filePath, purchasesList, fromDate, toDate);

                    MessageBox.Show($"Purchase Report generated successfully at:\n{filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No purchase records found for the selected date range.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }
        private void GeneratePurchasesPdf1(string filePath, dynamic purchasesList, DateTime fromDate, DateTime toDate)
        {
            try
            {
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4, 10, 10, 10, 10);
                    PdfWriter.GetInstance(document, stream);
                    document.Open();

                    
                    Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    Paragraph title = new Paragraph($"Purchase Report\nFrom {fromDate:dd/MM/yyyy} To {toDate:dd/MM/yyyy}", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    };
                    document.Add(title);
                    document.Add(new Paragraph("\n"));

                    
                    PdfPTable table = new PdfPTable(6)
                    {
                        WidthPercentage = 100
                    };
                    table.SetWidths(new float[] { 1.5f, 3, 3, 1, 1.5f, 2 });

                    
                    AddCellToHeader(table, "Date");
                    AddCellToHeader(table, "Product Name");
                    AddCellToHeader(table, "Supplier Name");
                    AddCellToHeader(table, "Qty");
                    AddCellToHeader(table, "Price");
                    AddCellToHeader(table, "Amount");

                    
                    int totalQty = 0;
                    decimal totalAmount = 0;
                    foreach (var purchase in purchasesList)
                    {
                        AddCellToBody(table, purchase.PurchaseDate.ToString("dd/MM/yy"));
                        AddCellToBody(table, purchase.ProductName ?? "N/A");
                        AddCellToBody(table, purchase.SupplierName ?? "N/A");
                        AddCellToBody(table, purchase.Qty.ToString());
                        AddCellToBody(table, $"{purchase.Price:0.00}");
                        AddCellToBody(table, $"{purchase.Amount:0.00}");

                        totalQty += purchase.Qty;
                        totalAmount += (decimal)purchase.Amount;
                    }

                    
                    PdfPCell totalCell = new PdfPCell(new Phrase("Total", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)))
                    {
                        Colspan = 3,
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 5
                    };
                    table.AddCell(totalCell);

                    AddCellToBody(table, totalQty.ToString());
                    AddCellToBody(table, "");  
                    AddCellToBody(table, $"{totalAmount:0.00}");

                    document.Add(table);
                    document.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new POSDataContext())
                {
                    var salesList = db.Sales
                        .Select(s => new
                        {
                            s.salid,
                            s.productid,
                            s.salAmount,
                            s.saldate
                        }).ToList();

                    string pdfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "SalesReport.pdf");

                    using (FileStream fs = new FileStream(pdfPath, FileMode.Create))
                    {
                        Document doc = new Document();
                        PdfWriter.GetInstance(doc, fs);
                        doc.Open();

                        doc.Add(new Paragraph("Sales Report\n\n"));

                        foreach (var sale in salesList)
                        {
                            doc.Add(new Paragraph($"Sale ID: {sale.salid}, Product ID: {sale.productid}, Amount: {sale.salAmount}, Date: {sale.saldate}"));
                        }

                        doc.Close();
                    }

                    MessageBox.Show("PDF generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = pdfPath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public class StockItem
        {
            public string ProductName { get; set; }
            public int StockBalance { get; set; }
        }

        POSDataContext db;
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            db = new POSDataContext();

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    Title = "Save Stock Balance Report",
                    FileName = "StockBalanceReport.pdf"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    var stockList = (from q in db.QTYRATEs
                                     join p in db.Products on q.productID equals p.proID.ToString()
                                     group q by new { q.productID, p.pName } into g
                                     select new StockItem
                                     {
                                         ProductName = g.Key.pName,
                                         StockBalance = g.Sum(x => Convert.ToInt32(x.qty))
                                     }).ToList();

                    GenerateStockBalancePdf2(filePath, stockList);
                    MessageBox.Show("Stock Balance Report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating stock balance report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void GenerateStockBalancePdf2(string filePath, List<StockItem> stockList)
        {
            Document document = new Document(PageSize.A4, 10, 10, 20, 20);
            try
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                
                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                Paragraph title = new Paragraph("Stock Balance Report\n\n", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                document.Add(title);

                
                PdfPTable table = new PdfPTable(2) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 70f, 30f });

                
                Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                table.AddCell(new PdfPCell(new Phrase("Product Name", headerFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
                table.AddCell(new PdfPCell(new Phrase("Stock Balance", headerFont)) { HorizontalAlignment = Element.ALIGN_CENTER });

                
                Font dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                foreach (var item in stockList)
                {
                    table.AddCell(new PdfPCell(new Phrase(item.ProductName, dataFont)) { HorizontalAlignment = Element.ALIGN_LEFT });
                    table.AddCell(new PdfPCell(new Phrase(item.StockBalance.ToString(), dataFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
                }

                document.Add(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                document.Close();
            }
        }

        private void frmHomeReport_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string folderPath = Path.Combine(desktopPath, "Reports");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            DateTime fromDate = guna2DateTimePicker1.Value.Date;
            DateTime toDate = guna2DateTimePicker2.Value.Date;
            string filePath = Path.Combine(folderPath, "PurchaseReport.pdf");


            using (var db = new POSDataContext())
            {
                var purchasesList = (from m in db.tblMains
                                     join d in db.tblDetails on m.MainID equals d.dMainID
                                     join p in db.Products on d.productID equals p.proID
                                     join s in db.Suppliers on m.mSupCusID equals s.supID.ToString()
                                     where m.mType == "PUR" && m.mdate >= fromDate && m.mdate <= toDate
                                     select new
                                     {
                                         PurchaseDate = m.mdate,
                                         ProductName = p.pName,
                                         SupplierName = s.supName ?? "N/A",
                                         Qty = d.qty,
                                         Price = d.price,
                                         Amount = d.amount
                                     }).ToList();


                if (purchasesList.Any())
                {
                    GeneratePurchasesPdf1(filePath, purchasesList, fromDate, toDate);

                    MessageBox.Show($"Purchase Report generated successfully at:\n{filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No purchase records found for the selected date range.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void guna2Button7_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var db = new POSDataContext())
                {
                    var salesList = db.Sales
                        .Select(s => new
                        {
                            s.salid,
                            s.productid,
                            s.salAmount,
                            s.saldate
                        }).ToList();

                    string pdfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "SalesReport.pdf");

                    using (FileStream fs = new FileStream(pdfPath, FileMode.Create))
                    {
                        Document doc = new Document();
                        PdfWriter.GetInstance(doc, fs);
                        doc.Open();

                        doc.Add(new Paragraph("Sales Report\n\n"));

                        foreach (var sale in salesList)
                        {
                            doc.Add(new Paragraph($"Sale ID: {sale.salid}, Product ID: {sale.productid}, Amount: {sale.salAmount}, Date: {sale.saldate}"));
                        }

                        doc.Close();
                    }

                    MessageBox.Show("PDF generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = pdfPath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
