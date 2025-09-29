using PD421_MVC_Shop.Initializer;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using YourProjectNamespace.Models;

public class GameController : Controller
{
    private ApplicationDbContext db = new ApplicationDbContext();

    public ActionResult DeleteGame(int gameId)
    {
        try
        {
            var game = db.Games.FirstOrDefault(g => g.GameId == gameId);
            if (game == null) return HttpNotFound();

            string imageFolderPath = Server.MapPath("~/Content/GameImages/" + game.GameId);

            if (Directory.Exists(imageFolderPath))
            {
                var files = Directory.GetFiles(imageFolderPath);
                foreach (var file in files) System.IO.File.Delete(file);
                Directory.Delete(imageFolderPath);
            }

            db.Games.Remove(game);
            db.SaveChanges();

            return RedirectToAction("Index", "Game");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error: " + ex.Message);
            return View();
        }
    }
}
