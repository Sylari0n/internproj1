using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.DTOs.Note;
using Npgsql.Replication;

namespace api.Mappers
{
    public static class NoteMappers
    {

        public static Note ToNoteFromNoteCreateDto(this NoteCreateDto noteCreateDto)
        {
            return new Note
            {
                Title = noteCreateDto.Title,
                Content = noteCreateDto.Content
            };
        }

        public static NoteDto ToNoteDto(this Note noteModel)
        {
            return new NoteDto
            {
                Id = noteModel.Id,
                UserId = noteModel.UserId,
                Title = noteModel.Title,
                Content = noteModel.Content,
                DateCreated = noteModel.DateCreated
            };
        }

        public static Note ToNoteFromNoteUpdateDto(this NoteUpdateDto noteUpdateDto)
        {
            return new Note
            {
                Title = noteUpdateDto.Title,
                Content = noteUpdateDto.Content
            };
        }
    }
}