using ASP.NET_MVC.Data;
using ASP.NET_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ASP.NET_MVC.Controllers
{
    public class JokesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JokesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jokes - Public can view jokes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Jokes.ToListAsync());
        }

        // GET: Jokes/Details/5 - Public can view details//updted with comments stuff 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Jokes
                .Include(j => j.Comments) // ✅ loads comments too
                .FirstOrDefaultAsync(m => m.Id == id);

            if (joke == null) return NotFound();

            return View(joke);
        }

        // Only logged-in users can create
        [Authorize]
        public IActionResult Create() => View();

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Question,Answer")] Joke joke)
        {
            if (ModelState.IsValid)
            {
                _context.Add(joke);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(joke);
        }

        // Only logged-in users can edit
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var joke = await _context.Jokes.FindAsync(id);
            if (joke == null) return NotFound();
            return View(joke);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Question,Answer")] Joke joke)
        {
            if (id != joke.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(joke);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Jokes.Any(e => e.Id == joke.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(joke);
        }

        // Only logged-in users can delete
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var joke = await _context.Jokes.FirstOrDefaultAsync(m => m.Id == id);
            if (joke == null) return NotFound();
            return View(joke);
        }

        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joke = await _context.Jokes.FindAsync(id);
            if (joke != null) _context.Jokes.Remove(joke);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Only logged-in users can like
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(int id)
        {
            var joke = await _context.Jokes.FindAsync(id);
            if (joke == null) return NotFound();

            joke.Likes++;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Public can search jokes
        public IActionResult ShowSearchForm() => View();

        public async Task<IActionResult> ShowSearchResults(string searchQuery)
        {
            var jokes = from j in _context.Jokes select j;
            if (!string.IsNullOrEmpty(searchQuery))
            {
                jokes = jokes.Where(j => j.Question.Contains(searchQuery));
            }
            return View(await jokes.ToListAsync());
        }

        //comments: saving them while blocking null/empty content and redirecting back to details page
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddComment(int jokeId, string content)
        {
            // ❗ STRICT CHECK
            if (string.IsNullOrWhiteSpace(content))
            {
                return RedirectToAction("Details", new { id = jokeId });
            }

            var comment = new Comment
            {
                Content = content.Trim(),
                JokeId = jokeId
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = jokeId });
        }
    }
}