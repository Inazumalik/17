using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        DataBase dataBase = new DataBase();
        public LoginForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var loginUser = textBox1.Text;
            var passUser = textBox2.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable dt = new DataTable();

            string querystring = $"SELECT id, роль, заблокирован FROM Пользователи WHERE логин = '{loginUser}' AND пароль = '{passUser}'";

            SqlCommand command = new SqlCommand(querystring, dataBase.getConnection());

            adapter.SelectCommand = command;
            adapter.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                string role = dt.Rows[0]["роль"].ToString();
                MainForm.CurrentRole = role;

                MessageBox.Show("Вы успешно авторизовались", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MainForm mn = new MainForm();
                mn.Show();
                Hide();

            }
            else
                MessageBox.Show("Выввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MainForm mn = new MainForm();
            mn.Show();
            Hide();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }




    }
}
