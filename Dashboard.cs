using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
namespace ParkingSystem_Final
{
    public partial class Dashboard : Form
    {
        private string connectionString = "server=127.0.0.1;port=3309;uid=root;pwd=@lhey_ann123;database=parkingdb;";


        public Dashboard()
        {
            InitializeComponent();
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        }

     
       
        private void Dashboard_Load(object sender, EventArgs e)
        {
            cbType.Items.Add("Motorcycle");
            cbType.Items.Add("SUV");
            cbType.Items.Add("Tricycle");
          

        }

        private void cbVehicleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbArea.Items.Clear();

            if (cbType.SelectedItem != null && cbType.SelectedItem.ToString() == "Motorcycle")
            {
                cbArea.Items.Add("Near Entrance");
                cbArea.Items.Add("Front of FI Building");
            }
            else if (cbType.SelectedItem != null && cbType.SelectedItem.ToString() == "Tricycle")
            {
                cbArea.Items.Add("Side of Oval");
            }
            else
            {
                cbArea.Items.Add("Front of Hostel");
                cbArea.Items.Add("Front of BFAR Building");
              
            }
        }
       
        private void Exit_Click(object sender, EventArgs e)
        {
            StudentForm frm = new StudentForm();
            frm.Show();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string vehicleType = cbType.Text;
            string area = cbArea.Text;
            int totalSlots = 0;

            if (vehicleType == "Motorcycle")
            {
                if (area == "Near Entrance") totalSlots = 80;
                else if (area == "Front of FI Building") totalSlots = 40;
            }
            else if (vehicleType == "Tricycle")
            {
                if (area == "Side of Oval") totalSlots = 40;
            }
            else if (vehicleType == "SUV")
            {
                if (area == "Front of Hostel") totalSlots = 4;
                else if (area == "Front of BFAR Building") totalSlots = 4;
            }
            else
            {
                MessageBox.Show("Invalid area or vehicle type selected.");
                return;
            }

            int occupied = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM ParkingRecords WHERE VehicleType = @VehicleType AND Area = @Area";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleType", vehicleType);
                    cmd.Parameters.AddWithValue("@Area", area);
                    occupied = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            int available = totalSlots - occupied;
            if (available < 0) available = 0;

            chartMotor.Series.Clear();
            chartMotor.Legends.Clear();

            Series series = new Series($"{vehicleType} Slots - {area}");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;

            series.Points.AddXY("Occupied", occupied);
            series.Points.AddXY("Available", available);

            series.Points[0].Color = Color.DimGray;
            series.Points[1].Color = Color.SteelBlue;

            chartMotor.Series.Add(series);
            chartMotor.Legends.Add(new Legend("Legend"));

            lblTotal.Text = totalSlots.ToString();
            lblOccupied.Text = occupied.ToString();
            lblAvailable.Text = available.ToString();

        }

        private void Exit_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            StudentForm form = new StudentForm();
            form.Show();
        }

        private void btnParkingInfo_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
        }

        private void gunaShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
