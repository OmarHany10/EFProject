namespace EFProject
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tcMain;
        private System.Windows.Forms.TabPage tpStudents;
        private System.Windows.Forms.TabPage tpInstructors;
        private System.Windows.Forms.TabPage tpDepartments;
        private System.Windows.Forms.TabPage tpCourses;
        private System.Windows.Forms.TabPage tpSessions;
        private System.Windows.Forms.TabPage tpAttendances;
        private System.Windows.Forms.TabPage tpEnrollments;

        // Students controls
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

        // Other entity grids
        private System.Windows.Forms.DataGridView dgvInstructors;
        private System.Windows.Forms.DataGridView dgvDepartments;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.DataGridView dgvAttendances;
        private System.Windows.Forms.DataGridView dgvEnrollments;

        private System.Windows.Forms.Button btnRefreshInstructors;
        private System.Windows.Forms.Button btnAddInstructor;
        private System.Windows.Forms.Button btnEditInstructor;
        private System.Windows.Forms.Button btnDeleteInstructor;
        private System.Windows.Forms.Button btnRefreshDepartments;
        private System.Windows.Forms.Button btnAddDepartment;
        private System.Windows.Forms.Button btnEditDepartment;
        private System.Windows.Forms.Button btnDeleteDepartment;
        private System.Windows.Forms.Button btnRefreshCourses;
        private System.Windows.Forms.Button btnAddCourse;
        private System.Windows.Forms.Button btnEditCourse;
        private System.Windows.Forms.Button btnDeleteCourse;
        private System.Windows.Forms.Button btnRefreshSessions;
        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Button btnEditSession;
        private System.Windows.Forms.Button btnDeleteSession;
        private System.Windows.Forms.Button btnRefreshAttendances;
        private System.Windows.Forms.Button btnAddAttendance;
        private System.Windows.Forms.Button btnEditAttendance;
        private System.Windows.Forms.Button btnDeleteAttendance;
        private System.Windows.Forms.Button btnRefreshEnrollments;
        private System.Windows.Forms.Button btnAddEnrollment;
        private System.Windows.Forms.Button btnDeleteEnrollment;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.tcMain = new System.Windows.Forms.TabControl();
            this.tpStudents = new System.Windows.Forms.TabPage();
            this.tpInstructors = new System.Windows.Forms.TabPage();
            this.tpDepartments = new System.Windows.Forms.TabPage();
            this.tpCourses = new System.Windows.Forms.TabPage();
            this.tpSessions = new System.Windows.Forms.TabPage();
            this.tpAttendances = new System.Windows.Forms.TabPage();
            this.tpEnrollments = new System.Windows.Forms.TabPage();

            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.dgvInstructors = new System.Windows.Forms.DataGridView();
            this.btnRefreshInstructors = new System.Windows.Forms.Button();

            this.dgvDepartments = new System.Windows.Forms.DataGridView();
            this.btnRefreshDepartments = new System.Windows.Forms.Button();

            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.btnRefreshCourses = new System.Windows.Forms.Button();

            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.btnRefreshSessions = new System.Windows.Forms.Button();

            this.dgvAttendances = new System.Windows.Forms.DataGridView();
            this.btnRefreshAttendances = new System.Windows.Forms.Button();

            this.dgvEnrollments = new System.Windows.Forms.DataGridView();
            this.btnRefreshEnrollments = new System.Windows.Forms.Button();
            // instantiate dynamically added buttons
            this.btnAddInstructor = new System.Windows.Forms.Button();
            this.btnEditInstructor = new System.Windows.Forms.Button();
            this.btnDeleteInstructor = new System.Windows.Forms.Button();
            this.btnAddDepartment = new System.Windows.Forms.Button();
            this.btnEditDepartment = new System.Windows.Forms.Button();
            this.btnDeleteDepartment = new System.Windows.Forms.Button();
            this.btnAddCourse = new System.Windows.Forms.Button();
            this.btnEditCourse = new System.Windows.Forms.Button();
            this.btnDeleteCourse = new System.Windows.Forms.Button();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.btnEditSession = new System.Windows.Forms.Button();
            this.btnDeleteSession = new System.Windows.Forms.Button();
            this.btnAddAttendance = new System.Windows.Forms.Button();
            this.btnEditAttendance = new System.Windows.Forms.Button();
            this.btnDeleteAttendance = new System.Windows.Forms.Button();
            this.btnAddEnrollment = new System.Windows.Forms.Button();
            this.btnDeleteEnrollment = new System.Windows.Forms.Button();

            this.tcMain.SuspendLayout();
            this.tpStudents.SuspendLayout();
            this.tpInstructors.SuspendLayout();
            this.tpDepartments.SuspendLayout();
            this.tpCourses.SuspendLayout();
            this.tpSessions.SuspendLayout();
            this.tpAttendances.SuspendLayout();
            this.tpEnrollments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstructors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepartments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendances)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).BeginInit();
            SuspendLayout();

            // tcMain
            this.tcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tcMain.Controls.Add(this.tpStudents);
            this.tcMain.Controls.Add(this.tpInstructors);
            this.tcMain.Controls.Add(this.tpDepartments);
            this.tcMain.Controls.Add(this.tpCourses);
            this.tcMain.Controls.Add(this.tpSessions);
            this.tcMain.Controls.Add(this.tpAttendances);
            this.tcMain.Controls.Add(this.tpEnrollments);
            this.tcMain.Location = new System.Drawing.Point(12, 12);
            this.tcMain.Name = "tcMain";
            this.tcMain.SelectedIndex = 0;
            this.tcMain.Size = new System.Drawing.Size(760, 426);
            this.tcMain.TabIndex = 0;

            // tpStudents
            this.tpStudents.Controls.Add(this.dgvStudents);
            this.tpStudents.Controls.Add(this.btnAdd);
            this.tpStudents.Controls.Add(this.btnEdit);
            this.tpStudents.Controls.Add(this.btnDelete);
            this.tpStudents.Controls.Add(this.btnRefresh);
            this.tpStudents.Location = new System.Drawing.Point(4, 24);
            this.tpStudents.Name = "tpStudents";
            this.tpStudents.Padding = new System.Windows.Forms.Padding(3);
            this.tpStudents.Size = new System.Drawing.Size(752, 398);
            this.tpStudents.TabIndex = 0;
            this.tpStudents.Text = "Students";
            this.tpStudents.UseVisualStyleBackColor = true;

            // dgvStudents
            this.dgvStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(6, 6);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowTemplate.Height = 25;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(620, 386);
            this.dgvStudents.TabIndex = 0;

            // btnAdd
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAdd.Location = new System.Drawing.Point(632, 6);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 30);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEdit.Location = new System.Drawing.Point(632, 42);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(110, 30);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDelete.Location = new System.Drawing.Point(632, 78);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 30);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnRefresh
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefresh.Location = new System.Drawing.Point(632, 114);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // tpInstructors
            this.tpInstructors.Controls.Add(this.dgvInstructors);
            this.tpInstructors.Controls.Add(this.btnRefreshInstructors);
            this.tpInstructors.Controls.Add(this.btnAddInstructor);
            this.tpInstructors.Controls.Add(this.btnEditInstructor);
            this.tpInstructors.Controls.Add(this.btnDeleteInstructor);
            this.tpInstructors.Location = new System.Drawing.Point(4, 24);
            this.tpInstructors.Name = "tpInstructors";
            this.tpInstructors.Padding = new System.Windows.Forms.Padding(3);
            this.tpInstructors.Size = new System.Drawing.Size(752, 398);
            this.tpInstructors.TabIndex = 1;
            this.tpInstructors.Text = "Instructors";
            this.tpInstructors.UseVisualStyleBackColor = true;

            // dgvInstructors
            this.dgvInstructors.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInstructors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInstructors.Location = new System.Drawing.Point(6, 6);
            this.dgvInstructors.MultiSelect = false;
            this.dgvInstructors.Name = "dgvInstructors";
            this.dgvInstructors.ReadOnly = true;
            this.dgvInstructors.RowTemplate.Height = 25;
            this.dgvInstructors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInstructors.Size = new System.Drawing.Size(620, 386);
            this.dgvInstructors.TabIndex = 0;

            // btnRefreshInstructors (no click wired yet)
            this.btnRefreshInstructors.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshInstructors.Location = new System.Drawing.Point(632, 6);
            this.btnRefreshInstructors.Name = "btnRefreshInstructors";
            this.btnRefreshInstructors.Size = new System.Drawing.Size(110, 30);
            this.btnRefreshInstructors.TabIndex = 1;
            this.btnRefreshInstructors.Text = "Refresh";
            this.btnRefreshInstructors.UseVisualStyleBackColor = true;

            // btnAddInstructor
            this.btnAddInstructor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddInstructor.Location = new System.Drawing.Point(632, 42);
            this.btnAddInstructor.Name = "btnAddInstructor";
            this.btnAddInstructor.Size = new System.Drawing.Size(110, 30);
            this.btnAddInstructor.TabIndex = 2;
            this.btnAddInstructor.Text = "Add";
            this.btnAddInstructor.UseVisualStyleBackColor = true;
            this.btnAddInstructor.Click += new System.EventHandler(this.btnAddInstructor_Click);

            // btnEditInstructor
            this.btnEditInstructor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEditInstructor.Location = new System.Drawing.Point(632, 78);
            this.btnEditInstructor.Name = "btnEditInstructor";
            this.btnEditInstructor.Size = new System.Drawing.Size(110, 30);
            this.btnEditInstructor.TabIndex = 3;
            this.btnEditInstructor.Text = "Edit";
            this.btnEditInstructor.UseVisualStyleBackColor = true;
            this.btnEditInstructor.Click += new System.EventHandler(this.btnEditInstructor_Click);

            // btnDeleteInstructor
            this.btnDeleteInstructor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDeleteInstructor.Location = new System.Drawing.Point(632, 114);
            this.btnDeleteInstructor.Name = "btnDeleteInstructor";
            this.btnDeleteInstructor.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteInstructor.TabIndex = 4;
            this.btnDeleteInstructor.Text = "Delete";
            this.btnDeleteInstructor.UseVisualStyleBackColor = true;
            this.btnDeleteInstructor.Click += new System.EventHandler(this.btnDeleteInstructor_Click);

            // tpDepartments
            this.tpDepartments.Controls.Add(this.dgvDepartments);
            this.tpDepartments.Controls.Add(this.btnRefreshDepartments);
            this.tpDepartments.Controls.Add(this.btnAddDepartment);
            this.tpDepartments.Controls.Add(this.btnEditDepartment);
            this.tpDepartments.Controls.Add(this.btnDeleteDepartment);
            this.tpDepartments.Location = new System.Drawing.Point(4, 24);
            this.tpDepartments.Name = "tpDepartments";
            this.tpDepartments.Padding = new System.Windows.Forms.Padding(3);
            this.tpDepartments.Size = new System.Drawing.Size(752, 398);
            this.tpDepartments.TabIndex = 2;
            this.tpDepartments.Text = "Departments";
            this.tpDepartments.UseVisualStyleBackColor = true;

            // dgvDepartments
            this.dgvDepartments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDepartments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDepartments.Location = new System.Drawing.Point(6, 6);
            this.dgvDepartments.MultiSelect = false;
            this.dgvDepartments.Name = "dgvDepartments";
            this.dgvDepartments.ReadOnly = true;
            this.dgvDepartments.RowTemplate.Height = 25;
            this.dgvDepartments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDepartments.Size = new System.Drawing.Size(620, 386);
            this.dgvDepartments.TabIndex = 0;

            // btnRefreshDepartments
            this.btnRefreshDepartments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshDepartments.Location = new System.Drawing.Point(632, 6);
            this.btnRefreshDepartments.Name = "btnRefreshDepartments";
            this.btnRefreshDepartments.Size = new System.Drawing.Size(110, 30);
            this.btnRefreshDepartments.TabIndex = 1;
            this.btnRefreshDepartments.Text = "Refresh";
            this.btnRefreshDepartments.UseVisualStyleBackColor = true;

            // btnAddDepartment
            this.btnAddDepartment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddDepartment.Location = new System.Drawing.Point(632, 42);
            this.btnAddDepartment.Name = "btnAddDepartment";
            this.btnAddDepartment.Size = new System.Drawing.Size(110, 30);
            this.btnAddDepartment.TabIndex = 2;
            this.btnAddDepartment.Text = "Add";
            this.btnAddDepartment.UseVisualStyleBackColor = true;
            this.btnAddDepartment.Click += new System.EventHandler(this.btnAddDepartment_Click);

            // btnEditDepartment
            this.btnEditDepartment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEditDepartment.Location = new System.Drawing.Point(632, 78);
            this.btnEditDepartment.Name = "btnEditDepartment";
            this.btnEditDepartment.Size = new System.Drawing.Size(110, 30);
            this.btnEditDepartment.TabIndex = 3;
            this.btnEditDepartment.Text = "Edit";
            this.btnEditDepartment.UseVisualStyleBackColor = true;
            this.btnEditDepartment.Click += new System.EventHandler(this.btnEditDepartment_Click);

            // btnDeleteDepartment
            this.btnDeleteDepartment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDeleteDepartment.Location = new System.Drawing.Point(632, 114);
            this.btnDeleteDepartment.Name = "btnDeleteDepartment";
            this.btnDeleteDepartment.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteDepartment.TabIndex = 4;
            this.btnDeleteDepartment.Text = "Delete";
            this.btnDeleteDepartment.UseVisualStyleBackColor = true;
            this.btnDeleteDepartment.Click += new System.EventHandler(this.btnDeleteDepartment_Click);

            // tpCourses
            this.tpCourses.Controls.Add(this.dgvCourses);
            this.tpCourses.Controls.Add(this.btnRefreshCourses);
            this.tpCourses.Controls.Add(this.btnAddCourse);
            this.tpCourses.Controls.Add(this.btnEditCourse);
            this.tpCourses.Controls.Add(this.btnDeleteCourse);
            this.tpCourses.Location = new System.Drawing.Point(4, 24);
            this.tpCourses.Name = "tpCourses";
            this.tpCourses.Padding = new System.Windows.Forms.Padding(3);
            this.tpCourses.Size = new System.Drawing.Size(752, 398);
            this.tpCourses.TabIndex = 3;
            this.tpCourses.Text = "Courses";
            this.tpCourses.UseVisualStyleBackColor = true;

            // dgvCourses
            this.dgvCourses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Location = new System.Drawing.Point(6, 6);
            this.dgvCourses.MultiSelect = false;
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.RowTemplate.Height = 25;
            this.dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(620, 386);
            this.dgvCourses.TabIndex = 0;

            // btnRefreshCourses
            this.btnRefreshCourses.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshCourses.Location = new System.Drawing.Point(632, 6);
            this.btnRefreshCourses.Name = "btnRefreshCourses";
            this.btnRefreshCourses.Size = new System.Drawing.Size(110, 30);
            this.btnRefreshCourses.TabIndex = 1;
            this.btnRefreshCourses.Text = "Refresh";
            this.btnRefreshCourses.UseVisualStyleBackColor = true;

            // btnAddCourse
            this.btnAddCourse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddCourse.Location = new System.Drawing.Point(632, 42);
            this.btnAddCourse.Name = "btnAddCourse";
            this.btnAddCourse.Size = new System.Drawing.Size(110, 30);
            this.btnAddCourse.TabIndex = 2;
            this.btnAddCourse.Text = "Add";
            this.btnAddCourse.UseVisualStyleBackColor = true;
            this.btnAddCourse.Click += new System.EventHandler(this.btnAddCourse_Click);

            // btnEditCourse
            this.btnEditCourse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEditCourse.Location = new System.Drawing.Point(632, 78);
            this.btnEditCourse.Name = "btnEditCourse";
            this.btnEditCourse.Size = new System.Drawing.Size(110, 30);
            this.btnEditCourse.TabIndex = 3;
            this.btnEditCourse.Text = "Edit";
            this.btnEditCourse.UseVisualStyleBackColor = true;
            this.btnEditCourse.Click += new System.EventHandler(this.btnEditCourse_Click);

            // btnDeleteCourse
            this.btnDeleteCourse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDeleteCourse.Location = new System.Drawing.Point(632, 114);
            this.btnDeleteCourse.Name = "btnDeleteCourse";
            this.btnDeleteCourse.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteCourse.TabIndex = 4;
            this.btnDeleteCourse.Text = "Delete";
            this.btnDeleteCourse.UseVisualStyleBackColor = true;
            this.btnDeleteCourse.Click += new System.EventHandler(this.btnDeleteCourse_Click);

            // tpSessions
            this.tpSessions.Controls.Add(this.dgvSessions);
            this.tpSessions.Controls.Add(this.btnRefreshSessions);
            this.tpSessions.Controls.Add(this.btnAddSession);
            this.tpSessions.Controls.Add(this.btnEditSession);
            this.tpSessions.Controls.Add(this.btnDeleteSession);
            this.tpSessions.Location = new System.Drawing.Point(4, 24);
            this.tpSessions.Name = "tpSessions";
            this.tpSessions.Padding = new System.Windows.Forms.Padding(3);
            this.tpSessions.Size = new System.Drawing.Size(752, 398);
            this.tpSessions.TabIndex = 4;
            this.tpSessions.Text = "Sessions";
            this.tpSessions.UseVisualStyleBackColor = true;

            // dgvSessions
            this.dgvSessions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessions.Location = new System.Drawing.Point(6, 6);
            this.dgvSessions.MultiSelect = false;
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.ReadOnly = true;
            this.dgvSessions.RowTemplate.Height = 25;
            this.dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSessions.Size = new System.Drawing.Size(620, 386);
            this.dgvSessions.TabIndex = 0;

            // btnRefreshSessions
            this.btnRefreshSessions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshSessions.Location = new System.Drawing.Point(632, 6);
            this.btnRefreshSessions.Name = "btnRefreshSessions";
            this.btnRefreshSessions.Size = new System.Drawing.Size(110, 30);
            this.btnRefreshSessions.TabIndex = 1;
            this.btnRefreshSessions.Text = "Refresh";
            this.btnRefreshSessions.UseVisualStyleBackColor = true;

            // btnAddSession
            this.btnAddSession.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddSession.Location = new System.Drawing.Point(632, 42);
            this.btnAddSession.Name = "btnAddSession";
            this.btnAddSession.Size = new System.Drawing.Size(110, 30);
            this.btnAddSession.TabIndex = 2;
            this.btnAddSession.Text = "Add";
            this.btnAddSession.UseVisualStyleBackColor = true;
            this.btnAddSession.Click += new System.EventHandler(this.btnAddSession_Click);

            // btnEditSession
            this.btnEditSession.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEditSession.Location = new System.Drawing.Point(632, 78);
            this.btnEditSession.Name = "btnEditSession";
            this.btnEditSession.Size = new System.Drawing.Size(110, 30);
            this.btnEditSession.TabIndex = 3;
            this.btnEditSession.Text = "Edit";
            this.btnEditSession.UseVisualStyleBackColor = true;
            this.btnEditSession.Click += new System.EventHandler(this.btnEditSession_Click);

            // btnDeleteSession
            this.btnDeleteSession.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDeleteSession.Location = new System.Drawing.Point(632, 114);
            this.btnDeleteSession.Name = "btnDeleteSession";
            this.btnDeleteSession.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteSession.TabIndex = 4;
            this.btnDeleteSession.Text = "Delete";
            this.btnDeleteSession.UseVisualStyleBackColor = true;
            this.btnDeleteSession.Click += new System.EventHandler(this.btnDeleteSession_Click);

            // tpAttendances
            this.tpAttendances.Controls.Add(this.dgvAttendances);
            this.tpAttendances.Controls.Add(this.btnRefreshAttendances);
            this.tpAttendances.Controls.Add(this.btnAddAttendance);
            this.tpAttendances.Controls.Add(this.btnEditAttendance);
            this.tpAttendances.Controls.Add(this.btnDeleteAttendance);
            this.tpAttendances.Location = new System.Drawing.Point(4, 24);
            this.tpAttendances.Name = "tpAttendances";
            this.tpAttendances.Padding = new System.Windows.Forms.Padding(3);
            this.tpAttendances.Size = new System.Drawing.Size(752, 398);
            this.tpAttendances.TabIndex = 5;
            this.tpAttendances.Text = "Attendances";
            this.tpAttendances.UseVisualStyleBackColor = true;

            // dgvAttendances
            this.dgvAttendances.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAttendances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttendances.Location = new System.Drawing.Point(6, 6);
            this.dgvAttendances.MultiSelect = false;
            this.dgvAttendances.Name = "dgvAttendances";
            this.dgvAttendances.ReadOnly = true;
            this.dgvAttendances.RowTemplate.Height = 25;
            this.dgvAttendances.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttendances.Size = new System.Drawing.Size(620, 386);
            this.dgvAttendances.TabIndex = 0;

            // btnRefreshAttendances
            this.btnRefreshAttendances.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshAttendances.Location = new System.Drawing.Point(632, 6);
            this.btnRefreshAttendances.Name = "btnRefreshAttendances";
            this.btnRefreshAttendances.Size = new System.Drawing.Size(110, 30);
            this.btnRefreshAttendances.TabIndex = 1;
            this.btnRefreshAttendances.Text = "Refresh";
            this.btnRefreshAttendances.UseVisualStyleBackColor = true;

            // btnAddAttendance
            this.btnAddAttendance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddAttendance.Location = new System.Drawing.Point(632, 42);
            this.btnAddAttendance.Name = "btnAddAttendance";
            this.btnAddAttendance.Size = new System.Drawing.Size(110, 30);
            this.btnAddAttendance.TabIndex = 2;
            this.btnAddAttendance.Text = "Add";
            this.btnAddAttendance.UseVisualStyleBackColor = true;
            this.btnAddAttendance.Click += new System.EventHandler(this.btnAddAttendance_Click);

            // btnEditAttendance
            this.btnEditAttendance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEditAttendance.Location = new System.Drawing.Point(632, 78);
            this.btnEditAttendance.Name = "btnEditAttendance";
            this.btnEditAttendance.Size = new System.Drawing.Size(110, 30);
            this.btnEditAttendance.TabIndex = 3;
            this.btnEditAttendance.Text = "Edit";
            this.btnEditAttendance.UseVisualStyleBackColor = true;
            this.btnEditAttendance.Click += new System.EventHandler(this.btnEditAttendance_Click);

            // btnDeleteAttendance
            this.btnDeleteAttendance.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDeleteAttendance.Location = new System.Drawing.Point(632, 114);
            this.btnDeleteAttendance.Name = "btnDeleteAttendance";
            this.btnDeleteAttendance.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteAttendance.TabIndex = 4;
            this.btnDeleteAttendance.Text = "Delete";
            this.btnDeleteAttendance.UseVisualStyleBackColor = true;
            this.btnDeleteAttendance.Click += new System.EventHandler(this.btnDeleteAttendance_Click);

            // tpEnrollments
            this.tpEnrollments.Controls.Add(this.dgvEnrollments);
            this.tpEnrollments.Controls.Add(this.btnRefreshEnrollments);
            this.tpEnrollments.Controls.Add(this.btnAddEnrollment);
            this.tpEnrollments.Controls.Add(this.btnDeleteEnrollment);
            this.tpEnrollments.Location = new System.Drawing.Point(4, 24);
            this.tpEnrollments.Name = "tpEnrollments";
            this.tpEnrollments.Padding = new System.Windows.Forms.Padding(3);
            this.tpEnrollments.Size = new System.Drawing.Size(752, 398);
            this.tpEnrollments.TabIndex = 6;
            this.tpEnrollments.Text = "Enrollments";
            this.tpEnrollments.UseVisualStyleBackColor = true;

            // dgvEnrollments
            this.dgvEnrollments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEnrollments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnrollments.Location = new System.Drawing.Point(6, 6);
            this.dgvEnrollments.MultiSelect = false;
            this.dgvEnrollments.Name = "dgvEnrollments";
            this.dgvEnrollments.ReadOnly = true;
            this.dgvEnrollments.RowTemplate.Height = 25;
            this.dgvEnrollments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnrollments.Size = new System.Drawing.Size(620, 386);
            this.dgvEnrollments.TabIndex = 0;

            // btnRefreshEnrollments
            this.btnRefreshEnrollments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshEnrollments.Location = new System.Drawing.Point(632, 6);
            this.btnRefreshEnrollments.Name = "btnRefreshEnrollments";
            this.btnRefreshEnrollments.Size = new System.Drawing.Size(110, 30);
            this.btnRefreshEnrollments.TabIndex = 1;
            this.btnRefreshEnrollments.Text = "Refresh";
            this.btnRefreshEnrollments.UseVisualStyleBackColor = true;

            // btnAddEnrollment
            this.btnAddEnrollment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddEnrollment.Location = new System.Drawing.Point(632, 42);
            this.btnAddEnrollment.Name = "btnAddEnrollment";
            this.btnAddEnrollment.Size = new System.Drawing.Size(110, 30);
            this.btnAddEnrollment.TabIndex = 2;
            this.btnAddEnrollment.Text = "Add";
            this.btnAddEnrollment.UseVisualStyleBackColor = true;
            this.btnAddEnrollment.Click += new System.EventHandler(this.btnAddEnrollment_Click);

            // btnDeleteEnrollment
            this.btnDeleteEnrollment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDeleteEnrollment.Location = new System.Drawing.Point(632, 78);
            this.btnDeleteEnrollment.Name = "btnDeleteEnrollment";
            this.btnDeleteEnrollment.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteEnrollment.TabIndex = 3;
            this.btnDeleteEnrollment.Text = "Delete";
            this.btnDeleteEnrollment.UseVisualStyleBackColor = true;
            this.btnDeleteEnrollment.Click += new System.EventHandler(this.btnDeleteEnrollment_Click);

            // Form1
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(this.tcMain);
            Name = "Form1";
            Text = "EF Manager";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.tcMain.ResumeLayout(false);
            this.tpStudents.ResumeLayout(false);
            this.tpInstructors.ResumeLayout(false);
            this.tpDepartments.ResumeLayout(false);
            this.tpCourses.ResumeLayout(false);
            this.tpSessions.ResumeLayout(false);
            this.tpAttendances.ResumeLayout(false);
            this.tpEnrollments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstructors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDepartments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendances)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
