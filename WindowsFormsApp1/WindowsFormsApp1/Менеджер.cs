using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Менеджер : Form
    {
        public Менеджер()
        {
            InitializeComponent();
        }

        private void партнерыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.партнерыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Вещикова_УП_02_01DataSet);

        }

        private void Менеджер_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Продукция_для_заявки". При необходимости она может быть перемещена или удалена.
            this.продукция_для_заявкиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Продукция_для_заявки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Материалы_для_продукции". При необходимости она может быть перемещена или удалена.
            this.материалы_для_продукцииTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Материалы_для_продукции);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Поставки". При необходимости она может быть перемещена или удалена.
            this.поставкиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Поставщики". При необходимости она может быть перемещена или удалена.
            this.поставщикиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Поставщики);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Продукция". При необходимости она может быть перемещена или удалена.
            this.продукцияTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Продукция);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Заявки". При необходимости она может быть перемещена или удалена.
            this.заявкиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Заявки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Партнеры". При необходимости она может быть перемещена или удалена.
            this.партнерыTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Партнеры);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //Экспорт
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToCsv(_Вещикова_УП_02_01DataSet.Заявки, "Отчётность");
        }

        //Общий метод экспорта
        private void ExportToCsv(DataTable dataTable, string defaultFileName)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Заголовки
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        sb.Append(column.ColumnName + ";");
                    }
                    sb.AppendLine();

                    // Данные
                    foreach (DataRow row in dataTable.Rows)
                    {
                        foreach (var item in row.ItemArray)
                        {
                            sb.Append(item.ToString() + ";");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Экспорт завершен успешно!", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
