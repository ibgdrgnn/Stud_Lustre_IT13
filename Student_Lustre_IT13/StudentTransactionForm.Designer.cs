using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Student_Lustre_IT13
{
    public partial class StudentTransactionForm : Form
    {
        // Connection string - UPDATE THIS with your SQL Server details
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DB_Student_Lustre_IT13;Integrated Security=True";

        public StudentTransactionForm()
        {
            InitializeComponent();
            LoadStudentData();
        }

        // Override OnLoad to handle when form is shown in MainForm
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Reload data when form is displayed
            LoadStudentData();
        }

        // CREATE - Add Student
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"INSERT INTO tblStudents (StudentID, FirstName, LastName, Course, YearLevel, Email, ContactNumber, EnrollmentDate) 
                                       VALUES (@StudentID, @FirstName, @LastName, @Course, @YearLevel, @Email, @ContactNumber, @EnrollmentDate)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                            cmd.Parameters.AddWithValue("@Course", cmbCourse.Text);
                            cmd.Parameters.AddWithValue("@YearLevel", cmbYearLevel.Text);
                            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                            cmd.Parameters.AddWithValue("@EnrollmentDate", dtpEnrollmentDate.Value);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadStudentData();
                            ClearFields();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // READ - Load All Students
        private void LoadStudentData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM tblStudents ORDER BY StudentID";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvStudents.DataSource = dt;

                    // Format DataGridView
                    dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvStudents.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE - Update Student
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"UPDATE tblStudents SET 
                                       FirstName = @FirstName, 
                                       LastName = @LastName, 
                                       Course = @Course, 
                                       YearLevel = @YearLevel, 
                                       Email = @Email, 
                                       ContactNumber = @ContactNumber, 
                                       EnrollmentDate = @EnrollmentDate 
                                       WHERE StudentID = @StudentID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                            cmd.Parameters.AddWithValue("@Course", cmbCourse.Text);
                            cmd.Parameters.AddWithValue("@YearLevel", cmbYearLevel.Text);
                            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                            cmd.Parameters.AddWithValue("@EnrollmentDate", dtpEnrollmentDate.Value);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadStudentData();
                                ClearFields();
                            }
                            else
                            {
                                MessageBox.Show("Student ID not found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE - Delete Student
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text))
                {
                    MessageBox.Show("Please enter Student ID to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM tblStudents WHERE StudentID = @StudentID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadStudentData();
                                ClearFields();
                            }
                            else
                            {
                                MessageBox.Show("Student ID not found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SEARCH - Search Student
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadStudentData();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT * FROM tblStudents 
                                   WHERE StudentID LIKE @Search 
                                   OR FirstName LIKE @Search 
                                   OR LastName LIKE @Search 
                                   OR Course LIKE @Search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvStudents.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No records found!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // VIEW ALL - Reload all data
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadStudentData();
            txtSearch.Clear();
        }

        // CLEAR - Clear all input fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Helper method to clear all fields
        private void ClearFields()
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtContactNumber.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbYearLevel.SelectedIndex = -1;
            dtpEnrollmentDate.Value = DateTime.Now;
            txtStudentID.Focus();
        }

        // Validate input fields
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please enter Student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter First Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Last Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }

            if (cmbCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Course.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCourse.Focus();
                return false;
            }

            if (cmbYearLevel.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Year Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbYearLevel.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter Email Address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please enter Contact Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNumber.Focus();
                return false;
            }

            return true;
        }

        // When user clicks on a row in DataGridView, populate the fields
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                    txtStudentID.Text = row.Cells["StudentID"].Value.ToString();
                    txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                    txtLastName.Text = row.Cells["LastName"].Value.ToString();
                    cmbCourse.Text = row.Cells["Course"].Value.ToString();
                    cmbYearLevel.Text = row.Cells["YearLevel"].Value.ToString();
                    txtEmail.Text = row.Cells["Email"].Value.ToString();
                    txtContactNumber.Text = row.Cells["ContactNumber"].Value.ToString();
                    dtpEnrollmentDate.Value = Convert.ToDateTime(row.Cells["EnrollmentDate"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}