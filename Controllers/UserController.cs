using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Enums;
using api.Models;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.DTOs.Note;
using api.DTOs.User;

namespace api.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly DBContext _context;

        public UserController(DBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create([FromBody] UserCreateDto userCreateDto)
        {
            var userModel = userCreateDto.ToUserFromUserCreateDto();
            _context.Users.Add(userModel);
            _context.SaveChanges();
            ///////
            return Ok(userModel);
            ///////
        }

        
    }
}