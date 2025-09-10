using System;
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
    public partial class Админ : Form
    {
        public Админ()
        {
            InitializeComponent();
        }

        private void сотрудникиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.сотрудникиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._Вещикова_УП_02_01DataSet);

        }

        private void Админ_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Продукция". При необходимости она может быть перемещена или удалена.
            this.продукцияTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Продукция);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Поставки". При необходимости она может быть перемещена или удалена.
            this.поставкиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Поставщики". При необходимости она может быть перемещена или удалена.
            this.поставщикиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Поставщики);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "_Вещикова_УП_02_01DataSet.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this._Вещикова_УП_02_01DataSet.Сотрудники);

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
    }
}
