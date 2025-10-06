using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Аптека
{
    public partial class AddRemoveForm : Form
    {
        private bool isEditing = false;
        private int editingId = -1; // ID записи для редактирования
        public AddRemoveForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            isEditing = false;
            editingId = -1;
            btnReplace.Text = "Редактировать";
            ClearFields();

            new ChoiseForm().Show();
            this.Close();
        }

        private void AddRemoveForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бухгалетрияDataSet.Бухгалтерия". При необходимости она может быть перемещена или удалена.
            this.бухгалтерияTableAdapter.Fill(this.бухгалетрияDataSet.Бухгалтерия);
            LoadDataIntoGrid();

        }

        private void btnAddInf_Click(object sender, EventArgs e)
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Users\alexg\OneDrive\Рабочий стол\Практическая 19\Аптека\Бухгалетрия.accdb"";";

            // Проверка заполненности полей (опционально)
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // В начале btnAddInf_Click, после проверки пустоты:
            if (isEditing)
            {
                MessageBox.Show("Завершите редактирование перед добавлением новой записи.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Попытка преобразовать "Общую сумму" в число
            if (!decimal.TryParse(textBox5.Text, out decimal summa))
            {
                MessageBox.Show("Поле 'Общая сумма' должно содержать число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "INSERT INTO Бухгалтерия ([№ пункта], [Дата перечисления], [Название], [Адрес], [Комерческая], [Общая сумма]) " +
                           "VALUES (?, ?, ?, ?, ?, ?)";

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        // Параметры в том же порядке, что и в VALUES
                        command.Parameters.AddWithValue("@punkt", textBox1.Text); // или int, если автоинкремент — тогда уберите это поле
                        command.Parameters.AddWithValue("@data", dateTimePicker1.Value.Date);
                        command.Parameters.AddWithValue("@nazvanie", textBox2.Text);
                        command.Parameters.AddWithValue("@adres", textBox3.Text);
                        command.Parameters.AddWithValue("@komercheskaya", textBox4.Text);
                        command.Parameters.AddWithValue("@summa", summa);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                // Обновляем dataGridView1
                LoadDataIntoGrid();

                // Очистка полей после добавления (опционально)
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                dateTimePicker1.Value = DateTime.Now;

                MessageBox.Show("Запись успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении записи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataIntoGrid()
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Users\alexg\OneDrive\Рабочий стол\Практическая 19\Аптека\Бухгалетрия.accdb"";";
            string query = "SELECT [№ пункта], [Дата перечисления], [Название], [Адрес], [Комерческая], [Общая сумма] FROM Бухгалтерия";

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Получаем выбранную строку
            var selectedRow = dataGridView1.SelectedRows;
            if (selectedRow.Count > 0 && selectedRow[0].Cells.Count > 0)
            {
                // Используем индекс столбца 0 вместо имени (№ пункта — первый столбец)
                string id = selectedRow[0].Cells[0].Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Выбранная запись не имеет ID.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult result = MessageBox.Show(
                    $"Вы действительно хотите удалить запись № {id}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Удаляем запись
                    DeleteRecord(id);
                    // Перезагружаем сетку
                    LoadDataIntoGrid();
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите запись для удаления.", "Ошибка выбора", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteRecord(string id)
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Users\alexg\OneDrive\Рабочий стол\Практическая 19\Аптека\Бухгалетрия.accdb"";";
            string deleteQuery = "DELETE FROM Бухгалтерия WHERE [№ пункта]=@id";

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    using (OleDbCommand cmd = new OleDbCommand(deleteQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(id));

                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении записи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            isEditing = false;
            editingId = -1;
            btnReplace.Text = "Редактировать";
            ClearFields();

            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Введите текст для поиска в TextBox6.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string searchText = textBox6.Text.Trim();
            int foundCount = 0;
            int firstFoundIndex = -1; // Для прокрутки к первой найденной строке

            // Очищаем предыдущее выделение
            dataGridView1.ClearSelection();

            // Перебираем все строки в DataGridView (исключая заголовок)
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow) // Пропускаем "новую строку" в конце, если она есть
                {
                    // Проверяем столбец "Название" (индекс 2, так как столбцы: 0=№ пункта, 1=Дата, 2=Название)
                    var nazvanieCell = row.Cells[2];
                    if (nazvanieCell.Value != null &&
                        nazvanieCell.Value.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        row.Selected = true; // Выделяем строку
                        foundCount++;

                        // Запоминаем индекс первой найденной строки
                        if (firstFoundIndex == -1)
                        {
                            firstFoundIndex = row.Index;
                        }
                    }
                }
            }

            // Прокручиваем к первой найденной строке, если она есть
            if (firstFoundIndex != -1)
            {
                dataGridView1.CurrentCell = dataGridView1.Rows[firstFoundIndex].Cells[0]; // Фокус на первую ячейку
                dataGridView1.FirstDisplayedScrollingRowIndex = firstFoundIndex; // Прокрутка
                MessageBox.Show($"Найдено {foundCount} записей(ей). Они выделены.", "Поиск завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Записи не найдены.", "Поиск завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            if (!isEditing)
            {
                // Режим: Начать редактирование (заполнить поля текущей строкой)
                var selectedRow = dataGridView1.SelectedRows;
                if (selectedRow.Count > 0)
                {
                    try
                    {
                        // Получаем значения из выбранной строки (индексы столбцов)
                        editingId = Convert.ToInt32(selectedRow[0].Cells[0].Value); // № пункта (ID)
                        textBox1.Text = selectedRow[0].Cells[0].Value?.ToString() ?? ""; // № пункта
                        dateTimePicker1.Value = Convert.ToDateTime(selectedRow[0].Cells[1].Value); // Дата
                        textBox2.Text = selectedRow[0].Cells[2].Value?.ToString() ?? ""; // Название
                        textBox3.Text = selectedRow[0].Cells[3].Value?.ToString() ?? ""; // Адрес
                        textBox4.Text = selectedRow[0].Cells[4].Value?.ToString() ?? ""; // Комерческая
                        textBox5.Text = selectedRow[0].Cells[5].Value?.ToString() ?? ""; // Общая сумма

                        // Переключаем в режим редактирования
                        isEditing = true;
                        btnReplace.Text = "Сохранить изменения"; // Измените текст на ваш (например, "Update")

                        // Опционально: заблокировать поле № пункта (ID не меняем)
                        textBox1.ReadOnly = true;

                        MessageBox.Show("Поля заполнены для редактирования. Измените нужные данные, нажмите 'Сохранить изменения' и нажмите 'Обновить таблицу'.",
                                        "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке данных для редактирования: {ex.Message}",
                                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        editingId = -1;
                    }
                }
                else
                {
                    MessageBox.Show("Сначала выберите запись для редактирования.",
                                    "Ошибка выбора", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                // Режим: Сохранить изменения (обновить запись в БД)
                if (editingId == -1)
                {
                    MessageBox.Show("Нет записи для обновления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Проверка заполненности (можно ослабить, чтобы позволить пустые для "по отдельности", но для безопасности проверяем все)
                if (string.IsNullOrWhiteSpace(textBox2.Text) || // Название обязательно, например
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Заполните обязательные поля (Название, Адрес, Комерческая).",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Проверка "Общая сумма" на число (если изменяется)
                if (!decimal.TryParse(textBox5.Text, out decimal summa))
                {
                    MessageBox.Show("Поле 'Общая сумма' должно содержать число.",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Users\alexg\OneDrive\Рабочий стол\Практическая 19\Аптека\Бухгалетрия.accdb"";";

                string updateQuery = @"UPDATE Бухгалтерия 
                               SET [Дата перечисления] = ?, [Название] = ?, [Адрес] = ?, [Комерческая] = ?, [Общая сумма] = ? 
                               WHERE [№ пункта] = ?";

                try
                {
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        using (OleDbCommand command = new OleDbCommand(updateQuery, connection))
                        {
                            // Параметры (№ пункта в конце для WHERE)
                            command.Parameters.AddWithValue("@data", dateTimePicker1.Value.Date);
                            command.Parameters.AddWithValue("@nazvanie", textBox2.Text);
                            command.Parameters.AddWithValue("@adres", textBox3.Text);
                            command.Parameters.AddWithValue("@komercheskaya", textBox4.Text);
                            command.Parameters.AddWithValue("@summa", summa);
                            command.Parameters.AddWithValue("@punkt", editingId); // WHERE

                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                // Обновляем dataGridView1
                                LoadDataIntoGrid();

                                // Очистка и выход из режима редактирования
                                ClearFields();
                                isEditing = false;
                                editingId = -1;
                                btnReplace.Text = "Редактировать"; // Вернуть исходный текст
                                textBox1.ReadOnly = false; // Разблокировать, если нужно

                                MessageBox.Show("Запись успешно обновлена!",
                                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Запись не найдена для обновления.",
                                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении записи: {ex.Message}",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            dateTimePicker1.Value = DateTime.Now;
            textBox1.ReadOnly = false; // Если блокировали
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                // Перезагружаем данные из БД
                LoadDataIntoGrid();

                // Опционально: очищаем выделение и поиск для "чистого" вида
                dataGridView1.ClearSelection();
                if (!string.IsNullOrEmpty(textBox6.Text))
                {
                    textBox6.Clear(); // Снимаем поиск, если был введён текст
                }

                // Опционально: сообщение об успехе
                MessageBox.Show("Таблица успешно обновлена из базы данных.",
                                "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении таблицы: {ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}

