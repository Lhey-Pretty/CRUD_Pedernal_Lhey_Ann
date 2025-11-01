using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace ParkingSystem_Final
{
    public class ParkingRecordManager
    {
        private string connectionString = "server=127.0.0.1;port=3309;uid=root;pwd=@lhey_ann123;database=parkingdb;";



        public void LoadParkingRecords(DataGridView grid)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
                try
            {
                con.Open();
                string query = "SELECT Date, Name, PlateNo, VehicleType, Area, SlotNo, Remark FROM ParkingRecords";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                grid.DataSource = dt;

                
                if (grid.Columns.Contains("VehicleType"))
                    grid.Columns["VehicleType"].HeaderText = "Vehicle Type";

                if (grid.Columns.Contains("PlateNo"))
                    grid.Columns["PlateNo"].HeaderText = "Plate Number";

                if (grid.Columns.Contains("SlotNo"))
                    grid.Columns["SlotNo"].HeaderText = "Slot Number";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        
        }
    }

}

