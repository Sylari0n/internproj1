using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Threading.Tasks;
using api.Data;
using api.Enums;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/note")]
    public class NoteController : ControllerBase
    {

        private readonly DBContext _context;


        public NoteController(DBContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public IActionResult GetAll([FromRoute] int userId)
        {
            var user = _context.Users.Find(userId);

            if (user != null)
            {
                if (user.Id == (int)UserRole.Admin)
                {
                    var notes = _context.Notes
                    .Select(n => n.ToNoteDto())
                    .ToList();

                    if (notes == null || notes.Count == 0)
                    {
                        return NotFound("No note found!");
                    }

                    return Ok(notes);
                }

                else if (user.Id == (int)UserRole.User)
                {
                    var notes = _context.Notes
                    .Where(n => n.UserId == userId)
                    .Select(n => n.ToNoteDto())
                    .ToList();

                    if (notes == null || notes.Count == 0)
                    {
                        return NotFound("No note found");
                    }

                    return Ok(notes);
                }
            }

            return NotFound("User does not exists!");
        }
    }
}