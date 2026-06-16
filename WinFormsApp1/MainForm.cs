using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        public static string CurrentRole = "";

        public MainForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CurrentRole = "";
            LoginForm lf = new LoginForm();
            lf.Show();
            Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CurrentRole == "Администратор")
                button2.Visible = true;
            else
                button2.Visible = false;


            UserManager um = new UserManager();
            um.Show();
            Hide();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}