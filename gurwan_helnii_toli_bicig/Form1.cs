using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Windows.Forms;

namespace gurwan_helnii_toli_bicig
{
    public partial class Form1 : Form
    {
        string dbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "toli.db"
        );

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        // Форм нээгдэхэд үгсийг харуулах
        private void Form1_Load(object sender, EventArgs e)
        {
            UgsiigHarуулах();
        }

        // Өгөгдлийн сангаас үгсийг харуулах
        private void UgsiigHarуулах()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = @"SELECT english, mongolian, russian
                                     FROM words";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dataGridView1.Rows.Add(
                                    reader["english"],
                                    reader["mongolian"],
                                    reader["russian"]
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        // Хайлт хийх
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = @"SELECT english, mongolian, russian
                                     FROM words
                                     WHERE english LIKE @search
                                     OR mongolian LIKE @search
                                     OR russian LIKE @search";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.Add("@search", SqliteType.Text).Value =
                            "%" + txtSearch.Text + "%";

                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dataGridView1.Rows.Add(
                                    reader["english"],
                                    reader["mongolian"],
                                    reader["russian"]
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хайлтын алдаа: " + ex.Message);
            }
        }

        // Шинэ үг нэмэх
        private void UgNemekh()
        {
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtMongolian.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            try
            {
                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = @"INSERT INTO words
                                     (english, mongolian, russian)
                                     VALUES
                                     (@english, @mongolian, @russian)";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@english", txtEnglish.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@mongolian", txtMongolian.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@russian", txtRussian.Text.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Үг амжилттай нэмэгдлээ!");

                txtEnglish.Clear();
                txtMongolian.Clear();
                txtRussian.Clear();

                txtSearch.Clear();
                UgsiigHarуулах();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Үг нэмэхэд алдаа гарлаа: " + ex.Message);
            }
        }

        // Нэмэх товчны үйлдэл
        private void btnAdd_Click(object sender, EventArgs e)
        {
            UgNemekh();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {

        }
    }
}