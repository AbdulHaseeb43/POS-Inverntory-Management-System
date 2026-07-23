using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace POSInventorySystem.PasswordReset
{
    public partial class PassSet : Form

    {
        private string generatedOTP = "";
        public int randomcheck;
        public int rc;
        public PassSet()
        {
            InitializeComponent();
            //ToggleVisibility(false);
            label2.Visible = false;
            label3.Visible = false;
            guna2TextBox4.Visible = false;
            guna2TextBox4.Visible = false;
            guna2GradientButton4.Visible = false;
            Random random = new Random();
            randomcheck = random.Next(100000, 999999);
        }

       

      

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            try
            {
              //  generatedOTP = GenerateOTP();  
                string fromEmail = "programmingmemeswithuneeb@gmail.com";
                string password = "bawd wmow kshm jmqy";  
                string toEmail = "cdottesting3@gmail.com"; 

                if (string.IsNullOrEmpty(toEmail))
                {
                    MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = "Your OTP Code",
                    Body = $"Your OTP code is: {randomcheck}"
                };
                rc=randomcheck;

                mail.To.Add(toEmail);

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, password);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }

                MessageBox.Show($"OTP sent successfully to {toEmail}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
               // guna2GradientButton2.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send OTP: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
          
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            try
            {
                guna2TextBox1.Visible=false;
                guna2GradientButton1.Visible = false;
                guna2GradientButton3.Visible = false;
                label1.Visible=false;
               
                    int enteredOTP = Convert.ToInt32(guna2TextBox1.Text);
                    if (enteredOTP == rc)
                    {
                        CHANGEPASS();
                        guna2TextBox1.Text = " ";

                    }
                    else
                    {
                        MessageBox.Show("Your OTP is Wrong ");
                    guna2TextBox1.Visible = true;
                    guna2GradientButton1.Visible = true;
                    guna2GradientButton3.Visible = true;
                    label1.Visible = true;
                }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Check It Again");
                guna2TextBox1.Visible = true;
                guna2GradientButton1.Visible = true;
                guna2GradientButton3.Visible = true;
                label1.Visible = true;
            }
                //  CHANGEPASS();
           
        }
        private void CHANGEPASS()
        {
            try
            {
                label2.Visible = true;
                label3.Visible = true;
                guna2TextBox4.Visible = true;
                guna2TextBox4.Visible = true;
                guna2GradientButton4.Visible = true;
            }
            catch (Exception ex) { }
        }

        private void guna2GradientButton2_Click_1(object sender, EventArgs e)
        {
            try
            {
                string phone = guna2TextBox4.Text;
                string newPassword = guna2TextBox4.Text; 

                if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(newPassword))
                {
                    MessageBox.Show("Please enter both phone number and new password.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();

                    
                    string checkQuery = "SELECT COUNT(*) FROM users WHERE uPhone = @Phone";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Phone", phone);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            
                            string updateQuery = "UPDATE users SET uPass = @NewPass WHERE uPhone = @Phone";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@NewPass", newPassword);
                                updateCmd.Parameters.AddWithValue("@Phone", phone);

                                int rowsAffected = updateCmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Password updated successfully.");
                                    this.Close();
                                }
                                else
                                {
                                    MessageBox.Show("Failed to update password.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Phone number not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            try
            {
                string phone = guna2TextBox4.Text;
                string newPassword = guna2TextBox4.Text;

                if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(newPassword))
                {
                    MessageBox.Show("Please enter both phone number and new password.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(MainClass.con_string))
                {
                    con.Open();


                    string checkQuery = "SELECT COUNT(*) FROM users WHERE uPhone = @Phone";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Phone", phone);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {

                            string updateQuery = "UPDATE users SET uPass = @NewPass WHERE uPhone = @Phone";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@NewPass", newPassword);
                                updateCmd.Parameters.AddWithValue("@Phone", phone);

                                int rowsAffected = updateCmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Password updated successfully.");
                                    this.Close();
                                }
                                else
                                {
                                    MessageBox.Show("Failed to update password.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Phone number not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2TextBox2_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
