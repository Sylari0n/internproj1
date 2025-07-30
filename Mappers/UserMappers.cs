using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.DTOs.User;
using api.Models;

namespace api.Mappers
{
    public static class UserMappers
    {
        public static User ToUserFromUserCreateDto(this UserCreateDto userCreateModel)
        {
            return new User
            {
                Role = userCreateModel.Role,
                Username = userCreateModel.Username,
                Password = userCreateModel.Password,
                Email = userCreateModel.Email
            };
        }

        public static User ToUserFromUserLoginDto(this UserLoginDto userLoginDto)
        {
            return new User
            {
                Username = userLoginDto.Username,
                Password = userLoginDto.Password,
            };
        }
    }
}