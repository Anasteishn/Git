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
    public partial class Авторизация : Form
    {
        public Авторизация()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            if (login == "admin" && password == "admin")
            {
                // Вход для администратора
                Админ adminForm = new Админ();
                adminForm.ShowDialog();
            }
            else if (login == "manager" && password == "manager123")
            {
                // Вход для менеджера
                Менеджер managerForm = new Менеджер();
                managerForm.ShowDialog();
            }
            else
                MessageBox.Show("Неправильный логин или пароль", "Ошибка входа",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
