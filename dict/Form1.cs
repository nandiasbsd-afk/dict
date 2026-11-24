
using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace dict
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=C:\db\toli.db";

        public Form1()
        {
            InitializeComponent();

            textBox2.Clear();

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Бүгд");
            comboBox1.Items.Add("Англи");
            comboBox1.Items.Add("Монгол");
            comboBox1.Items.Add("Орос");
            comboBox1.SelectedIndex = 0;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            button1.Click += button1_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
            button5.Click += button5_Click;

            textBox2.TextChanged += textBox2_TextChanged;

            comboBox1.SelectedIndexChanged +=
                comboBox1_SelectedIndexChanged;

            dataGridView1.SelectionChanged +=
                dataGridView1_SelectionChanged;

            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadWords();
        }
        private void LoadWords()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (var con = new SqliteConnection(connectionString))
                {
                    con.Open();

                    string sql =
                        "SELECT id, eng, mon, rus FROM words";

                    string search = textBox2.Text.Trim();
                    string language =
                        comboBox1.SelectedItem?.ToString() ?? "Бүгд";

                    if (search != "")
                    {
                        if (language == "Англи")
                        {
                            sql += " WHERE eng LIKE $search";
                        }
                        else if (language == "Монгол")
                        {
                            sql += " WHERE mon LIKE $search";
                        }
                        else if (language == "Орос")
                        {
                            sql += " WHERE rus LIKE $search";
                        }
                        else
                        {
                            sql += @" WHERE eng LIKE $search
                                      OR mon LIKE $search
                                      OR rus LIKE $search";
                        }
                    }

                    sql += " ORDER BY id";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        if (search != "")
                        {
                            cmd.Parameters.AddWithValue(
                                "$search", "%" + search + "%");
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            int number = 1;

                            while (reader.Read())
                            {
                                int index = dataGridView1.Rows.Add(
                                    number,
                                    reader["eng"].ToString(),
                                    reader["mon"].ToString(),
                                    reader["rus"].ToString()
                                );

                                dataGridView1.Rows[index].Tag =
                                    Convert.ToInt32(reader["id"]);

                                number++;
                            }
                        }
                    }
                }

                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Мэдээлэл уншихад алдаа гарлаа: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            LoadWords();
        }

        private void comboBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadWords();
        }

        private void dataGridView1_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            if (dataGridView1.CurrentRow.IsNewRow)
                return;

            if (dataGridView1.CurrentRow.Tag == null)
                return;

            textBox3.Text = Convert.ToString(
                dataGridView1.CurrentRow.Cells[1].Value);

            textBox4.Text = Convert.ToString(
                dataGridView1.CurrentRow.Cells[2].Value);

            textBox5.Text = Convert.ToString(
                dataGridView1.CurrentRow.Cells[3].Value);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            try
            {
                using (var con = new SqliteConnection(connectionString))
                {
                    con.Open();

                    string sql = @"
                        INSERT INTO words (eng, mon, rus)
                        VALUES ($eng, $mon, $rus)";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "$eng", textBox3.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "$mon", textBox4.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "$rus", textBox5.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Үг амжилттай нэмэгдлээ!");

                ClearFields();
                LoadWords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Нэмэхэд алдаа: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.Tag == null)
            {
                MessageBox.Show("Засах үгээ сонгоно уу!");
                return;
            }

            if (textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Tag);

            try
            {
                using (var con = new SqliteConnection(connectionString))
                {
                    con.Open();

                    string sql = @"
                        UPDATE words
                        SET eng = $eng,
                            mon = $mon,
                            rus = $rus
                        WHERE id = $id";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("$id", id);
                        cmd.Parameters.AddWithValue(
                            "$eng", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue(
                            "$mon", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue(
                            "$rus", textBox5.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Үг амжилттай засагдлаа!");

                ClearFields();
                LoadWords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Засахад алдаа: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.Tag == null)
            {
                MessageBox.Show("Устгах үгээ сонгоно уу!");
                return;
            }

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Tag);

            DialogResult result = MessageBox.Show(
                "Сонгосон үгийг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var con = new SqliteConnection(connectionString))
                {
                    con.Open();

                    string sql =
                        "DELETE FROM words WHERE id = $id";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("$id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Үг амжилттай устгагдлаа!");

                ClearFields();
                LoadWords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Устгахад алдаа: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearFields();

            textBox2.Clear();
            comboBox1.SelectedIndex = 0;

            LoadWords();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.Tag == null)
            {
                MessageBox.Show("Санах үгээ сонгоно уу!");
                return;
            }

            string eng = Convert.ToString(
                dataGridView1.CurrentRow.Cells[1].Value);

            string mon = Convert.ToString(
                dataGridView1.CurrentRow.Cells[2].Value);

            string rus = Convert.ToString(
                dataGridView1.CurrentRow.Cells[3].Value);

            string word = eng + " - " + mon + " - " + rus;

            if (!lstSaved.Items.Contains(word))
            {
                lstSaved.Items.Add(word);

                MessageBox.Show("Санасан үгсэд нэмэгдлээ!");
            }
            else
            {
                MessageBox.Show("Энэ үг өмнө нь хадгалагдсан байна!");
            }
        }

        private void ClearFields()
        {
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
