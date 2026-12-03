using System;
using System.Drawing;
using System.Windows.Forms;

namespace Recruitment_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigureApplicantEntry();
            ConfigureAccountEntry();
            ConfigureAssessmentEntry();
            ConfigureGrid(applicantsGridView, 340);
            ConfigureGrid(accountsGridView, 282);
            ConfigureGrid(assessmentsGridView, 282);
            ConfigureGrids();
            ApplyUiTheme();
            LoadSampleData();
            accountComboBox.SelectedIndex = 0;
            shiftComboBox.SelectedIndex = 0;
            englishComboBox.SelectedIndex = 1;
            applicationStatusComboBox.SelectedIndex = 0;
            lobComboBox.SelectedIndex = 0;
            assessmentTypeComboBox.SelectedIndex = 0;
            resultComboBox.SelectedIndex = 2;
        }

        private void ApplyUiTheme()
        {
            Color canvas = Color.FromArgb(246, 248, 250);       // 60%: calm neutral surfaces
            Color secondary = Color.FromArgb(28, 64, 72);       // 30%: deep teal structure
            Color accent = Color.FromArgb(224, 145, 59);        // 10%: warm action color
            Color ink = Color.FromArgb(31, 45, 54);
            Color muted = Color.FromArgb(105, 122, 130);
            Color border = Color.FromArgb(222, 229, 231);

            BackColor = canvas;
            contentPanel.BackColor = canvas;
            applicantsPanel.BackColor = canvas;
            accountsPanel.BackColor = canvas;
            assessmentsPanel.BackColor = canvas;
            sidebarPanel.BackColor = secondary;
            brandSubLabel.ForeColor = Color.FromArgb(182, 201, 202);

            StyleNavigationButton(applicantsButton, secondary, accent, true);
            StyleNavigationButton(accountsButton, secondary, accent, false);
            StyleNavigationButton(assessmentsButton, secondary, accent, false);

            StyleHeader(applicantsTitleLabel, applicantsSubtitleLabel, ink, muted);
            StyleHeader(accountsTitleLabel, accountsSubtitleLabel, ink, muted);
            StyleHeader(assessmentsTitleLabel, assessmentsSubtitleLabel, ink, muted);

            StyleEntryCard(applicantsEntryCard, border);
            StyleEntryCard(accountsEntryCard, border);
            StyleEntryCard(assessmentsEntryCard, border);

            StyleGrid(applicantsGridView, ink, border);
            StyleGrid(accountsGridView, ink, border);
            StyleGrid(assessmentsGridView, ink, border);

            StyleActionButton(addApplicantButton, accent);
            StyleActionButton(addAccountButton, accent);
            StyleActionButton(addAssessmentButton, accent);
            StyleQuietButton(deleteApplicantButton, border, ink);
            StyleQuietButton(deleteAccountButton, border, ink);
            StyleQuietButton(deleteAssessmentButton, border, ink);

            Control[] fields = {
                applicantNameTextBox, contactTextBox, accountComboBox, shiftComboBox,
                typingSpeedNumericUpDown, englishComboBox, applicationStatusComboBox,
                accountNameTextBox, lobComboBox, requiredWpmNumericUpDown, salaryTextBox,
                headcountNumericUpDown, assessmentApplicantTextBox, assessmentTypeComboBox,
                scoreTextBox, interviewerTextBox, resultComboBox
            };
            foreach (Control field in fields)
            {
                field.Font = new Font("Segoe UI", 9.5F);
                field.ForeColor = ink;
                if (field is TextBox) field.BackColor = Color.White;
            }
        }

        private void StyleNavigationButton(Button button, Color secondary, Color accent, bool selected)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 82, 89);
            button.BackColor = selected ? accent : Color.Transparent;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, selected ? FontStyle.Bold : FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
            button.Cursor = Cursors.Hand;
        }

        private void StyleHeader(Label title, Label subtitle, Color ink, Color muted)
        {
            title.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            title.ForeColor = ink;
            subtitle.Font = new Font("Segoe UI", 10F);
            subtitle.ForeColor = muted;
        }

        private void StyleEntryCard(Panel card, Color border)
        {
            card.BackColor = Color.White;
            card.Padding = new Padding(0);
            card.Paint += (sender, e) =>
            {
                using (Pen pen = new Pen(border))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
        }

        private void StyleGrid(DataGridView grid, Color ink, Color border)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 241, 241);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(48, 75, 80);
            grid.DefaultCellStyle.ForeColor = ink;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 250);
            grid.GridColor = border;
            grid.RowTemplate.Height = 40;
            grid.ColumnHeadersHeight = 42;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        }

        private void StyleActionButton(Button button, Color accent)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(accent, 0.08F);
            button.BackColor = accent;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleQuietButton(Button button, Color border, Color ink)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = border;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 241, 242);
            button.BackColor = Color.White;
            button.ForeColor = ink;
            button.Font = new Font("Segoe UI", 9F);
            button.Cursor = Cursors.Hand;
        }

        private Label AddFieldLabel(Panel card, string text, int x, int y, int width)
        {
            Label label = new Label();
            label.AutoSize = false;
            label.Location = new Point(x, y);
            label.Size = new Size(width, 18);
            label.Text = text;
            label.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(80, 99, 105);
            card.Controls.Add(label);
            label.BringToFront();
            return label;
        }

        private void AddEntryLabels()
        {
            applicantsEntryCard.Controls.Add(CreateCardHeading("New applicant"));
            AddFieldLabel(applicantsEntryCard, "APPLICANT NAME", 20, 32, 190);
            AddFieldLabel(applicantsEntryCard, "CONTACT", 225, 32, 190);
            AddFieldLabel(applicantsEntryCard, "CAMPAIGN", 430, 32, 190);
            AddFieldLabel(applicantsEntryCard, "SHIFT PREFERENCE", 635, 32, 175);
            AddFieldLabel(applicantsEntryCard, "TYPING SPEED (WPM)", 20, 91, 130);
            AddFieldLabel(applicantsEntryCard, "ENGLISH LEVEL", 160, 91, 220);
            AddFieldLabel(applicantsEntryCard, "APPLICATION STAGE", 400, 91, 250);

            accountsEntryCard.Controls.Add(CreateCardHeading("Campaign details"));
            AddFieldLabel(accountsEntryCard, "ACCOUNT NAME", 20, 32, 180);
            AddFieldLabel(accountsEntryCard, "LINE OF BUSINESS", 215, 32, 130);
            AddFieldLabel(accountsEntryCard, "MINIMUM WPM", 360, 32, 100);
            AddFieldLabel(accountsEntryCard, "SALARY PACKAGE", 475, 32, 175);
            AddFieldLabel(accountsEntryCard, "HEADCOUNT", 665, 32, 100);

            assessmentsEntryCard.Controls.Add(CreateCardHeading("Assessment details"));
            AddFieldLabel(assessmentsEntryCard, "APPLICANT", 20, 32, 180);
            AddFieldLabel(assessmentsEntryCard, "ASSESSMENT TYPE", 215, 32, 190);
            AddFieldLabel(assessmentsEntryCard, "SCORE / RATING", 420, 32, 120);
            AddFieldLabel(assessmentsEntryCard, "INTERVIEWER", 555, 32, 150);
            AddFieldLabel(assessmentsEntryCard, "RESULT", 720, 32, 90);
        }

        private Label CreateCardHeading(string text)
        {
            return new Label
            {
                AutoSize = true,
                Location = new Point(20, 9),
                Text = text,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 45, 54)
            };
        }

        private void ConfigureGrids()
        {
            AddEntryLabels();
            ConfigureGrid(applicantsGridView);
            ConfigureGrid(accountsGridView);
            ConfigureGrid(assessmentsGridView);

            applicantsGridView.Columns.Add("ApplicantName", "Applicant Name");
            applicantsGridView.Columns.Add("Contact", "Contact Number / Email");
            applicantsGridView.Columns.Add("Account", "Account / Campaign");
            applicantsGridView.Columns.Add("Shift", "Shift Preference");
            applicantsGridView.Columns.Add("TypingSpeed", "Typing Speed (WPM)");
            applicantsGridView.Columns.Add("English", "English Proficiency");
            applicantsGridView.Columns.Add("Status", "Application Status");

            accountsGridView.Columns.Add("AccountName", "Account Name");
            accountsGridView.Columns.Add("Lob", "LOB");
            accountsGridView.Columns.Add("RequiredWpm", "Required WPM");
            accountsGridView.Columns.Add("Salary", "Salary Package");
            accountsGridView.Columns.Add("Headcount", "Headcount Needed");

            assessmentsGridView.Columns.Add("ApplicantName", "Applicant Name");
            assessmentsGridView.Columns.Add("AssessmentType", "Assessment Type");
            assessmentsGridView.Columns.Add("Score", "Score / Rating");
            assessmentsGridView.Columns.Add("Interviewer", "Interviewer");
            assessmentsGridView.Columns.Add("Result", "Result");
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersHeight = 38;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 234);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(28, 64, 72);
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.RowTemplate.Height = 36;
        }

        private void LoadSampleData()
        {
            applicantsGridView.Rows.Add("Maria Santos", "0917 555 0182 / maria@email.com", "Telco Sales", "Day Shift", "48", "B1-B2 Conversational", "Initial Screening");
            applicantsGridView.Rows.Add("Joshua Reyes", "joshua@email.com", "Tech Support", "Shifting", "55", "C1-C2 Fluent", "Mock Call");
            applicantsGridView.Rows.Add("Angela Cruz", "angela@email.com", "Healthcare Support", "Graveyard / Night Shift", "42", "B1-B2 Conversational", "Final Interview");

            accountsGridView.Rows.Add("Velocity Mobile", "Voice", "40", "PHP 28,000 - 32,000", "25");
            accountsGridView.Rows.Add("Northstar Health", "Blended", "45", "PHP 30,000 - 36,000", "12");
            accountsGridView.Rows.Add("CloudDesk Support", "Non-Voice", "50", "PHP 35,000 - 40,000", "18");

            assessmentsGridView.Rows.Add("Maria Santos", "Typing Test", "48 WPM", "Recruitment Team", "Passed");
            assessmentsGridView.Rows.Add("Joshua Reyes", "Mock Call", "4.2 / 5", "Carla Mendoza", "Pending");
            assessmentsGridView.Rows.Add("Angela Cruz", "Versant", "B1", "Assessment Team", "Passed");
        }

        private void NavigationButton_Click(object sender, EventArgs e)
        {
            Button selectedButton = sender as Button;
            if (selectedButton == null) return;

            applicantsPanel.Visible = selectedButton == applicantsButton;
            accountsPanel.Visible = selectedButton == accountsButton;
            assessmentsPanel.Visible = selectedButton == assessmentsButton;

            Button[] buttons = { applicantsButton, accountsButton, assessmentsButton };
            foreach (Button button in buttons)
            {
                bool selected = button == selectedButton;
                button.BackColor = selected ? Color.FromArgb(224, 145, 59) : Color.Transparent;
                button.ForeColor = Color.White;
                button.Font = new Font("Segoe UI", 9.5F, selected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void AddApplicantButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(applicantNameTextBox.Text) || string.IsNullOrWhiteSpace(contactTextBox.Text))
            {
                ShowRequiredMessage("Applicant name and contact number / email are required.");
                return;
            }

            applicantsGridView.Rows.Add(applicantNameTextBox.Text.Trim(), contactTextBox.Text.Trim(), accountComboBox.Text, shiftComboBox.Text, typingSpeedNumericUpDown.Value, englishComboBox.Text, applicationStatusComboBox.Text);
            applicantNameTextBox.Clear();
            contactTextBox.Clear();
            applicantNameTextBox.Focus();
        }

        private void AddAccountButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(accountNameTextBox.Text) || string.IsNullOrWhiteSpace(salaryTextBox.Text))
            {
                ShowRequiredMessage("Account name and salary package are required.");
                return;
            }

            accountsGridView.Rows.Add(accountNameTextBox.Text.Trim(), lobComboBox.Text, requiredWpmNumericUpDown.Value, salaryTextBox.Text.Trim(), headcountNumericUpDown.Value);
            accountNameTextBox.Clear();
            salaryTextBox.Clear();
            accountNameTextBox.Focus();
        }

        private void AddAssessmentButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(assessmentApplicantTextBox.Text) || string.IsNullOrWhiteSpace(interviewerTextBox.Text))
            {
                ShowRequiredMessage("Applicant name and interviewer are required.");
                return;
            }

            assessmentsGridView.Rows.Add(assessmentApplicantTextBox.Text.Trim(), assessmentTypeComboBox.Text, scoreTextBox.Text.Trim(), interviewerTextBox.Text.Trim(), resultComboBox.Text);
            assessmentApplicantTextBox.Clear();
            scoreTextBox.Clear();
            interviewerTextBox.Clear();
            assessmentApplicantTextBox.Focus();
        }

        private void DeleteApplicantButton_Click(object sender, EventArgs e) { DeleteSelectedRow(applicantsGridView, "applicant"); }
        private void DeleteAccountButton_Click(object sender, EventArgs e) { DeleteSelectedRow(accountsGridView, "account"); }
        private void DeleteAssessmentButton_Click(object sender, EventArgs e) { DeleteSelectedRow(assessmentsGridView, "assessment"); }

        private void DeleteSelectedRow(DataGridView grid, string recordName)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a " + recordName + " record to delete.", "No record selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            grid.Rows.RemoveAt(grid.SelectedRows[0].Index);
        }

        private void ShowRequiredMessage(string message)
        {
            MessageBox.Show(message, "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
