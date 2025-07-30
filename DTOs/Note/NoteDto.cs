using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.DTOs.Note
{
    public class NoteDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = String.Empty;
        public string Content { get; set; } = String.Empty;
        public DateTime DateCreated { get; set; }
    }
}