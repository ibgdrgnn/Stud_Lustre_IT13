using System;
using System.Drawing;
using System.Windows.Forms;

namespace Student_Lustre_IT13
{
    public partial class MainForm : Form
    {
        // Panels for content
        private Panel sidebarPanel;
        private Panel contentPanel;
        private Panel headerPanel;

        // Buttons for navigation
        private Button btnStudents;
        private Button btnEnrollments;
        private Button btnExit;

        // Forms
        private StudentTransactionForm studentForm;
        private CourseEnrollmentForm enrollmentForm;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadStudentForm(); // Load student form by default
        }

        private void InitializeCustomComponents()
        {
            // Form settings
            this.Text = "Student Management System";
            this.Size = new Size(1500, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header Panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = ColorTranslator.FromHtml("#2C3E50")
            };

            Label lblHeader = new Label
            {
                Text = "STUDENT MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(lblHeader);

            // Sidebar Panel
            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = ColorTranslator.FromHtml("#34495E")
            };

            // Sidebar Title
            Label lblSidebarTitle = new Label
            {
                Text = "NAVIGATION",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                Size = new Size(210, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            sidebarPanel.Controls.Add(lblSidebarTitle);

            // Student Transaction Button
            btnStudents = new Button
            {
                Text = "📚 STUDENT RECORDS",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#2980B9"),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 70),
                Size = new Size(210, 50),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.Click += BtnStudents_Click;
            sidebarPanel.Controls.Add(btnStudents);

            // Course Enrollment Button
            btnEnrollments = new Button
            {
                Text = "📝 COURSE ENROLLMENT",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#34495E"),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 130),
                Size = new Size(210, 50),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btnEnrollments.FlatAppearance.BorderSize = 0;
            btnEnrollments.Click += BtnEnrollments_Click;
            sidebarPanel.Controls.Add(btnEnrollments);

            // Exit Button
            btnExit = new Button
            {
                Text = "🚪 EXIT",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#C0392B"),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 680),
                Size = new Size(210, 50),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += BtnExit_Click;
            sidebarPanel.Controls.Add(btnExit);

            // Content Panel
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Add controls to form
            this.Controls.Add(contentPanel);
            this.Controls.Add(sidebarPanel);
            this.Controls.Add(headerPanel);
        }

        private void BtnStudents_Click(object sender, EventArgs e)
        {
            LoadStudentForm();
            UpdateButtonColors(btnStudents);
        }

        private void BtnEnrollments_Click(object sender, EventArgs e)
        {
            LoadEnrollmentForm();
            UpdateButtonColors(btnEnrollments);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void LoadStudentForm()
        {
            contentPanel.Controls.Clear();

            if (studentForm == null || studentForm.IsDisposed)
            {
                studentForm = new StudentTransactionForm
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
            }

            contentPanel.Controls.Add(studentForm);
            studentForm.Show();
        }

        private void LoadEnrollmentForm()
        {
            contentPanel.Controls.Clear();

            if (enrollmentForm == null || enrollmentForm.IsDisposed)
            {
                enrollmentForm = new CourseEnrollmentForm
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
            }

            contentPanel.Controls.Add(enrollmentForm);
            enrollmentForm.Show();
        }

        private void UpdateButtonColors(Button activeButton)
        {
            // Reset all buttons to default color
            btnStudents.BackColor = ColorTranslator.FromHtml("#34495E");
            btnEnrollments.BackColor = ColorTranslator.FromHtml("#34495E");

            // Highlight active button
            activeButton.BackColor = ColorTranslator.FromHtml("#2980B9");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Name = "MainForm";
            this.Text = "Student Management System";
            this.ResumeLayout(false);
        }
    }
}