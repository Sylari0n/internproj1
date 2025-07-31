using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Data;
using api.DTOs.Note;
using api.Enums;
using api.Mappers;
using Microsoft.AspNetCore.Authorization;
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

        // [HttpPost]
        // [Route("{userId}")]
        // public IActionResult Create([FromRoute] int userId, [FromBody] NoteCreateDto noteCreateDto)
        // {
        //     var noteModel = noteCreateDto.ToNoteFromNoteCreateDto();
        //     noteModel.UserId = userId;
        //     noteModel.DateCreated = DateTime.UtcNow;

        //     _context.Notes.Add(noteModel);
        //     _context.SaveChanges();

        //     return Ok(noteModel);
        // }

        [Authorize]
        [HttpPost]
        public IActionResult Create([FromBody] NoteCreateDto noteCreateDto)
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            var user = _context.Users.Find(currentUserId);
            if (user == null)
            {
                return Unauthorized();
            }

            var noteModel = noteCreateDto.ToNoteFromNoteCreateDto();
            noteModel.UserId = currentUserId;
            noteModel.DateCreated = DateTime.UtcNow;

            _context.Notes.Add(noteModel);
            _context.SaveChanges();

            return Ok("Note created!");
        }

        // [HttpGet("{userId}")]
        // public IActionResult GetAll([FromRoute] int userId)
        // {
        //     var user = _context.Users.Find(userId);
        //     if (user != null)
        //     {
        //         if (user.Role == UserRole.Admin)
        //         {
        //             var notes = _context.Notes
        //             .Select(n => n.ToNoteDto())
        //             .ToList();

        //             if (notes == null || notes.Count == 0)
        //             {
        //                 return NotFound("No note found!");
        //             }

        //             return Ok(notes);
        //         }

        //         else if (user.Role == UserRole.User)
        //         {
        //             var notes = _context.Notes
        //             .Where(n => n.UserId == userId)
        //             .Select(n => n.ToNoteDto())
        //             .ToList();

        //             if (notes == null || notes.Count == 0)
        //             {
        //                 return NotFound("No note found!");
        //             }

        //             return Ok(notes);
        //         }
        //     }

        //     return NotFound("User does not exists!");
        // }

        [Authorize]
        [HttpGet]
        public IActionResult GetAll()
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            var user = _context.Users.Find(currentUserId);
            if (user == null)
            {
                return Unauthorized();
            }

            if (user.Role == UserRole.Admin)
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

            if (user.Role == UserRole.User)
            {
                var notes = _context.Notes
                .Where(n => n.UserId == currentUserId)
                .Select(n => n.ToNoteDto())
                .ToList();

                if (notes == null || notes.Count == 0)
                {
                    return NotFound("No note found!");
                }

                return Ok(notes);
            }

            return Forbid();
        }


        [HttpPut]
        [Route("{userId}/{noteId}")]
        public IActionResult Update([FromRoute] int userId, [FromRoute] int noteId, [FromBody] NoteUpdateDto noteUpdateDto)
        {
            var user = _context.Users.Find(userId);
            if (user == null)
            {
                return NotFound("User not found!");
            }

            var note = _context.Notes.FirstOrDefault(x => x.Id == noteId);
            if (note == null)
            {
                return NotFound("Note not found!");
            }

            if (user.Role == UserRole.Admin || user.Id == note.UserId)
            {
                note.Title = noteUpdateDto.Title;
                note.Content = noteUpdateDto.Content;

                _context.SaveChanges();

                return Ok(note.ToNoteDto());
            }

            return NotFound("Action is forbidden!");


        }

        [HttpDelete]
        [Route("{userId}/{noteId}")]
        public IActionResult Delete([FromRoute] int userId, [FromRoute] int noteId)
        {
            var user = _context.Users.Find(userId);
            if (user == null)
            {
                return NotFound("User not found!");
            }
            if (user.Role != UserRole.Admin)
            {
                return NotFound("Action is forbidden!");
            }

            var note = _context.Notes.FirstOrDefault(x => x.Id == noteId);

            if (note == null)
            {
                return NotFound("Note not found!");

            }

            _context.Notes.Remove(note);
            _context.SaveChanges();

            return NoContent();
        }
    }
}