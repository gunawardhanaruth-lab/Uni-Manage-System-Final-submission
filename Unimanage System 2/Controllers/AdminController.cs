using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Unimanage_System_2.Models;

namespace Unimanage_System_2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private UniManageDataModel db = new UniManageDataModel();

        public ActionResult Dashboard()
        {
            ViewBag.TotalStudents = db.Users.Count(u => u.Role.RoleName == "Student");
            ViewBag.TotalLecturers = db.Users.Count(u => u.Role.RoleName == "Lecturer");
            ViewBag.TotalCourses = db.Courses.Count();

            // Get last 5 users for activity log
            ViewBag.RecentUsers = db.Users.OrderByDescending(u => u.CreatedAt)
                                          .Take(5)
                                          .ToList();
            return View();
        }

        public ActionResult ManageCourses()
        {
            var courses = db.Courses.ToList();
            return View(courses);
        }

        [HttpGet]
        public ActionResult CreateCourse()
        {
            ViewBag.LecturerID = new SelectList(db.Lecturers.Select(l => new { l.LecturerID, Name = l.User.FullName }), "LecturerID", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCourse(Course course)
        {
            if (ModelState.IsValid)
            {
                course.IsActive = true;
                course.CreatedAt = DateTime.Now;
                db.Courses.Add(course);
                db.SaveChanges();
                return RedirectToAction("ManageCourses");
            }
            ViewBag.LecturerID = new SelectList(db.Lecturers.Select(l => new { l.LecturerID, Name = l.User.FullName }), "LecturerID", "Name", course.LecturerID);
            return View(course);
        }

        // GET: Admin/EditCourse/5
        [HttpGet]
        public ActionResult EditCourse(int id)
        {
            var course = db.Courses.Find(id);
            if (course == null) return HttpNotFound();

            ViewBag.LecturerID = new SelectList(db.Lecturers.Select(l => new { l.LecturerID, Name = l.User.FullName }), "LecturerID", "Name", course.LecturerID);
            return View(course);
        }

        // POST: Admin/EditCourse/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCourse(Course course)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Courses.Find(course.CourseID);
                if (existing != null)
                {
                    existing.CourseCode = course.CourseCode;
                    existing.CourseName = course.CourseName;
                    existing.Credits = course.Credits;
                    existing.Description = course.Description;
                    existing.EnrollmentLimit = course.EnrollmentLimit;
                    existing.LecturerID = course.LecturerID;
                    existing.IsActive = course.IsActive;
                    existing.Semester = course.Semester;
                    existing.AcademicYear = course.AcademicYear;
                    existing.UpdatedAt = DateTime.Now;

                    try 
                    {
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Course '" + existing.CourseName + "' updated successfully!";
                        return RedirectToAction("ManageCourses");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Unable to save changes. Error: " + (ex.InnerException?.InnerException?.Message ?? ex.Message));
                    }
                }
            }
            ViewBag.LecturerID = new SelectList(db.Lecturers.Select(l => new { l.LecturerID, Name = l.User.FullName }), "LecturerID", "Name", course.LecturerID);
            return View(course);
        }

        // POST: Admin/DeleteCourse/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCourse(int id)
        {
            var course = db.Courses.Find(id);
            if (course != null)
            {
                // Soft delete or hard delete; usually deactivated is safer
                course.IsActive = false;
                course.UpdatedAt = DateTime.Now;
                db.SaveChanges();
                // To actually hard delete: db.Courses.Remove(course);
            }
            return RedirectToAction("ManageCourses");
        }
    }
}