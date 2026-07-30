using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DBFirst.Models;

namespace DBFirst.Controllers
{
    public class LgnTablesController : Controller
    {
        private MVCEntities db = new MVCEntities();

        // GET: LgnTables
        public ActionResult Index()
        {
            return View(db.LgnTables.ToList());
        }

        // GET: LgnTables/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LgnTable lgnTable = db.LgnTables.Find(id);
            if (lgnTable == null)
            {
                return HttpNotFound();
            }
            return View(lgnTable);
        }

        // GET: LgnTables/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LgnTables/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "LID,Username,Password")] LgnTable lgnTable)
        {
            if (ModelState.IsValid)
            {
                db.LgnTables.Add(lgnTable);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(lgnTable);
        }

        // GET: LgnTables/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LgnTable lgnTable = db.LgnTables.Find(id);
            if (lgnTable == null)
            {
                return HttpNotFound();
            }
            return View(lgnTable);
        }

        // POST: LgnTables/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "LID,Username,Password")] LgnTable lgnTable)
        {
            if (ModelState.IsValid)
            {
                db.Entry(lgnTable).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(lgnTable);
        }

        // GET: LgnTables/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LgnTable lgnTable = db.LgnTables.Find(id);
            if (lgnTable == null)
            {
                return HttpNotFound();
            }
            return View(lgnTable);
        }

        // POST: LgnTables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LgnTable lgnTable = db.LgnTables.Find(id);
            db.LgnTables.Remove(lgnTable);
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
