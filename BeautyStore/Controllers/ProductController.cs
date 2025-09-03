using BeautyStore.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyStore.Controllers
{
    public class ProductController : Controller
    {
        ProductDAL dal = new ProductDAL();
        // READ: Show all products
        // GET: Product
        public ActionResult Index()
        {
            var products = dal.GetAllProducts();
            return View(products);
        }
        // CREATE: Show form
        public ActionResult Create()
        {
            return View();
        }
        // CREATE: Handle form submission
        [HttpPost]
        public ActionResult Create(Models.BeautyProduct product)
        {
            if (ModelState.IsValid)
            {
                dal.AddProduct(product);
                return RedirectToAction("Index");
            }
            return View(product);
        }
        // READ: Show product details
        public ActionResult Details(int id)
        {
            var product = dal.GetProductById(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
        // UPDATE: Show edit form
        public ActionResult Edit(int id)
        {
            var product = dal.GetProductById(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
        // UPDATE: Handle edit form submission
        [HttpPost]
        public ActionResult Edit(Models.BeautyProduct product)
        {
            if (ModelState.IsValid)
            {
                dal.UpdateProduct(product);
                return RedirectToAction("Index");
            }
            return View(product);
        }
        // DELETE: Show delete confirmation
        public ActionResult Delete(int id)
        {
            var product = dal.GetProductById(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
        // DELETE: Handle delete confirmation
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            dal.DeleteProduct(id);
            return RedirectToAction("Index");
        }
    }
}