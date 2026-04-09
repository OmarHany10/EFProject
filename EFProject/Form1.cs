using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using EFProject.Repositories;
using EFProject.Models;

namespace EFProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            _studentRepo = new StudentRepository(_context);
            _instructorRepo = new InstructorRepository(_context);
            _departmentRepo = new DepartmentRepository(_context);
            _courseRepo = new CourseRepository(_context);
            _sessionRepo = new CourseSessionRepository(_context);
            _attendanceRepo = new CourseSessionAttendanceRepository(_context);
            _enrollmentRepo = new BaseRepository<Course_Student>(_context);
        }

        private readonly EFProject.Context.AppDbContext _context = new Context.AppDbContext();

        private readonly StudentRepository _studentRepo;
        private readonly InstructorRepository _instructorRepo;
        private readonly DepartmentRepository _departmentRepo;
        private readonly CourseRepository _courseRepo;
        private readonly CourseSessionRepository _sessionRepo;
        private readonly CourseSessionAttendanceRepository _attendanceRepo;
        private readonly BaseRepository<Course_Student> _enrollmentRepo;

        private void Form1_Load(object sender, EventArgs e)
        {
            btnRefreshInstructors.Click += BtnRefreshInstructors_Click;
            btnRefreshDepartments.Click += BtnRefreshDepartments_Click;
            btnRefreshCourses.Click += BtnRefreshCourses_Click;
            btnRefreshSessions.Click += BtnRefreshSessions_Click;
            btnRefreshAttendances.Click += BtnRefreshAttendances_Click;
            btnRefreshEnrollments.Click += BtnRefreshEnrollments_Click;

            LoadStudents();
            LoadInstructors();
            LoadDepartments();
            LoadCourses();
            LoadSessions();
            LoadAttendances();
            LoadEnrollments();
        }

        private int? GetSelectedInstructorId()
        {
            if (dgvInstructors.CurrentRow == null) return null;
            var row = dgvInstructors.CurrentRow.DataBoundItem;
            var prop = row.GetType().GetProperty("Id");
            if (prop == null) return null;
            return (int?)prop.GetValue(row);
        }

        private void btnAddInstructor_Click(object sender, EventArgs e)
        {
            var depts = _departmentRepo.GetAll();
            using var f = new InstructorForm(depts);
            if (f.ShowDialog() == DialogResult.OK)
            {
                var inst = new Instructor { Fname = f.FirstName, LName = f.LastName, Phone = f.Phone, DepartmentId = f.DepartmentId };
                _instructorRepo.Add(inst);
                LoadInstructors();
            }
        }

        private void btnEditInstructor_Click(object sender, EventArgs e)
        {
            var id = GetSelectedInstructorId();
            if (!id.HasValue) return;
            var inst = _instructorRepo.GetById(id.Value);
            if (inst == null) return;
            var depts = _departmentRepo.GetAll();
            using var f = new InstructorForm(inst.Fname, inst.LName, inst.Phone, inst.DepartmentId, depts);
            if (f.ShowDialog() == DialogResult.OK)
            {
                inst.Fname = f.FirstName;
                inst.LName = f.LastName;
                inst.Phone = f.Phone;
                inst.DepartmentId = f.DepartmentId;
                _instructorRepo.Update(inst);
                LoadInstructors();
            }
        }

        private void btnDeleteInstructor_Click(object sender, EventArgs e)
        {
            var id = GetSelectedInstructorId();
            if (!id.HasValue) return;
            var inst = _instructorRepo.GetById(id.Value);
            if (inst == null) return;
            var res = MessageBox.Show("Delete selected instructor?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _instructorRepo.Delete(id.Value);
                LoadInstructors();
            }
        }

        private int? GetSelectedDepartmentId()
        {
            if (dgvDepartments.CurrentRow == null) return null;
            var row = dgvDepartments.CurrentRow.DataBoundItem;
            var prop = row.GetType().GetProperty("Id");
            if (prop == null) return null;
            return (int?)prop.GetValue(row);
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            var instructors = _instructorRepo.GetAll();
            using var f = new DepartmentForm(instructors);
            if (f.ShowDialog() == DialogResult.OK)
            {
                var d = new Department { Name = f.DeptName, Location = f.Location, MangerID = f.ManagerId };
                _departmentRepo.Add(d);
                LoadDepartments();
            }
        }

        private void btnEditDepartment_Click(object sender, EventArgs e)
        {
            var id = GetSelectedDepartmentId();
            if (!id.HasValue) return;
            var d = _departmentRepo.GetById(id.Value);
            if (d == null) return;
            var instructors = _instructorRepo.GetAll();
            using var f = new DepartmentForm(d.Name, d.Location, d.MangerID, instructors);
            if (f.ShowDialog() == DialogResult.OK)
            {
                d.Name = f.DeptName;
                d.Location = f.Location;
                d.MangerID = f.ManagerId;
                _departmentRepo.Update(d);
                LoadDepartments();
            }
        }

        private void btnDeleteDepartment_Click(object sender, EventArgs e)
        {
            var id = GetSelectedDepartmentId();
            if (!id.HasValue) return;
            var d = _departmentRepo.GetById(id.Value);
            if (d == null) return;
            var res = MessageBox.Show("Delete selected department?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _departmentRepo.Delete(id.Value);
                LoadDepartments();
            }
        }

        private int? GetSelectedCourseId()
        {
            if (dgvCourses.CurrentRow == null) return null;
            var row = dgvCourses.CurrentRow.DataBoundItem;
            var prop = row.GetType().GetProperty("Id");
            if (prop == null) return null;
            return (int?)prop.GetValue(row);
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            var depts = _departmentRepo.GetAll();
            var instructors = _instructorRepo.GetAll();
            using var f = new CourseForm(depts, instructors);
            if (f.ShowDialog() == DialogResult.OK)
            {
                var c = new Course { Name = f.CourseName, Duration = f.Duration, DepartmentId = f.DepartmentId, InstructorId = f.InstructorId };
                _courseRepo.Add(c);
                LoadCourses();
            }
        }

        private void btnEditCourse_Click(object sender, EventArgs e)
        {
            var id = GetSelectedCourseId();
            if (!id.HasValue) return;
            var c = _courseRepo.GetById(id.Value);
            if (c == null) return;
            var depts = _departmentRepo.GetAll();
            var instructors = _instructorRepo.GetAll();
            using var f = new CourseForm(depts, instructors) { Text = "Edit Course" };
            f.SetValues(c.Name, c.Duration, c.DepartmentId, c.InstructorId);
            if (f.ShowDialog() == DialogResult.OK)
            {
                c.Name = f.CourseName;
                c.Duration = f.Duration;
                c.DepartmentId = f.DepartmentId;
                c.InstructorId = f.InstructorId;
                _courseRepo.Update(c);
                LoadCourses();
            }
        }

        private void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            var id = GetSelectedCourseId();
            if (!id.HasValue) return;
            var c = _courseRepo.GetById(id.Value);
            if (c == null) return;
            var res = MessageBox.Show("Delete selected course?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _courseRepo.Delete(id.Value);
                LoadCourses();
            }
        }

        // Session CRUD
        private int? GetSelectedSessionId()
        {
            if (dgvSessions.CurrentRow == null) return null;
            var row = dgvSessions.CurrentRow.DataBoundItem;
            var prop = row.GetType().GetProperty("Id");
            if (prop == null) return null;
            return (int?)prop.GetValue(row);
        }

        private void btnAddSession_Click(object sender, EventArgs e)
        {
            var courses = _courseRepo.GetAll();
            var instructors = _instructorRepo.GetAll();
            using var f = new SessionForm(courses, instructors);
            if (f.ShowDialog() == DialogResult.OK)
            {
                var s = new CourseSession { Title = f.Title, Date = f.Date, CourseId = f.CourseId, InstructorId = f.InstructorId };
                _sessionRepo.Add(s);
                LoadSessions();
            }
        }

        private void btnEditSession_Click(object sender, EventArgs e)
        {
            var id = GetSelectedSessionId();
            if (!id.HasValue) return;
            var s = _sessionRepo.GetById(id.Value);
            if (s == null) return;
            var courses = _courseRepo.GetAll();
            var instructors = _instructorRepo.GetAll();
            using var f = new SessionForm(courses, instructors) { Text = "Edit Session" };
            f.SetValues(s.Title, s.Date, s.CourseId, s.InstructorId);
            if (f.ShowDialog() == DialogResult.OK)
            {
                s.Title = f.Title;
                s.Date = f.Date;
                s.CourseId = f.CourseId;
                s.InstructorId = f.InstructorId;
                _sessionRepo.Update(s);
                LoadSessions();
            }
        }

        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            var id = GetSelectedSessionId();
            if (!id.HasValue) return;
            var s = _sessionRepo.GetById(id.Value);
            if (s == null) return;
            var res = MessageBox.Show("Delete selected session?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _sessionRepo.Delete(id.Value);
                LoadSessions();
            }
        }

        private int? GetSelectedAttendanceId()
        {
            if (dgvAttendances.CurrentRow == null) return null;
            var row = dgvAttendances.CurrentRow.DataBoundItem;
            var prop = row.GetType().GetProperty("Id");
            if (prop == null) return null;
            return (int?)prop.GetValue(row);
        }

        private void btnAddAttendance_Click(object sender, EventArgs e)
        {
            var sessions = _sessionRepo.GetAll();
            var students = _studentRepo.GetAll();
            using var f = new AttendanceForm(sessions, students);
            if (f.ShowDialog() == DialogResult.OK)
            {
                var a = new CourseSessionAttendance { CourseSessionId = f.SessionId, StudentId = f.StudentId, Grade = f.Grade, Notes = f.Notes };
                _attendanceRepo.Add(a);
                LoadAttendances();
            }
        }

        private void btnEditAttendance_Click(object sender, EventArgs e)
        {
            var id = GetSelectedAttendanceId();
            if (!id.HasValue) return;
            var a = _attendanceRepo.GetById(id.Value);
            if (a == null) return;
            var sessions = _sessionRepo.GetAll();
            var students = _studentRepo.GetAll();
            using var f = new AttendanceForm(sessions, students) { Text = "Edit Attendance" };
            f.SetValues(a.CourseSessionId, a.StudentId, a.Grade, a.Notes);
            if (f.ShowDialog() == DialogResult.OK)
            {
                a.CourseSessionId = f.SessionId;
                a.StudentId = f.StudentId;
                a.Grade = f.Grade;
                a.Notes = f.Notes;
                _attendanceRepo.Update(a);
                LoadAttendances();
            }
        }

        private void btnDeleteAttendance_Click(object sender, EventArgs e)
        {
            var id = GetSelectedAttendanceId();
            if (!id.HasValue) return;
            var a = _attendanceRepo.GetById(id.Value);
            if (a == null) return;
            var res = MessageBox.Show("Delete selected attendance?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _attendanceRepo.Delete(id.Value);
                LoadAttendances();
            }
        }

        // Enrollment CRUD
        private void btnAddEnrollment_Click(object sender, EventArgs e)
        {
            var courses = _courseRepo.GetAll();
            var students = _studentRepo.GetAll();
            using var f = new EnrollmentForm(courses, students);
            if (f.ShowDialog() == DialogResult.OK)
            {
                var eItem = new Course_Student { CourseId = f.CourseId, StudentId = f.StudentId };
                _enrollmentRepo.Add(eItem);
                LoadEnrollments();
            }
        }

        private void btnDeleteEnrollment_Click(object sender, EventArgs e)
        {
            // enrollment composite key delete: find matching item and delete
            if (dgvEnrollments.CurrentRow == null) return;
            var row = dgvEnrollments.CurrentRow.DataBoundItem;
            var courseProp = row.GetType().GetProperty("CourseId");
            var studentProp = row.GetType().GetProperty("StudentId");
            if (courseProp == null || studentProp == null) return;
            var courseId = (int)courseProp.GetValue(row);
            var studentId = (int)studentProp.GetValue(row);
            var items = _enrollmentRepo.GetAll();
            var item = items.FirstOrDefault(x => x.CourseId == courseId && x.StudentId == studentId);
            if (item == null) return;
            var res = MessageBox.Show("Delete selected enrollment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _enrollmentRepo.Delete(0); 
                var ent = _context.Course_Students.FirstOrDefault(x => x.CourseId == courseId && x.StudentId == studentId);
                if (ent != null)
                {
                    _context.Course_Students.Remove(ent);
                    _context.SaveChanges();
                }
                LoadEnrollments();
            }
        }

        private void LoadStudents()
        {
            var students = _studentRepo.GetAll().Select(s => new { s.Id, s.FName, s.LName, s.Phone }).ToList();
            dgvStudents.DataSource = students;
            if (dgvStudents.Columns.Contains("Id"))
                dgvStudents.Columns["Id"].Visible = false;
        }

        private void LoadInstructors()
        {
            var depts = _departmentRepo.GetAll().ToDictionary(d => d.Id, d => d.Name);
            var items = _instructorRepo.GetAll()
                .Select(i => new { i.Id, i.Fname, i.LName, i.Phone, Department = depts.ContainsKey(i.DepartmentId) ? depts[i.DepartmentId] : "" })
                .ToList();
            dgvInstructors.DataSource = items;
            if (dgvInstructors.Columns.Contains("Id")) dgvInstructors.Columns["Id"].Visible = false;
        }

        private void LoadDepartments()
        {
            var instructors = _instructorRepo.GetAll().ToDictionary(i => i.Id, i => i.Fname + " " + i.LName);
            var items = _departmentRepo.GetAll()
                .Select(d => new {
                    d.Id,
                    d.Name,
                    d.Location,
                    Manager = (d.MangerID.HasValue && instructors.ContainsKey(d.MangerID.Value)) ? instructors[d.MangerID.Value] : ""
                })
                .ToList();
            dgvDepartments.DataSource = items;
            if (dgvDepartments.Columns.Contains("Id")) dgvDepartments.Columns["Id"].Visible = false;
        }

        private void LoadCourses()
        {
            var items = _courseRepo.GetAll().Select(c => new { c.Id, c.Name, c.Duration, c.DepartmentId, c.InstructorId }).ToList();
            dgvCourses.DataSource = items;
            if (dgvCourses.Columns.Contains("Id"))
                dgvCourses.Columns["Id"].Visible = false;
        }

        private void LoadSessions()
        {
            var items = _sessionRepo.GetAll().Select(s => new { s.Id, s.Title, s.Date, s.CourseId, s.InstructorId }).ToList();
            dgvSessions.DataSource = items;
            if (dgvSessions.Columns.Contains("Id"))
                dgvSessions.Columns["Id"].Visible = false;
        }

        private void LoadAttendances()
        {
            var items = _attendanceRepo.GetAll().Select(a => new { a.Id, a.CourseSessionId, a.StudentId, a.Grade, a.Notes }).ToList();
            dgvAttendances.DataSource = items;
            if (dgvAttendances.Columns.Contains("Id"))
                dgvAttendances.Columns["Id"].Visible = false;
        }

        private void LoadEnrollments()
        {
            var items = _enrollmentRepo.GetAll().Select(e => new { e.CourseId, e.StudentId }).ToList();
            dgvEnrollments.DataSource = items;
        }

        private int? GetSelectedStudentId()
        {
            if (dgvStudents.CurrentRow == null) return null;
            var row = dgvStudents.CurrentRow.DataBoundItem;
            var prop = row.GetType().GetProperty("Id");
            if (prop == null) return null;
            return (int?)prop.GetValue(row);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new StudentForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                var student = new Models.Student { FName = f.FirstName, LName = f.LastName, Phone = f.Phone };
                _studentRepo.Add(student);
                LoadStudents();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var id = GetSelectedStudentId();
            if (!id.HasValue) return;
            var student = _studentRepo.GetById(id.Value);
            if (student == null) return;
            using var f = new StudentForm(student.FName, student.LName, student.Phone);
            if (f.ShowDialog() == DialogResult.OK)
            {
                student.FName = f.FirstName;
                student.LName = f.LastName;
                student.Phone = f.Phone;
                _studentRepo.Update(student);
                LoadStudents();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var id = GetSelectedStudentId();
            if (!id.HasValue) return;
            var student = _studentRepo.GetById(id.Value);
            if (student == null) return;
            var res = MessageBox.Show("Delete selected student?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _studentRepo.Delete(id.Value);
                LoadStudents();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void BtnRefreshInstructors_Click(object sender, EventArgs e) => LoadInstructors();
        private void BtnRefreshDepartments_Click(object sender, EventArgs e) => LoadDepartments();
        private void BtnRefreshCourses_Click(object sender, EventArgs e) => LoadCourses();
        private void BtnRefreshSessions_Click(object sender, EventArgs e) => LoadSessions();
        private void BtnRefreshAttendances_Click(object sender, EventArgs e) => LoadAttendances();
        private void BtnRefreshEnrollments_Click(object sender, EventArgs e) => LoadEnrollments();
    }
}
