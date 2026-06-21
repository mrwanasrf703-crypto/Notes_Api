using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication25.Models;

namespace WebApplication25.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly notesContext _context;

        public ValuesController(notesContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult GetNotes()
        {
            var notes = _context.Notes.ToList();
            return Ok(notes);
        }

        [HttpPost]
        public async Task<IActionResult> AddNote(Note note)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newNote = new Note
            {
                Name = note.Name,
                Email = note.Email,
                Description = note.Description,
                Date = DateTime.Now
            };
            try
            {            
                _context.Notes.Add(newNote);
                await _context.SaveChangesAsync();
                return Ok(newNote);

            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPut]
        public async Task<IActionResult> UpdateNote(Note note)
        {
            var existingNote = _context.Notes.Find(note.Id);
            if (existingNote == null)
            {
                return NotFound();
            }
            existingNote.Name = note.Name;
            existingNote.Email = note.Email;
            existingNote.Description = note.Description;
            existingNote.Date = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok(existingNote);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var existingNote = _context.Notes.Find(id);
            if (existingNote == null)
            {
                return NotFound();
            }
            _context.Notes.Remove(existingNote);
            await _context.SaveChangesAsync();
            return Ok(existingNote);
        }
    }
}
