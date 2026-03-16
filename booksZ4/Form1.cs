using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using booksZ4;

namespace booksZ4
{

    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDefaultBook();
        }

        private void CreateDefaultBook()
        {
            Book unknownBook = new Book();

            books.Add(unknownBook);

            listBoxBooks.Items.Add(unknownBook.GetInfo());
        }

        private void btnCreateBook_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                    string.IsNullOrWhiteSpace(txtYear.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля!",
                        "Предупреждение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                Book myBook = new Book();

                myBook.title = txtTitle.Text;
                myBook.author = txtAuthor.Text;

                if (int.TryParse(txtYear.Text, out int year))
                {
                    myBook.year = year;
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите корректный год!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                books.Add(myBook);

                listBoxBooks.Items.Add(myBook.GetInfo());

                ClearInputFields();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDefaultBook_Click(object sender, EventArgs e)
        {
            CreateDefaultBook();

        }

        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
        }

        private void listBoxBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedIndex != -1)
            {
                int selectedIndex = listBoxBooks.SelectedIndex;
                Book selectedBook = books[selectedIndex];

            }
        }

        private void listBoxBooks_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxBooks.SelectedIndex != -1)
            {
                int selectedIndex = listBoxBooks.SelectedIndex;
                Book selectedBook = books[selectedIndex];

                string bookInfo = $"Подробная информация:\n\n" +
                                 $"Название: {selectedBook.title}\n" +
                                 $"Автор: {selectedBook.author}\n" +
                                 $"Год: {selectedBook.year}";

                MessageBox.Show(bookInfo, "Информация о книге",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    public class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        public string GetInfo()
        {
            return $"«{title}», {author} ({year})";
        }
    }
}