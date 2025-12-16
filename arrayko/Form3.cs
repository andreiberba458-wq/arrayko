using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arrayko
{
    public partial class Form3 : Form
    {
        private Book transactionBook;

        // Custom constructor receives the updated book object from Form 2
        public Form3(Book book) : this()
        {
            this.transactionBook = book;
            DisplayBookStatus();
        }

        public Form3()
        {
            InitializeComponent();
        }

        private void DisplayBookStatus()
        {
            if (transactionBook != null)
            {
                // Set the book title clearly
                lblTitleLabel.Text = $"Book Title: {transactionBook.Title}";

                // Check the current status (which was set to false in Form 2)
                if (!transactionBook.IsAvailable)
                {
                    // This is the success case (the book is now unavailable)
                    lblStatusHeading.Text = "STATUS UPDATE SUCCESSFUL";
                    lblStatusText.Text = "UNAVAILABLE (BORROWED)";

                    // Use a high-contrast color for the status text
                    lblStatusText.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    // Fallback for unexpected cases (should be available)
                    lblStatusHeading.Text = "TRANSACTION ERROR";
                    lblStatusText.Text = "STATUS UNCHANGED: AVAILABLE";
                    lblStatusText.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        // Optional: Event handler for the Close button
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();

            newForm.Show();

            this.Hide();
        }
    }
}