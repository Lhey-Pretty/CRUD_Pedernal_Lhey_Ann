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
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
        }

        private ParkingRecordManager recordManager = new ParkingRecordManager();
        private MySqlConnection con = new MySqlConnection(
                "server=127.0.0.1;port=3309;uid=root;pwd=@lhey_ann123;database=parkingdb;"
            );


        private void Report_Load(object sender, EventArgs e)
        {
            recordManager.LoadParkingRecords(dataGridView1);
        }




        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                recordManager.LoadParkingRecords(dataGridView1);
                lblCount.Text = "";
                return;
            }

            try
            {
                con.Open();
                string query = @"
            SELECT Date, Name, PlateNo, VehicleType, Area, SlotNo, Remark 
            FROM ParkingRecords 
            WHERE LOWER(Name) LIKE @kw 
               OR LOWER(PlateNo) LIKE @kw 
               OR LOWER(VehicleType) LIKE @kw
       OR LOWER(strftime('%B', Date)) LIKE @kw
OR LOWER(Date) LIKE @kw";

                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;


                    dataGridView1.Columns["VehicleType"].HeaderText = "Vehicle Type";
                    dataGridView1.Columns["PlateNo"].HeaderText = "Plate Number";
                    dataGridView1.Columns["SlotNo"].HeaderText = "Slot Number";


                    int count = dt.Rows.Count;


                    string[] vehicleTypes = { "suv", "motorcycle", "tricycle" };
                    if (vehicleTypes.Contains(keyword))
                    {
                        lblCount.Text = $"Total {keyword.ToUpper()}s parked: {count}";
                    }
                    else
                    {
                        lblCount.Text = $"Results found: {count}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching records: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No records to export.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = "ParkingRecords_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();


                    string[] columnNames = dataGridView1.Columns
                        .Cast<DataGridViewColumn>()
                        .Select(col => col.HeaderText)
                        .ToArray();
                    sb.AppendLine(string.Join(",", columnNames));


                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string[] cells = row.Cells
                                .Cast<DataGridViewCell>()
                                .Select(cell => "\"" + cell.Value?.ToString().Replace("\"", "\"\"") + "\"")
                                .ToArray();
                            sb.AppendLine(string.Join(",", cells));
                        }
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Export successful!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                recordManager.LoadParkingRecords(dataGridView1);
                return;
            }

            try
            {
                con.Open();
                string query = @"
            SELECT Date, Name, PlateNo, VehicleType, Area, SlotNo, Remark 
            FROM ParkingRecords 
            WHERE LOWER(Name) LIKE @kw 
            OR LOWER(PlateNo) LIKE @kw 
            OR LOWER(VehicleType) LIKE @kw
           OR LOWER(DATE_FORMAT(Date, '%M')) LIKE @kw
            OR LOWER(Date) LIKE @kw";

                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    dataGridView1.Columns["VehicleType"].HeaderText = "Vehicle Type";
                    dataGridView1.Columns["PlateNo"].HeaderText = "Plate Number";
                    dataGridView1.Columns["SlotNo"].HeaderText = "Slot Number";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while filtering: " + ex.Message);
            }
            finally
            {
                con.Close();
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

        private void btnUpdateRemark_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string plate = row.Cells["PlateNo"].Value?.ToString();
                    string remark = row.Cells["Remark"].Value?.ToString();

                    if (!string.IsNullOrEmpty(plate))
                    {
                        using (MySqlCommand cmd = new MySqlCommand(
                        "UPDATE ParkingRecords SET Remark = @remark WHERE PlateNo = @plate", con))
                        {
                            cmd.Parameters.AddWithValue("@remark", remark);
                            cmd.Parameters.AddWithValue("@plate", plate);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Remarks successfully saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving remarks: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
              
                string plateNo = dataGridView1.SelectedRows[0].Cells["PlateNo"].Value?.ToString();

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this record?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes && !string.IsNullOrEmpty(plateNo))
                {
                    try
                    {
                        con.Open();
                       using (MySqlCommand cmd = new MySqlCommand("DELETE FROM ParkingRecords WHERE PlateNo = @plate", con))
                        {
                            cmd.Parameters.AddWithValue("@plate", plateNo);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        dataGridView1.ClearSelection();

                        recordManager.LoadParkingRecords(dataGridView1);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting record: " + ex.Message);
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            recordManager.LoadParkingRecords(dataGridView1);
            MessageBox.Show("Table refreshed!", "Refreshed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
