using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Unimanage_System_2.Models;

namespace Unimanage_System_2.Controllers
{
    [Authorize(Roles = "Lecturer")]
    public class LecturerController : Controller
    {
        private UniManageDataModel db = new UniManageDataModel();

        // GET: Lecturer/Dashboard
        public ActionResult Dashboard()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any())
                return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();
            
            // Get courses managed by lecturer
            var courses = lecturer.Courses.ToList();
            var assignments = lecturer.Assignments.ToList();

            ViewBag.CourseCount = courses.Count;
            ViewBag.AssignmentCount = assignments.Count;

            return View(lecturer);
        }

        // GET: Lecturer/CreateAssignment
        public ActionResult CreateAssignment()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any())
                return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();
            ViewBag.CourseID = new SelectList(db.Courses.Where(c => c.LecturerID == lecturer.LecturerID), "CourseID", "CourseName");
            return View();
        }

        // POST: Lecturer/CreateAssignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateAssignment(Assignment assignment)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any())
                return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();

            if (ModelState.IsValid)
            {
                try 
                {
                    assignment.LecturerID = lecturer.LecturerID;
                    assignment.CreatedAt = DateTime.Now;
                    assignment.IsPublished = true;
                    db.Assignments.Add(assignment);
                    db.SaveChanges();
                    
                    TempData["SuccessMessage"] = "Assignment '" + assignment.Title + "' published successfully!";
                    return RedirectToAction("Dashboard");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Database Sync Error: " + (ex.InnerException?.InnerException?.Message ?? ex.Message) + " (Tip: Try 'Individual', 'Group', or 'Quiz')");
                }
            }

            var types = db.Assignments.Select(a => a.AssignmentType).Distinct().ToList();
            if (!types.Any()) types = new List<string> { "Individual", "Group", "Quiz", "Course Material" };
            ViewBag.ExistingTypes = types;

            ViewBag.CourseID = new SelectList(db.Courses.Where(c => c.LecturerID == lecturer.LecturerID), "CourseID", "CourseName", assignment.CourseID);
            return View(assignment);
        }

        // GET: Lecturer/Submissions
        public ActionResult Submissions()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any())
                return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();
            
            // Submissions for assignments created by this lecturer (ignore Course Materials which can't be graded)
            var assignments = lecturer.Assignments.Where(a => a.AssignmentType != "Course Material").Select(a => a.AssignmentID).ToList();
            var submissions = db.Submissions.Where(s => assignments.Contains(s.AssignmentID)).OrderByDescending(s => s.SubmittedDate).ToList();

            return View(submissions);
        }

        // GET: Lecturer/GradeSubmission/5
        public ActionResult GradeSubmission(int id)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any()) return RedirectToAction("Login", "Account");

            var submission = db.Submissions.Find(id);
            if (submission == null) return HttpNotFound();

            ViewBag.MaxMarks = submission.Assignment.TotalMarks;
            ViewBag.StudentName = submission.Student.User.FullName;
            ViewBag.AssignmentTitle = submission.Assignment.Title;
            ViewBag.FilePath = submission.FilePath;

            // Preload existing grade if it exists
            var existingGrade = db.Grades.FirstOrDefault(g => g.SubmissionID == id);
            if (existingGrade != null)
            {
                return View(existingGrade);
            }

            return View(new Grade { SubmissionID = id });
        }

        // POST: Lecturer/GradeSubmission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GradeSubmission(Grade gradeModel)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any()) return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();
            var submission = db.Submissions.Find(gradeModel.SubmissionID);

            if (ModelState.IsValid)
            {
                try 
                {
                    // Prevent grading above TotalMarks natively
                    if (gradeModel.MarksAwarded > submission.Assignment.TotalMarks)
                    {
                        ModelState.AddModelError("", "Marks awarded cannot exceed the Total Marks (" + submission.Assignment.TotalMarks + ")!");
                        ViewBag.MaxMarks = submission.Assignment.TotalMarks;
                        ViewBag.StudentName = submission.Student.User.FullName;
                        ViewBag.AssignmentTitle = submission.Assignment.Title;
                        return View(gradeModel);
                    }

                    var existingGrade = db.Grades.FirstOrDefault(g => g.SubmissionID == gradeModel.SubmissionID);
                    if (existingGrade != null)
                    {
                        existingGrade.MarksAwarded = gradeModel.MarksAwarded;
                        existingGrade.Feedback = gradeModel.Feedback;
                        existingGrade.UpdatedAt = DateTime.Now;
                        existingGrade.LetterGrade = CalculateLetterGrade(gradeModel.MarksAwarded, submission.Assignment.TotalMarks);
                    }
                    else
                    {
                        gradeModel.LecturerID = lecturer.LecturerID;
                        gradeModel.GradedDate = DateTime.Now;
                        gradeModel.IsReleased = true; // Immediately available to student
                        gradeModel.ReleasedAt = DateTime.Now;
                        gradeModel.LetterGrade = CalculateLetterGrade(gradeModel.MarksAwarded, submission.Assignment.TotalMarks);
                        db.Grades.Add(gradeModel);
                    }

                    submission.Status = "Graded";
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Grade recorded successfully for " + submission.Student.User.FullName + "!";
                    return RedirectToAction("Submissions");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Database Sync Error: " + (ex.InnerException?.InnerException?.Message ?? ex.Message));
                }
            }

            ViewBag.MaxMarks = submission.Assignment.TotalMarks;
            ViewBag.StudentName = submission.Student.User.FullName;
            ViewBag.AssignmentTitle = submission.Assignment.Title;
            return View(gradeModel);
        }

        private string CalculateLetterGrade(decimal awarded, int total)
        {
            if (total == 0) return "F";
            decimal pct = (awarded / total) * 100;
            if (pct >= 90) return "A+";
            if (pct >= 80) return "A";
            if (pct >= 70) return "B";
            if (pct >= 60) return "C";
            if (pct >= 50) return "D";
            return "F";
        }
        // GET: Lecturer/UploadMaterial
        public ActionResult UploadMaterial()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any())
                return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();
            ViewBag.CourseID = new SelectList(db.Courses.Where(c => c.LecturerID == lecturer.LecturerID), "CourseID", "CourseName");
            return View();
        }

        // POST: Lecturer/UploadMaterial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadMaterial(Assignment material, HttpPostedFileBase uploadedFile)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Lecturers.Any())
                return RedirectToAction("Login", "Account");

            var lecturer = user.Lecturers.First();

            if (ModelState.IsValid)
            {
                material.LecturerID = lecturer.LecturerID;
                material.CreatedAt = DateTime.Now;
                material.AssignmentType = "Course Material"; // System Flag
                material.Deadline = DateTime.Now.AddYears(1); // Never practically expires
                material.TotalMarks = 0; // Not graded

                if (uploadedFile != null && uploadedFile.ContentLength > 0)
                {
                    material.AttachmentName = uploadedFile.FileName;
                    material.AttachmentSize = uploadedFile.ContentLength;
                    material.AttachmentType = uploadedFile.ContentType;
                    // Because this is a dummy save, we just save the local path string. Real servers would write to /App_Data/
                    material.AttachmentURL = "/App_Data/Uploads/" + uploadedFile.FileName; 
                }

                db.Assignments.Add(material);
                db.SaveChanges();
                return RedirectToAction("Dashboard");
            }

            ViewBag.CourseID = new SelectList(db.Courses.Where(c => c.LecturerID == lecturer.LecturerID), "CourseID", "CourseName", material.CourseID);
            return View(material);
        }
    }
}
