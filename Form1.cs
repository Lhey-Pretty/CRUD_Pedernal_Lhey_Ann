using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace ParkingSystem_Final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        }
        public static string UserRole = "";
        private void btnStudent_Click(object sender, EventArgs e)
        {
            this.Hide();
            LogInForm login = new LogInForm();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            UserRole = "Admin"; 
            Report report = new Report();
            report.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            StudentForm student = new StudentForm();
            student.Show();
        }

        private void btnParkingInfo_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();  
        }

        

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            StudentForm form = new StudentForm();
            form.Show();
        }

        private void btnParkingInfo_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}