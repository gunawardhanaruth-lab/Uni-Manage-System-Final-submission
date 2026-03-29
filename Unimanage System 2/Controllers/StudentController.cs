using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Unimanage_System_2.Models;

namespace Unimanage_System_2.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private UniManageDataModel db = new UniManageDataModel();

        // GET: Student/Dashboard
        public ActionResult Dashboard()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Students.Any())
                return RedirectToAction("Login", "Account");

            var student = user.Students.First();
            
            // Get enrolled courses
            var enrolledCourses = student.Enrollments.Select(e => e.Course).ToList();

            // Get upcoming assignments across enrolled courses
            var courseIds = enrolledCourses.Select(c => c.CourseID).ToList();
            var upcomingAssignments = db.Assignments
                                        .Where(a => courseIds.Contains(a.CourseID) && a.Deadline >= DateTime.Now)
                                        .OrderBy(a => a.Deadline)
                                        .Take(5)
                                        .ToList();

            ViewBag.EnrolledCount = enrolledCourses.Count;
            ViewBag.UpcomingAssignmentsCount = upcomingAssignments.Count;
            ViewBag.CurrentGPA = student.GPA ?? 0.0m;

            // Using tuple or dynamic model
            return View(student);
        }

        // GET: Student/Enroll
        public ActionResult Enroll()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Students.Any())
                return RedirectToAction("Login", "Account");

            var student = user.Students.First();
            var enrolledIds = student.Enrollments.Select(e => e.CourseID).ToList();
            
            var availableCourses = db.Courses.Where(c => c.IsActive && !enrolledIds.Contains(c.CourseID)).ToList();
            return View(availableCourses);
        }

        [HttpPost]
        public ActionResult Enroll(int courseId)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Students.Any()) return RedirectToAction("Login", "Account");

            var student = user.Students.First();
            var courseToEnroll = db.Courses.Find(courseId);

            if (courseToEnroll == null) return HttpNotFound();

            // RULE 1: Validation of Enrollment Limits
            int currentRosterSize = db.Enrollments.Count(e => e.CourseID == courseId);
            if (currentRosterSize >= courseToEnroll.EnrollmentLimit && courseToEnroll.EnrollmentLimit > 0)
            {
                TempData["ErrorMessage"] = "Course capability reached! This course is completely full.";
                return RedirectToAction("Enroll");
            }

            // RULE 2: Validation of Prerequisites
            if (courseToEnroll.PrerequisiteCourseID.HasValue)
            {
                int prereqId = courseToEnroll.PrerequisiteCourseID.Value;
                bool hasCompletedPrereq = db.Enrollments.Any(e => e.CourseID == prereqId && e.StudentID == student.StudentID);
                
                if (!hasCompletedPrereq)
                {
                    var prereqCourse = db.Courses.Find(prereqId);
                    string prereqName = prereqCourse != null ? prereqCourse.CourseName : "a prerequisite";
                    TempData["ErrorMessage"] = "You do not meet the prerequisites! You must pass " + prereqName + " before enrolling.";
                    return RedirectToAction("Enroll");
                }
            }

            // Check if already enrolled
            if (!db.Enrollments.Any(e => e.CourseID == courseId && e.StudentID == student.StudentID))
            {
                var enrollment = new Enrollment
                {
                    StudentID = student.StudentID,
                    CourseID = courseId,
                    EnrollmentDate = DateTime.Now,
                    Status = "Active"
                };
                db.Enrollments.Add(enrollment);
                
                // Track current enroll count
                courseToEnroll.CurrentEnrollCount = currentRosterSize + 1;
                
                db.SaveChanges();
                
                TempData["SuccessMessage"] = "Successfully enrolled in " + courseToEnroll.CourseName + "!";
            }

            return RedirectToAction("Dashboard");
        }

        // GET: Student/Assignments
        public ActionResult Assignments()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Students.Any())
                return RedirectToAction("Login", "Account");

            var student = user.Students.First();
            var enrolledIds = student.Enrollments.Select(e => e.CourseID).ToList();
            var assignments = db.Assignments.Where(a => enrolledIds.Contains(a.CourseID) && a.AssignmentType != "Course Material").ToList();

            ViewBag.StudentID = student.StudentID;
            return View(assignments);
        }
        // GET: Student/SubmitAssignment/5
        public ActionResult SubmitAssignment(int id)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Students.Any()) return RedirectToAction("Login", "Account");

            var assignment = db.Assignments.Find(id);
            if (assignment == null || assignment.AssignmentType == "Course Material") 
                return HttpNotFound();

            ViewBag.AssignmentTitle = assignment.Title;
            ViewBag.Deadline = assignment.Deadline;
            
            return View(new Submission { AssignmentID = id });
        }

        // POST: Student/SubmitAssignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitAssignment(Submission submission, HttpPostedFileBase uploadedFile)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || !user.Students.Any()) return RedirectToAction("Login", "Account");
            var student = user.Students.First();
            var assignment = db.Assignments.Find(submission.AssignmentID);

            if (uploadedFile != null && uploadedFile.ContentLength > 0)
            {
                submission.FileName = uploadedFile.FileName;
                submission.FileSize = uploadedFile.ContentLength;
                
                string ext = System.IO.Path.GetExtension(uploadedFile.FileName);
                submission.FileExtension = (ext != null && ext.Length > 10) ? ext.Substring(0, 10) : ext;
                
                submission.FilePath = "/App_Data/Submissions/" + uploadedFile.FileName;
            }
            else
            {
                // Force a file upload or text submission
                ModelState.AddModelError("", "You must upload a file to submit this assignment.");
                ViewBag.AssignmentTitle = assignment.Title;
                ViewBag.Deadline = assignment.Deadline;
                return View(submission);
            }

            submission.StudentID = student.StudentID;
            submission.SubmittedDate = DateTime.Now;
            submission.Status = "Submitted";
            submission.AttemptNumber = 1;
            submission.CreatedAt = DateTime.Now;

            // Late penalty calculation
            if (submission.SubmittedDate > assignment.Deadline)
            {
                submission.IsLate = true;
                submission.LateByMinutes = (int)(submission.SubmittedDate - assignment.Deadline).TotalMinutes;
            }
            else
            {
                submission.IsLate = false;
            }

            db.Submissions.Add(submission);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Successfully submitted " + assignment.Title + "!";
            return RedirectToAction("Assignments");
        }
    }
}
