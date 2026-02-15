using Microsoft.AspNetCore.Mvc;
using System.Linq;
using UserListSite.Data;

namespace UserListSite.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string name, string position, string sort)
        {
            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                users = users.Where(u => u.Name.Contains(name));

            if (!string.IsNullOrEmpty(position))
                users = users.Where(u => u.Position.Contains(position));

            users = sort switch
            {
                "age" => users.OrderBy(u => u.Age),
                "salary" => users.OrderBy(u => u.Salary),
                _ => users
            };

            return View(users.ToList());
        }
    }
}
