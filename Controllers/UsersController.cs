using AutoMapper;
using Lesson16.DTOs;
using Lesson16.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lesson16.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;

        public UsersController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet("basic")]
        public ActionResult<UserDto> GetBasic()
        {
            var user = new User { Id = 1, Name = "Alice", Email = "alice@example.com" };
            var dto = _mapper.Map<UserDto>(user);
            return Ok(dto);
        }

        [HttpGet("nested")]
        public ActionResult<IEnumerable<UserDto>> GetNested()
        {
            var users = new List<User>
            {
                new User { Name = "Bob", Address = new Address { City = "Kyiv", Street = "Main 1" } },
                new User { Name = "Kate", Address = new Address { City = "Lviv", Street = "Green 5" } }
            };
            var dtos = _mapper.Map<List<UserDto>>(users);
            return Ok(dtos);
        }

        [HttpGet("roles")]
        public ActionResult<IEnumerable<UserDto>> GetWithRoles()
        {
            var users = new List<User>
            {
                new User { Name = "John", Roles = new List<Role> { new Role { Name = "Admin" }, new Role { Name = "Guest" } } },
                new User { Name = "Marta", Roles = new List<Role> { new Role { Name = "User" } } }
            };
            var dtos = _mapper.Map<List<UserDto>>(users);
            return Ok(dtos);
        }
    }
}
