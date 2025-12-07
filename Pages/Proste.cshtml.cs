using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProjektRazor.Pages
{
    public class ProsteModel : PageModel
    {
        public List<int>? LiczbyPierwsze { get; set; }

        public void OnPost(int start, int end)
        {
            LiczbyPierwsze = new List<int>();
            if (start < 0 || end < 0 || start > end)
            {
                return;
            }

            for (int i = Math.Max(start, 2); i <= end; i++)
            {
                if (IsPrime(i))
                    LiczbyPierwsze.Add(i);
            }
        }

        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                    return false;
            }
            return true;
        }

    }
}
