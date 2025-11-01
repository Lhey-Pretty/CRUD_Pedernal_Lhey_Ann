using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Dapper.SqlBuilder;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ParkingSystem_Final
{
    public partial class LogInForm : Form
    {
        private string retrievedName = "";
        private string connectionString = "server=127.0.0.1;port=3309;uid=root;pwd=@lhey_ann123;database=parkingdb;";


        public LogInForm()
        {
            InitializeComponent();
            this.Load += LogInForm_Load;
        }

        private void txtPlateNum_Leave(object sender, EventArgs e)
        {
            string plateNumber = txtPlateNum.Text.Trim();
            if (string.IsNullOrEmpty(plateNumber)) return;

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Name, VehicleType, Area FROM ParkingRecords WHERE PlateNo = @PlateNumber LIMIT 1";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PlateNumber", plateNumber);  

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                retrievedName = reader["Name"].ToString(); 
                                string vehicleType = reader["VehicleType"].ToString();
                                string area = reader["Area"].ToString();

                                txtName.Text = retrievedName; 
                                cbType.SelectedItem = vehicleType;
                                PopulateAreaDropdown(vehicleType);
                                cbArea.SelectedItem = area;


                                MessageBox.Show($"Plate number found. Are you sure you are {retrievedName} with a plate number {plateNumber}?");
                            }
                            else
                            {
                                MessageBox.Show("Please register first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                StudentForm studentForm = new StudentForm();
                                studentForm.Show();

                                this.Hide();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void PopulateAreaDropdown(string vehicleType)
        {
            cbArea.Items.Clear();

            if (vehicleType == "Motorcycle")
            {
                cbArea.Items.Add("Near Entrance");
                cbArea.Items.Add("Front of FI Building");
            }
            else if (cbType.SelectedItem != null &&
              (cbType.SelectedItem.ToString() == "SUV"))
            {
                cbArea.Items.Add("Front of Hostel");
                cbArea.Items.Add("Front of BFAR Building");

            }
            else
            {
                cbArea.Items.Add("Side of Oval");
            }

            cbArea.SelectedIndex = -1;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
        }

        private void LogInForm_Load(object sender, EventArgs e)
        {
            cbType.Items.Clear();
            cbType.Items.Add("Motorcycle");
            cbType.Items.Add("SUV");
            cbType.Items.Add("Tricycle");
        

            cbType.SelectedIndex = -1; 
            cbArea.Items.Clear();
        }

        private void btnPark_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlateNum.Text) ||
        cbType.SelectedIndex == -1 ||
        cbArea.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            string selectedArea = cbArea.SelectedItem.ToString();
            Form slotForm = null;

            if (selectedArea == "Front of FI Building")
                slotForm = new FIBuilding();
            else if (selectedArea == "Near Entrance")
                slotForm = new Form2();
            else if (selectedArea == "Front of Hostel")
                slotForm = new Hostel();
            else if (selectedArea == "Front of BFAR Building")
                slotForm = new BFAR();
            else
                slotForm = new Oval();

           
            dynamic dynamicForm = slotForm;
            dynamicForm.PlateNumber = txtPlateNum.Text;
            dynamicForm.VehicleType = cbType.SelectedItem.ToString();
            dynamicForm.Area = cbArea.SelectedItem.ToString();
            dynamicForm.UserName = retrievedName; 

           
            slotForm.Show();
        }
    


        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbType.SelectedItem != null)
            {
                PopulateAreaDropdown(cbType.SelectedItem.ToString());
            }

        }

        private void Exit_Click(object sender, EventArgs e)
        {
            LogInForm login = new LogInForm();
            login.Show();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
        }

        private void btnParkingInfo_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
        }

        private void txtPlateNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
