using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ontap2.Data;
using ontap2.Models;

namespace ontap2.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index()
        {
            var data = from p in ldata.P
                       join c in ldata.C on p.cid equals c.cid
                       select new Models.ViewModel
                       {
                           pid = p.pid,
                           pname = p.pname,
                           mota = p.mota,
                           cname = c.cname
                       };
            return View(data);
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var Pr = ldata.P.FirstOrDefault(p => p.pid == id);
            var Cr = ldata.C.FirstOrDefault(c => c.cid == Pr.cid);
            var ViewModel = new Models.ViewModel
            {
                pid = Pr.pid,
                pname = Pr.pname,
                mota = Pr.mota,
                cname = Cr.cname
            };
            return View(ViewModel);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.cid = new SelectList(ldata.C, "cid", "cname");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product newP)
        {
            if (ModelState.IsValid)
            {
                newP.pid = ldata.P.Count + 1;
                ldata.P.Add(newP);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.cid = new SelectList(ldata.C, "cid", "cname", newP.cid);
            return View(newP);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var P = ldata.P.FirstOrDefault(p => p.pid == id);
            if(P == null)
            {
                return NotFound();
            }
            ViewBag.cid = new SelectList(ldata.C, "cid", "cname", P.cid);
            return View(P);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Models.Product editP)
        {
            if (ModelState.IsValid)
            {
                var P = ldata.P.FirstOrDefault(p => p.pid == editP.pid);
                if(P == null)
                {
                    return NotFound();
                }
                P.pname = editP.pname;
                P.mota = editP.mota;
                return RedirectToAction(nameof(Index));
            }
            return View(editP);
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var P = ldata.P.FirstOrDefault(p => p.pid == id);
            if(P == null)
            {
                return NotFound();
            }
            var C = ldata.C.FirstOrDefault(c => c.cid == P.cid);
            ViewBag.cname = C?.cname;
            return View(P);
        }

        // POST: ProductController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var Pr = ldata.P.FirstOrDefault(p => p.pid == id);
            if(Pr == null)
            {
                return NotFound();
            }
            ldata.P.Remove(Pr);
            return RedirectToAction(nameof(Index));
        }
    }
}
