using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Student_Lustre_IT13
{
    public partial class CourseEnrollmentForm : Form
    {
        // Connection string
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DB_Student_Lustre_IT13;Integrated Security=True";

        public CourseEnrollmentForm()
        {
            InitializeComponent();
        }

        // Form Load Event
        private void CourseEnrollmentForm_Load(object sender, EventArgs e)
        {
            LoadEnrollmentData();
            LoadStudentIDs();
            LoadCourseCodes();
        }

        // Load Student IDs into ComboBox
        private void LoadStudentIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT StudentID FROM tblStudents ORDER BY StudentID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cmbStudentID.Items.Clear();
                    while (reader.Read())
                    {
                        cmbStudentID.Items.Add(reader["StudentID"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load Course Codes into ComboBox
        private void LoadCourseCodes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT CourseCode, CourseName, CurrentEnrolled, MaxStudents FROM tblCourses ORDER BY CourseCode";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cmbCourseCode.Items.Clear();
                    while (reader.Read())
                    {
                        string courseInfo = reader["CourseCode"].ToString() + " - " + reader["CourseName"].ToString() +
                                          " (" + reader["CurrentEnrolled"].ToString() + "/" + reader["MaxStudents"].ToString() + ")";
                        cmbCourseCode.Items.Add(courseInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CREATE - Add Enrollment
        private void btnEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // Extract course code from combo box selection
                        string courseCode = cmbCourseCode.Text.Split('-')[0].Trim();

                        // Check if student is already enrolled in this course
                        string checkQuery = "SELECT COUNT(*) FROM tblEnrollments WHERE StudentID = @StudentID AND CourseCode = @CourseCode AND Status = 'Enrolled'";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@StudentID", cmbStudentID.Text);
                        checkCmd.Parameters.AddWithValue("@CourseCode", courseCode);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Student is already enrolled in this course!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Check course capacity
                        string capacityQuery = "SELECT MaxStudents, CurrentEnrolled FROM tblCourses WHERE CourseCode = @CourseCode";
                        SqlCommand capacityCmd = new SqlCommand(capacityQuery, conn);
                        capacityCmd.Parameters.AddWithValue("@CourseCode", courseCode);
                        SqlDataReader reader = capacityCmd.ExecuteReader();

                        if (reader.Read())
                        {
                            int maxStudents = Convert.ToInt32(reader["MaxStudents"]);
                            int currentEnrolled = Convert.ToInt32(reader["CurrentEnrolled"]);

                            if (currentEnrolled >= maxStudents)
                            {
                                MessageBox.Show("Course is already full!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                reader.Close();
                                return;
                            }
                        }
                        reader.Close();

                        // Insert enrollment
                        string query = @"INSERT INTO tblEnrollments (StudentID, CourseCode, EnrollmentDate, Semester, SchoolYear, Status) 
                                       VALUES (@StudentID, @CourseCode, @EnrollmentDate, @Semester, @SchoolYear, @Status);
                                       UPDATE tblCourses SET CurrentEnrolled = CurrentEnrolled + 1 WHERE CourseCode = @CourseCode";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@StudentID", cmbStudentID.Text);
                            cmd.Parameters.AddWithValue("@CourseCode", courseCode);
                            cmd.Parameters.AddWithValue("@EnrollmentDate", dtpEnrollmentDate.Value);
                            cmd.Parameters.AddWithValue("@Semester", cmbSemester.Text);
                            cmd.Parameters.AddWithValue("@SchoolYear", txtSchoolYear.Text.Trim());
                            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Enrollment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadEnrollmentData();
                            LoadCourseCodes();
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

        // READ - Load All Enrollments
        private void LoadEnrollmentData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM vw_EnrollmentDetails ORDER BY EnrollmentDate DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvEnrollments.DataSource = dt;

                    // Format DataGridView
                    dgvEnrollments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvEnrollments.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE - Update Enrollment
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEnrollmentID.Text))
                {
                    MessageBox.Show("Please select an enrollment to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE tblEnrollments SET 
                                   Status = @Status, 
                                   Grade = @Grade,
                                   DateModified = GETDATE()
                                   WHERE EnrollmentID = @EnrollmentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EnrollmentID", txtEnrollmentID.Text);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
                        cmd.Parameters.AddWithValue("@Grade", txtGrade.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Enrollment updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadEnrollmentData();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Enrollment ID not found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE - Drop Enrollment
        private void btnDrop_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEnrollmentID.Text))
                {
                    MessageBox.Show("Please select an enrollment to drop.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to drop this enrollment?", "Confirm Drop", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // Get course code before deletion
                        string getCourseQuery = "SELECT CourseCode FROM tblEnrollments WHERE EnrollmentID = @EnrollmentID";
                        SqlCommand getCourseCmd = new SqlCommand(getCourseQuery, conn);
                        getCourseCmd.Parameters.AddWithValue("@EnrollmentID", txtEnrollmentID.Text);
                        string courseCode = getCourseCmd.ExecuteScalar()?.ToString();

                        // Delete enrollment and update course count
                        string query = @"DELETE FROM tblEnrollments WHERE EnrollmentID = @EnrollmentID;
                                       UPDATE tblCourses SET CurrentEnrolled = CurrentEnrolled - 1 WHERE CourseCode = @CourseCode";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@EnrollmentID", txtEnrollmentID.Text);
                            cmd.Parameters.AddWithValue("@CourseCode", courseCode);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Enrollment dropped successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadEnrollmentData();
                                LoadCourseCodes();
                                ClearFields();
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

        // SEARCH - Search Enrollment
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadEnrollmentData();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT * FROM vw_EnrollmentDetails 
                                   WHERE StudentID LIKE @Search 
                                   OR StudentName LIKE @Search 
                                   OR CourseCode LIKE @Search 
                                   OR CourseName LIKE @Search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvEnrollments.DataSource = dt;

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

        // VIEW ALL
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadEnrollmentData();
            txtSearch.Clear();
        }

        // CLEAR
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Helper method to clear fields
        private void ClearFields()
        {
            txtEnrollmentID.Clear();
            cmbStudentID.SelectedIndex = -1;
            cmbCourseCode.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtSchoolYear.Clear();
            cmbStatus.SelectedIndex = -1;
            txtGrade.Clear();
            dtpEnrollmentDate.Value = DateTime.Now;
            cmbStudentID.Focus();
        }

        // Validate input
        private bool ValidateInput()
        {
            if (cmbStudentID.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStudentID.Focus();
                return false;
            }

            if (cmbCourseCode.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Course.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCourseCode.Focus();
                return false;
            }

            if (cmbSemester.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Semester.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSemester.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSchoolYear.Text))
            {
                MessageBox.Show("Please enter School Year.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSchoolYear.Focus();
                return false;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return false;
            }

            return true;
        }

        // When user clicks on a row in DataGridView
        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];
                    txtEnrollmentID.Text = row.Cells["EnrollmentID"].Value.ToString();
                    cmbStudentID.Text = row.Cells["StudentID"].Value.ToString();

                    // Set course code in combo box
                    string courseCode = row.Cells["CourseCode"].Value.ToString();
                    foreach (var item in cmbCourseCode.Items)
                    {
                        if (item.ToString().StartsWith(courseCode))
                        {
                            cmbCourseCode.Text = item.ToString();
                            break;
                        }
                    }

                    cmbSemester.Text = row.Cells["Semester"].Value.ToString();
                    txtSchoolYear.Text = row.Cells["SchoolYear"].Value.ToString();
                    dtpEnrollmentDate.Value = Convert.ToDateTime(row.Cells["EnrollmentDate"].Value);
                    cmbStatus.Text = row.Cells["Status"].Value.ToString();
                    txtGrade.Text = row.Cells["Grade"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}