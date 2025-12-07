using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjektRazor.Models;

namespace ProjektRazor.Pages
{
    public class KsiazkaModel : PageModel
    {
        public Ksiazka? Ksiazka { get; set; }
        public void OnPost(string tytul, string autor, int rok, int liczbastron, string gatunek, string wydawnictwo, string jezyk)
        {
            Ksiazka = new Ksiazka
            {
                Tytul = tytul,
                Autor = autor,
                Rok = rok,
                LiczbaStron = liczbastron,
                Gatunek = gatunek,
                Wydawnictwo = wydawnictwo,
                Jezyk = jezyk
            };
        }
    }
}
