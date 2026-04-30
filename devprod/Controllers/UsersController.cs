using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using devprod.Data;
using devprod.Models;

namespace devprod.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 GET (больше лимит)
        [HttpGet]
        [EnableRateLimiting("read")]
        public IActionResult GetAll()
        {
            return Ok(_context.Users.ToList());
        }

        // 🔹 GET by id
        [HttpGet("{id}")]
        [EnableRateLimiting("read")]
        public IActionResult GetById(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // 🔹 POST (меньше лимит)
        [HttpPost]
        [EnableRateLimiting("write")]
        public IActionResult Create(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }

        // 🔹 PUT
        [HttpPut("{id}")]
        [EnableRateLimiting("write")]
        public IActionResult Update(int id, User updatedUser)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.Name = updatedUser.Name;
            _context.SaveChanges();

            return Ok(user);
        }

        // 🔹 DELETE
        [HttpDelete("{id}")]
        [EnableRateLimiting("write")]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();

            return NoContent();
        }
    }
}