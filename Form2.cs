using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Guna.UI2.WinForms;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using MySql.Data.MySqlClient;


namespace ParkingSystem_Final
{
    public partial class Form2 : Form
    {
        public string UserName;
        public string PlateNumber;
        public string VehicleType;
        public string Area;
        public string Slot;


        private string connectionString = "server=127.0.0.1;port=3309;uid=root;pwd=@lhey_ann123;database=parkingdb;";


        public Form2()
        {
            InitializeComponent();
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                lblName.Text = "Name: " + UserName;
                lblPlate.Text = "Plate: " + PlateNumber;
                lblType.Text = "Vehicle Type: " + VehicleType;
                lblArea.Text = "Area: " + Area;
                lblDate.Text = "Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

               
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Guna2CircleButton btn)
                    {
                        btn.FillColor = Color.SteelBlue;
                        btn.Enabled = true;
                        btn.Click -= SlotBtn_Click;
                        btn.Click += SlotBtn_Click;
                    }
                }

               
                List<string> takenSlots = GetTakenSlotsFromDB();    

                
                foreach (var slot in takenSlots)
                {
                    foreach (Control ctrl in this.Controls)
                    {
                        if (ctrl is Guna2CircleButton btn && btn.Text == slot)
                        {
                            btn.FillColor = Color.DimGray;
                            btn.Enabled = false;
                            break;
                        }
                    }
                }

                lblAvailableSlots.Text = "Available: " + CountAvailable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during form loading.\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetTakenSlotsFromDB()
        {
            List<string> taken = new List<string>();
            using (var con = new MySqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT SlotNo FROM ParkingRecords";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            taken.Add(reader["SlotNo"].ToString()); 
                        }
                    }
                }
            }
            return taken;
        }
       
        private void SlotBtn_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (sender is Guna2CircleButton btn)
                {
                    if (btn.FillColor == Color.SteelBlue)
                    {
                        btn.FillColor = Color.DimGray;
                        btn.Enabled = false;

                        Slot = btn.Text;
                        lblSpot.Text = "Slot: " + Slot;
                        lblAvailableSlots.Text = "Available: " + CountAvailable();


                        using (var con = new MySqlConnection(connectionString))
                        {
                            con.Open();
                            string sql = "INSERT INTO ParkingRecords (Date, Name, PlateNo, VehicleType, Area, SlotNo, Remark) " +
                                         "VALUES (@date, @name, @plate, @vehicle, @area, @slot, @remark)";
                            using (var cmd = new MySqlCommand(sql, con))
                            {
                                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                                cmd.Parameters.AddWithValue("@name", UserName);
                                cmd.Parameters.AddWithValue("@plate", PlateNumber);
                                cmd.Parameters.AddWithValue("@vehicle", VehicleType);
                                cmd.Parameters.AddWithValue("@area", Area);
                                cmd.Parameters.AddWithValue("@slot", Slot);
                                cmd.Parameters.AddWithValue("@remark", "");

                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show($"Slot {Slot} successfully reserved!\nReturning to main screen...",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form1 form1 = new Form1();
                        form1.Show();
                            
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("This spot is already taken.",
                            "Slot Occupied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while selecting the slot.\n" + ex.Message,
                    "Slot Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
        
        


        private int CountAvailable()
        {
            try
            {
                return this.Controls.OfType<Guna2CircleButton>()
                    .Count(btn => btn.FillColor == Color.SteelBlue);
            }
            catch
            {
                return 0;
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            LogInForm login = new LogInForm();
            login.Show();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
           Form1 form1 = new Form1();
            form1.Show();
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

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
