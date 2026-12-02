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
            HadgalsanUgHarуулах();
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
        // Сонгосон үгийг засах
        private void UgZasah()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Засах үгээ хүснэгтээс сонгоно уу!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtMongolian.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            try
            {
                string oldEnglish = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = @"UPDATE words
                             SET english = @english,
                                 mongolian = @mongolian,
                                 russian = @russian
                             WHERE english = @oldEnglish";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@english", txtEnglish.Text.Trim());
                        command.Parameters.AddWithValue("@mongolian", txtMongolian.Text.Trim());
                        command.Parameters.AddWithValue("@russian", txtRussian.Text.Trim());
                        command.Parameters.AddWithValue("@oldEnglish", oldEnglish);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Үг амжилттай засагдлаа!");

                txtEnglish.Clear();
                txtMongolian.Clear();
                txtRussian.Clear();

                UgsiigHarуулах();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Засахад алдаа гарлаа: " + ex.Message);
            }
        }
        // Сонгосон үгийг устгах
        private void UgUstgah()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Устгах үгээ хүснэгтээс сонгоно уу!");
                return;
            }

            DialogResult hariu = MessageBox.Show(
                "Сонгосон үгийг устгах уу?",
                "Баталгаажуулалт",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hariu == DialogResult.No)
                return;

            try
            {
                string english = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = "DELETE FROM words WHERE english = @english";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@english", english);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Үг амжилттай устгагдлаа!");
                UgsiigHarуулах();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Устгахад алдаа гарлаа: " + ex.Message);
            }
        }
        // Талбаруудыг цэвэрлэх
        private void UgTseverleh()
        {
            txtEnglish.Clear();
            txtMongolian.Clear();
            txtRussian.Clear();
            txtSearch.Clear();

            dataGridView1.ClearSelection();
        }
        // Сонгосон үгийг хадгалах
        // Сонгосон үгийг хадгалах
        private void UgSanah()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Хадгалах үгээ хүснэгтээс сонгоно уу!");
                return;
            }

            try
            {
                string english = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                string mongolian = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string russian = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();

                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = @"INSERT OR IGNORE INTO saved_words
                             (english, mongolian, russian)
                             VALUES
                             (@english, @mongolian, @russian)";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@english", english);
                        command.Parameters.AddWithValue("@mongolian", mongolian);
                        command.Parameters.AddWithValue("@russian", russian);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Үг амжилттай хадгалагдлаа!");
                            HadgalsanUgHarуулах();
                        }
                        else
                        {
                            MessageBox.Show("Энэ үг өмнө нь хадгалагдсан байна!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа: " + ex.Message);
            }
        }
        // Хадгалсан үгсийг харуулах
        private void HadgalsanUgHarуулах()
        {
            try
            {
                listBox1.Items.Clear();

                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=" + dbPath))
                {
                    connection.Open();

                    string query = @"SELECT english, mongolian, russian
                             FROM saved_words";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection))
                    {
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                listBox1.Items.Add(
                                    reader["english"] + " - " +
                                    reader["mongolian"] + " - " +
                                    reader["russian"]
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалсан үг харуулахад алдаа гарлаа: " + ex.Message);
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
            UgNemekh();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            UgZasah();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            UgUstgah();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            UgUstgah();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            UgTseverleh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            UgSanah();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Толь бичиг\n\n" +
                "Хувилбар: 1.0.0.0\n\n" +
                "Англи – Орос – Монгол хэлний толь бичиг.\n\n" +
                "Оюутны код:  M.SW24D035\n" +
                "Оюутны нэр: M.Gerelmaa\n\n" +
                "Copyright © 2026",
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

}
