using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaMVC.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly BibliotecaContext _context;

        public DetailsModel(BibliotecaContext context)
        {
            _context = context;
        }

        public Libro Libro { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros.FirstOrDefaultAsync(m => m.LibroId == id);

            if (libro is not null)
            {
                Libro = libro;

                return Page();
            }

            return NotFound();
        }
    }
}
