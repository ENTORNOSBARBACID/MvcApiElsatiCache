using Microsoft.AspNetCore.Mvc;
using MvcApiElsatiCache.Models;
using MvcApiElsatiCache.Repositories;
using MvcApiElsatiCache.Service;

namespace MvcApiElsatiCache.Controllers
{
    public class CochesController : Controller
    {
        private RepositoryCoches repo;
        private ServiecAWSCache cache;
        public CochesController(RepositoryCoches repo, ServiecAWSCache cache)
        {
            this.cache = cache;
            this.repo = repo;
        }
        public IActionResult Index()
        {
            List<Coche> coches = this.repo.GetCoches();
            return View(coches);
        }
        public IActionResult Details(int id)
        {
            Coche coches = this.repo.FindCoche(id);
            return View(coches);
        }
        public async Task<IActionResult> Favoritos()
        {
            List<Coche> car = await this.cache.GetCocheAsync();
            return View(car);
        }
        public async Task<IActionResult> SeleccionarFavoritos(int id)
        {
            Coche car = this.repo.FindCoche(id);
            await this.cache.AddFavoritoAsync(car);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> EliminarFavoritos(int id)
        {
            await this.cache.DeleteCocheAsync(id);
            return RedirectToAction("Index");
        }
    }
}
