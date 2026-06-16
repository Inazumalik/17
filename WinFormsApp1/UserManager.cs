using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UserManager : Form
    {
        DataBase dataBase = new DataBase();

        public UserManager()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Load += UserManager_Load;
        }

        private void UserManager_Load(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void LoadUsersData()
        {
            string query = "SELECT id, логин, пароль, роль, заблокирован FROM Пользователи";
            SqlDataAdapter adapter = new SqlDataAdapter(query, dataBase.getConnection());
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm();
            mf.Show();
            Hide();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            DialogResult di = MessageBox.Show("Точно удалить?", "Внимание", MessageBoxButtons.YesNo);

            if (di == DialogResult.Yes)
            {
                string sql = "DELETE FROM Пользователи WHERE id = " + id;
                SqlCommand cmd = new SqlCommand(sql, dataBase.getConnection());
                dataBase.openconnection();
                cmd.ExecuteNonQuery();
                dataBase.closeconnection();
                LoadUsersData();
                MessageBox.Show("Готово");

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
