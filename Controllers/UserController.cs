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
using api.Services.Security;

namespace api.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly DBContext _context;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwtService;

        public UserController(
            DBContext context,
            PasswordService passwordService,
            JwtService jwtService
            )
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        // [HttpPost]
        // public IActionResult Create([FromBody] UserCreateDto userCreateDto)
        // {
        //     var userModel = userCreateDto.ToUserFromUserCreateDto();
        //     _context.Users.Add(userModel);
        //     _context.SaveChanges();
        //     ///////
        //     return Ok(userModel);
        //     ///////
        // }


        // add username uniqueness
        [HttpPost("register")]
        public IActionResult Register([FromBody] UserCreateDto userCreateDto)
        {
            var newUser = userCreateDto.ToUserFromUserCreateDto();
    
            newUser.Password = _passwordService.HashPassword(newUser, userCreateDto.Password);

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Ok("User created!");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto userLoginDto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == userLoginDto.Username);
            if (user == null)
            {
                return Unauthorized();
            }

            bool passValid = _passwordService.VerifyPassword(user, user.Password, userLoginDto.Password);
            if (!passValid)
            {
                return Unauthorized();
            }

            var token = _jwtService.GenerateJwtToken(user);

            return Ok(new {token});
        }
    }
}