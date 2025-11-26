using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UniversityManagement.Models;
using PagedList;

namespace UniversityManagement.Controllers
{
    public class StudentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Students
        public ActionResult Index(string searchString, string campusFilter, string sortOrder, int? page)
        {
            // 设置视图数据
            ViewBag.NameSortParam = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.AddressSortParam = sortOrder == "address" ? "address_desc" : "address";
            ViewBag.CampusSortParam = sortOrder == "campus" ? "campus_desc" : "campus";
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentCampusFilter = campusFilter;

            // 获取学生数据，包含校区信息
            IQueryable<Student> students = db.Students.Include(s => s.Campus);

            // 搜索逻辑
            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.Name.Contains(searchString));
            }

            // 校区筛选
            ViewBag.CampusFilter = new SelectList(db.UniversityCampuses, "ID", "Name", campusFilter);

            if (!string.IsNullOrEmpty(campusFilter))
            {
                int campusId = int.Parse(campusFilter);
                students = students.Where(s => s.CampusID == campusId);
            }

            // 排序逻辑
            switch (sortOrder)
            {
                case "name_desc":
                    students = students.OrderByDescending(s => s.Name);
                    break;
                case "address":
                    students = students.OrderBy(s => s.Address);
                    break;
                case "address_desc":
                    students = students.OrderByDescending(s => s.Address);
                    break;
                case "campus":
                    students = students.OrderBy(s => s.Campus.Name);
                    break;
                case "campus_desc":
                    students = students.OrderByDescending(s => s.Campus.Name);
                    break;
                default:
                    students = students.OrderBy(s => s.Name);
                    break;
            }

            // 分页逻辑 - 关键：这里必须返回 ToPagedList()
            int pageSize = 3;
            int pageNumber = (page ?? 1);

            // 确保返回的是 PagedList，不是 List
            return View(students.ToPagedList(pageNumber, pageSize));
        }

        // GET: Students/AdvancedSearch
        public ActionResult AdvancedSearch()
        {
            var viewModel = new StudentSearchViewModel
            {
                CampusList = new SelectList(db.UniversityCampuses, "ID", "Name")
            };
            return View(viewModel);
        }

        // POST: Students/AdvancedSearch
        [HttpPost]
        public ActionResult AdvancedSearch(StudentSearchViewModel searchModel)
        {
            // Initialize campus list
            searchModel.CampusList = new SelectList(db.UniversityCampuses, "ID", "Name");

            // Start query
            var students = db.Students.Include(s => s.Campus).AsQueryable();

            // Apply multiple search conditions
            if (!string.IsNullOrEmpty(searchModel.NameSearch))
            {
                students = students.Where(s => s.Name.Contains(searchModel.NameSearch));
            }

            if (!string.IsNullOrEmpty(searchModel.AddressSearch))
            {
                students = students.Where(s => s.Address.Contains(searchModel.AddressSearch));
            }

            if (searchModel.SelectedCampusId.HasValue)
            {
                students = students.Where(s => s.CampusID == searchModel.SelectedCampusId.Value);
            }

            searchModel.Students = students.ToList();
            return View(searchModel);
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
