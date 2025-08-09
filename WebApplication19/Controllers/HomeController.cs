using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication19.Models;
using WebApplication19.ViewModels;
namespace WebApplication19.Controllers
{
  public class HomeController : Controller
    {
    private static List<Album> albumler = new List<Album>();

    private static List<Tur> turler = new List<Tur>
    {
        new Tur { Id = 1, Ad = "Rock" },
        new Tur { Id = 2, Ad = "Pop" },
        new Tur { Id = 3, Ad = "Jazz" },
        new Tur { Id = 4, Ad = "Classical" },
        new Tur { Id = 5, Ad = "Hip-Hop" },
        new Tur { Id = 6, Ad = "Electronic" },
        new Tur { Id = 7, Ad = "Country" },
        new Tur { Id = 8, Ad = "Reggae" },
        new Tur { Id = 9, Ad = "Blues" },

    };

        private static int idSayaci = 1;

         public IActionResult Index()
        {
            ViewBag.Turler = turler;
            return View(albumler);
        }
        public IActionResult Ekle()
        {
            var vm = new AlbumEkleViewModel
            {
                yeniAlbum = new Album(),
                Turler = turler

            };      
            return View(vm);    
        }

        [HttpPost]

        public IActionResult Ekle(AlbumEkleViewModel model)
        {
            model.yeniAlbum.Id = idSayaci++;
            albumler.Add(model.yeniAlbum);
            return RedirectToAction("Index");

        }
        public IActionResult Sil(int id)
        {
            var silinecekAlbum = albumler.FirstOrDefault(a => a.Id == id);
            if(silinecekAlbum != null)
            {
                albumler.Remove(silinecekAlbum);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Guncelle(int id)
        {
            var alb = albumler.FirstOrDefault(a => a.Id == id);
            if (alb == null)
            {
                return NotFound();
            }
            var vm = new AlbumEkleViewModel
            {
                yeniAlbum = alb,
                Turler = turler
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Guncelle(AlbumEkleViewModel model)
        {
            var mevcutAlbum = albumler.FirstOrDefault(a => a.Id == model.yeniAlbum.Id);
            if (mevcutAlbum != null)
            {
                mevcutAlbum.Ad = model.yeniAlbum.Ad;
                mevcutAlbum.Sanatci = model.yeniAlbum.Sanatci;
                mevcutAlbum.TurId = model.yeniAlbum.TurId;
                mevcutAlbum.Sirket = model.yeniAlbum.Sirket;
                mevcutAlbum.CýkýsTarihi = model.yeniAlbum.CýkýsTarihi;
                mevcutAlbum.SarkiAdet = model.yeniAlbum.SarkiAdet;
              
            }
            return RedirectToAction("Index");
        }


        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
