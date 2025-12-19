using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using API_MVC;

namespace API_MVC.Controllers
{
    public class stud_tabController : Controller
    {
        private Stud_tabEntities db = new Stud_tabEntities();

        // GET: stud_tab
        public ActionResult Index()
        {
            //return View(db.stud_tab.ToList());
            using (var client = new HttpClient())
            {
                IEnumerable<stud_tab> student = null;

                client.BaseAddress = new Uri("http://localhost:56729/api/API/");
                var responseTask = client.GetAsync("getWebapitab");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readtask = result.Content.ReadAsAsync<IList<stud_tab>>();
                    readtask.Wait();
                    student = readtask.Result;

                }
                else
                {
                    student = Enumerable.Empty<stud_tab>();
                }
                return View(student);
            }
        }

        // GET: stud_tab/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            stud_tab student = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:56729/api/API/");
                var response = client.GetAsync($"getapitab/{id}");
                response.Wait();
                var result = response.Result;
                if (result.IsSuccessStatusCode)
                {
                    var read = result.Content.ReadAsAsync<stud_tab>();
                    read.Wait();
                    student = read.Result;
                }
                else
                {
                    student = new stud_tab();
                }
            }
            return View(student);

        }
    //    stud_tab stud_tab = db.stud_tab.Find(id);
    //    if (stud_tab == null)
    //    {
    //        return HttpNotFound();
    //}
     


    // GET: stud_tab/Create
    public ActionResult Create()
        {
            return View();
        }

        // POST: stud_tab/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,Name,Age,Mark")] stud_tab Stud_tab)
        {
            if (ModelState.IsValid)
            {
                //    db.stud_tab.Add(stud_tab);
                //    db.SaveChanges();
                using (var client=new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:56729/api/API/");
                    var postTask = client.PostAsJsonAsync<stud_tab>("postwebapitab", Stud_tab);
                    postTask.Wait();
                    var Result = postTask.Result;
                    if(Result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    return View(Stud_tab);
                }
               

            }

            return View(Stud_tab);
        }

        // GET: stud_tab/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            stud_tab stud_tab = db.stud_tab.Find(id);
            if (stud_tab == null)
            {
                return HttpNotFound();
            }
            return View(stud_tab);
        }

        // POST: stud_tab/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,Name,Age,Mark")] stud_tab stud_tab)
        {
            if (ModelState.IsValid)
            {
                db.Entry(stud_tab).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(stud_tab);
        }

        // GET: stud_tab/Delete/5
        public ActionResult Delete(int? id)
        {
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                stud_tab student = null;
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:56729/api/API/");
                    var response = client.GetAsync($"getdelapitab/{id}");
                    response.Wait();
                    var result = response.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var read = result.Content.ReadAsAsync<stud_tab>();
                        read.Wait();
                        student = read.Result;
                    }
                    else
                    {
                        student = new stud_tab();
                    }
                }
                return View(student);



            }

        }

        // POST: stud_tab/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {

            stud_tab stud_tab = db.stud_tab.Find(id);
            db.stud_tab.Remove(stud_tab);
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
