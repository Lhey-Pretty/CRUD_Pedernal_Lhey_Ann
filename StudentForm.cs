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
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            cbType.Items.Add("Motorcycle");
            cbType.Items.Add("SUV");
            cbType.Items.Add("Tricycle");   
           
           
        }

        

        private void btnProceed_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
     string.IsNullOrWhiteSpace(txtPlate.Text) ||
     cbType.SelectedIndex == -1 ||
     cbArea.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            string selectedArea = cbArea.SelectedItem.ToString();

        

            if (selectedArea == "Front of FI Building")
            {
                FIBuilding fi = new FIBuilding();
                fi.UserName = txtName.Text;
                fi.PlateNumber = txtPlate.Text;
                fi.VehicleType = cbType.SelectedItem.ToString();
                fi.Area = cbArea.SelectedItem.ToString();
                fi.Show();
            }
            else if(selectedArea == "Near Entrance")
            {
                Form2 form2 = new Form2();
                form2.UserName = txtName.Text;
                form2.PlateNumber = txtPlate.Text;
                form2.VehicleType = cbType.SelectedItem.ToString();
                form2.Area = cbArea.SelectedItem.ToString();

                form2.Show();   
            }
            else if(selectedArea == "Front of Hostel")
            {
                Hostel hostel = new Hostel();
                hostel.UserName = txtName.Text;
                hostel.PlateNumber = txtPlate.Text;
                hostel.VehicleType = cbType.SelectedItem.ToString();
                hostel.Area = cbArea.SelectedItem.ToString();

                hostel.Show();

            }
            else if (selectedArea == "Front of BFAR Building")
            {
                BFAR bfar = new BFAR();
                bfar.UserName = txtName.Text;
                bfar.PlateNumber = txtPlate.Text;
                bfar.VehicleType = cbType.SelectedItem.ToString();
                bfar.Area = cbArea.SelectedItem.ToString();

                bfar.Show();

            }
            else
            {
                Oval oval = new Oval();
                oval.UserName = txtName.Text;
                oval.PlateNumber = txtPlate.Text;
                oval.VehicleType = cbType.SelectedItem.ToString();
                oval.Area = cbArea.SelectedItem.ToString();

                oval.Show();
            }
        }

        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbArea.Items.Clear();

            if (cbType.SelectedItem != null && cbType.SelectedItem.ToString() == "Motorcycle")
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



          
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();

        }

        private void Exit_Click_1(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            StudentForm studentform = new StudentForm();
            studentform.Show();
        }

        private void btnParkingInfo_Click(object sender, EventArgs e)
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
