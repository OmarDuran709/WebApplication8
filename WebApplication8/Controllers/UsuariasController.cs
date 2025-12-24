using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication8.Models;
using WebApplication8.Service;

namespace WebApplication8.Controllers
{
    public class UsuariasController : Controller
    {
        private readonly UsuariasRepository repository = new UsuariasRepository();

        // GET: Usuarias
        public ActionResult Index()
        {
            List<Usuarias> todos = new List<Usuarias>();
            
            try
            {
                
                todos = repository.ConsultaTodos;

            }
            catch (Exception ex)
            {

            
            }
            return View(todos);
        }

        // GET: Usuarias/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Usuarias/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Usuarias/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Usuarias/Edit/5
        public ActionResult Edit(int id)
        {
            // Reemplazar la línea en el método Edit(int id):
            // repository.ObtenerDatos(id);
            // por la siguiente línea:
            Usuarias usuaria = repository.ConsultaTodos.FirstOrDefault(u => u.Id == id);
            return View(usuaria); 
        }

        // POST: Usuarias/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Usuarias/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Usuarias/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
