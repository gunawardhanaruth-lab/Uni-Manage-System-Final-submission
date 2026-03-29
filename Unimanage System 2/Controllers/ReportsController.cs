using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Unimanage_System_2.Models;

namespace Unimanage_System_2.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        // Change UniManageDataModel to your actual database context name
        private UniManageDataModel db = new UniManageDataModel();

        // GET: Reports/CoursePopularity
        [Authorize(Roles = "Administrator,Lecturer")]
        public ActionResult CoursePopularity()
    {
        var popularityData = db.Enrollments
            .GroupBy(e => e.Course.CourseName)
            .Select(group => new PopularityReport // <--- Now using the official class
            {
                CourseName = group.Key,
                StudentCount = group.Count()
            }).ToList();

        ViewBag.PopularityData = popularityData;
        return View();
    }

    // GET: Reports/StudentPerformance
    [Authorize(Roles = "Administrator,Lecturer")]
    public ActionResult StudentPerformance()
    {
        var performanceData = db.Enrollments
            .Where(e => e.FinalGrade != null)
            .GroupBy(e => e.Course.CourseName)
            .Select(group => new PerformanceReport // <--- Now using the official class
            {
                CourseName = group.Key,
                AverageGrade = group.Average(e => e.FinalGrade)
            }).ToList();

        ViewBag.PerformanceData = performanceData;
        return View();
    }

    // GET: Reports/WorkloadAnalysis
    [Authorize(Roles = "Administrator,Lecturer")]
    public ActionResult WorkloadAnalysis()
    {
        var workloadData = db.Courses
            .GroupBy(c => c.Lecturer.User.FullName)
            .Select(group => new WorkloadReport // <--- Now using the official class
            {
                LecturerName = group.Key,
                CourseCount = group.Count()
            }).ToList();

        ViewBag.WorkloadData = workloadData;
        return View();
    }
}

// ==========================================
// HELPER CLASSES (This fixes the yellow error screen!)
// ==========================================
public class PopularityReport
{
    public string CourseName { get; set; }
    public int StudentCount { get; set; }
}

public class PerformanceReport
{
    public string CourseName { get; set; }
    public decimal? AverageGrade { get; set; }
}

public class WorkloadReport
{
    public string LecturerName { get; set; }
    public int CourseCount { get; set; }
}
}