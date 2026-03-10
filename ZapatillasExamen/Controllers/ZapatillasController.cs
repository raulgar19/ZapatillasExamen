using Microsoft.AspNetCore.Mvc;
using ZapatillasExamen.Models;
using ZapatillasExamen.Repositories;

namespace ZapatillasExamen.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repo;

        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await this.repo.GetZapatillasAsync();

            return View(zapatillas);
        }

        public async Task<IActionResult> Details(int? posicion, int idzapatilla)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numeroRegistros = await this.repo.GetNumeroImagenesAsync(idzapatilla);
            int siguiente = posicion.Value + 1;

            if (siguiente > numeroRegistros)
            {
                siguiente = numeroRegistros;
            }

            int anterior = posicion.Value - 1;

            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["ULTIMO"] = numeroRegistros;
            ViewData["POSICION"] = posicion;

            Zapatilla zapatilla = await this.repo.FindZapatillaAsync(idzapatilla);
            ImagenZapatilla imagen = await this.repo.GetImagenByPosicionAsync(posicion.Value, idzapatilla);

            ImagenZapatillaModel model = new ImagenZapatillaModel
            {
                Registros = numeroRegistros,
                Zapatilla = zapatilla,
                Imagen = imagen,
            };

            return View(model);
        }

        public async Task<IActionResult> DetailsAjax(int? posicion, int idzapatilla)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numeroRegistros = await this.repo.GetNumeroImagenesAsync(idzapatilla);
            int siguiente = posicion.Value + 1;

            if (siguiente > numeroRegistros)
            {
                siguiente = numeroRegistros;
            }

            int anterior = posicion.Value - 1;

            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["ULTIMO"] = numeroRegistros;
            ViewData["POSICION"] = posicion;

            Zapatilla zapatilla = await this.repo.FindZapatillaAsync(idzapatilla);
            ImagenZapatilla imagen = await this.repo.GetImagenByPosicionAsync(posicion.Value, idzapatilla);

            ImagenZapatillaModel model = new ImagenZapatillaModel
            {
                Registros = numeroRegistros,
                Zapatilla = zapatilla,
                Imagen = imagen,
            };

            return View(model);
        }

        public async Task<IActionResult> _ZapatillasDetails(int idzapatilla, int posicion)
        {
            ImagenZapatilla imagen = await this.repo.GetImagenByPosicionAsync(posicion, idzapatilla);

            return PartialView("_ZapatillasDetailsView", imagen);
        }
    }
}