using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using JosselynGuevara_AdrianFreire_MVC_Pokemon.Models;

namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Controllers
{
    public class PokemonsController : Controller
    {
        private PokemonContext db = new PokemonContext();

        // GET: Pokemons
        public ActionResult Index()
        {
            var pokemones = db.Pokemones.Include(p => p.Entrenador);
            return View(pokemones.ToList());
        }

        // GET: Pokemons/Details/5
        public ActionResult Details(int? id)
        {
            
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pokemon pokemon = db.Pokemones.Find(id);
            if (pokemon == null)
            {
                return HttpNotFound();
            }
            return View(pokemon);
        }

        // GET: Pokemons/Create
        public ActionResult Create()
        {
            ViewBag.EntrenadorId = new SelectList(db.Entrenadores, "Id", "NombreEntrenador");
            return View();
        }

        // POST: Pokemons/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Nombre,Tipo,NivelPoder,Habilidad,EntrenadorId")] Pokemon pokemon)
        {
            if (ModelState.IsValid)
            {
                db.Pokemones.Add(pokemon);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.EntrenadorId = new SelectList(db.Entrenadores, "Id", "NombreEntrenador", pokemon.EntrenadorId);
            return View(pokemon);
        }

        // GET: Pokemons/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pokemon pokemon = db.Pokemones.Find(id);
            if (pokemon == null)
            {
                return HttpNotFound();
            }
            ViewBag.EntrenadorId = new SelectList(db.Entrenadores, "Id", "NombreEntrenador", pokemon.EntrenadorId);
            return View(pokemon);
        }

        // POST: Pokemons/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Tipo,NivelPoder,Habilidad,EntrenadorId")] Pokemon pokemon)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pokemon).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.EntrenadorId = new SelectList(db.Entrenadores, "Id", "NombreEntrenador", pokemon.EntrenadorId);
            return View(pokemon);
        }

        // GET: Pokemons/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pokemon pokemon = db.Pokemones.Find(id);
            if (pokemon == null)
            {
                return HttpNotFound();
            }
            return View(pokemon);
        }

        // POST: Pokemons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Pokemon pokemon = db.Pokemones.Find(id);
            db.Pokemones.Remove(pokemon);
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
