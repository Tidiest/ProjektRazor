using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProjektRazor.Pages
{
    public class NwdModel : PageModel
    {
        public int Wynik { get; set; } = -1;
        public string Metoda { get; set; } = "";

        public void OnPost(int a, int b, string metoda)
        {
            if (metoda == "rek")
            {
                Wynik = NwdRek(a, b);
                Metoda = "Rekurencyjna";
            }
            else
            {
                Wynik = NwdIter(a, b);
                Metoda = "Iteracyjna";
            }
        }

        private int NwdIter(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        private int NwdRek(int a, int b)
        {
            if (b == 0)
                return a;
            return NwdRek(b, a % b);
        }
    }
}
