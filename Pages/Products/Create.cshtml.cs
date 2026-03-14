using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Models;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            _context.Products.Add(Product);
            _context.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}