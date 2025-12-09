using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Формы
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Выйти?",
               "Подтверждение",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close(); // Закрываем форму записи
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // 1. ПРОВЕРКА ОБЯЗАТЕЛЬНЫХ ПОЛЕЙ
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Введите вашу фамилию!", "Ошибка");
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Введите ваше имя!", "Ошибка");
                textBox2.Focus();
                return;
            }

            if (string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Введите ваше отчество!", "Ошибка");
                textBox3.Focus();
                return;
            }

            if (string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Введите ваш номер телефона!", "Ошибка");
                textBox4.Focus();
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу!", "Ошибка");
                comboBox2.Focus();
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите время!", "Ошибка");
                comboBox1.Focus();
                return;
            }

            // 2. СОБИРАЕМ ДАННЫЕ
            string фамилия = textBox1.Text;
            string имя = textBox2.Text;
            string отчество = textBox3.Text;
            string телефон = textBox4.Text;
            string email = textBox5.Text;
            string услуга = comboBox2.SelectedItem.ToString();
            string коммментарий = textBox6.Text;
            string дата = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            string время = comboBox1.SelectedItem.ToString();

            // 3. ФОРМИРУЕМ СООБЩЕНИЕ
            string сообщение = $"ЗАПИСЬ ПРИНЯТА!\n\n" +
                              $" Фамилия: {фамилия}\n" +
                              $" Имя: {имя}\n" +
                              $" Отчество: {отчество}\n" +
                              $" Телефон: {телефон}\n" +
                              $" Услуга: {услуга}\n" +
                              $" Дата: {дата}\n" +
                              $" Время: {время}\n";

            if (!string.IsNullOrEmpty(email))
                сообщение += $" Email: {email}\n";

            if (!string.IsNullOrEmpty(коммментарий))
                сообщение += $" Комментарий: {коммментарий}\n";

            // 4. ПОКАЗЫВАЕМ РЕЗУЛЬТАТ
            MessageBox.Show(сообщение, "Успешная запись!");

            // 5. ОЧИЩАЕМ ФОРМУ (опционально)
            // ОчисткаФормы();
            {
                // Данные из формы
                string Фамилия = textBox1.Text;
                string Имя = textBox2.Text;
                string Отчество = textBox3.Text;
                string Телефон = textBox4.Text;
                string Email = textBox5.Text;
                string Услуга = comboBox2.Text;
                string Коммментарий = textBox6.Text;
                string Дата = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                string Время = comboBox1.Text;

                // Используем MDB файл
                string connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\pelag\Downloads\учеба\Лукичев\Формы\Формы\bin\Debug\База данных клиники2.mdb";
                using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        dbConnection.Open();

                        // Запрос с ТОЧНЫМИ названиями полей из вашей таблицы
                        string query = "INSERT INTO Записи ([Фамилия], [Имя], [Отчество], [Телефон], [Email], [Услуга], [Дата], [Время], [Коммментарий]) " +
                                       "VALUES (@Фамилия, @Имя, @Отчество, @Телефон, @Email, @Услуга, @Дата, @Время, @Коммментарий)";

                        using (OleDbCommand dbCommand = new OleDbCommand(query, dbConnection))
                        {
                            // Параметризованный запрос
                            dbCommand.Parameters.AddWithValue("@Фамилия", Фамилия);
                            dbCommand.Parameters.AddWithValue("@Имя", Имя);
                            dbCommand.Parameters.AddWithValue("@Отчество", Отчество);
                            dbCommand.Parameters.AddWithValue("@Телефон", Телефон);
                            dbCommand.Parameters.AddWithValue("@Email", Email);
                            dbCommand.Parameters.AddWithValue("@Услуга", Услуга);
                            dbCommand.Parameters.AddWithValue("@Дата", Дата);
                            dbCommand.Parameters.AddWithValue("@Время", Время);
                            dbCommand.Parameters.AddWithValue("@Коммментарий", Коммментарий);

                            if (dbCommand.ExecuteNonQuery() != 1)
                                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
                            else
                                MessageBox.Show("Данные добавлены!", "Успешно");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка!");
                    }
                }
            }
        }
    }
}
