using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.DTOs.Note;

namespace api.Mappers
{
    public static class NoteMappers
    {
        public static NoteDto ToNoteDto(this Note noteModel)
        {
            return new NoteDto
            {
                UserId = noteModel.UserId,
                Title = noteModel.Title,
                Content = noteModel.Content,
                DateCreated = noteModel.DateCreated
            };
        }
    }
}