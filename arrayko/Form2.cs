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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form8 newForm = new Form8();

            newForm.Show();

            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Assuming your input box is named txtBookTitle
            string requestedTitle = txtBookTitle.Text.Trim();

            // FIX APPLIED: Accessing LibraryCatalog with Capital 'L'
            Book selectedBook = LibraryDataManager.LibraryCatalog
                .FirstOrDefault(book => book.Title.Equals(requestedTitle, StringComparison.OrdinalIgnoreCase));

            if (selectedBook != null)
            {
                if (selectedBook.IsAvailable)
                {
                    // Update the status in the globally accessible list
                    selectedBook.IsAvailable = false;

                    // Create and show Form 3, passing the UPDATED book object
                    Form3 confirmationForm = new Form3(selectedBook);
                    confirmationForm.ShowDialog();
                }
                else
                {
                    // Book is already borrowed (IsAvailable is false)
                    MessageBox.Show($"Sorry, '{selectedBook.Title}' is currently unavailable (Borrowed).");
                }
            }
            else
            {
                MessageBox.Show($"Error: Book titled '{requestedTitle}' was not found.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 newForm = new Form4();

            newForm.Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 newForm = new Form5();

            newForm.Show();

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 newForm = new Form6();

            newForm.Show();

            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form7 newForm = new Form7();

            newForm.Show();

            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form9 newForm = new Form9();

            newForm.Show();

            this.Hide();
        }
    }
}
