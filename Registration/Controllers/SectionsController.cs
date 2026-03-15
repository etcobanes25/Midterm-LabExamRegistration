using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Registration.Models;
using Microsoft.AspNetCore.Mvc;
using Registration.Data;

namespace Registration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SectionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Section>>> GetSections()
        {
            var sections = await _context.Sections.ToListAsync();
            return Ok(sections);
        }

        [HttpPost]
        public async Task<ActionResult<Section>> CreateSection(Section section)
        {
            if (section == null)
                return BadRequest();

            _context.Sections.Add(section);
            await _context.SaveChangesAsync();

            return Ok(section);
        }
    }
}
