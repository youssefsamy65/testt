using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserApp.Data;
using UserApp.Models;
using WebApplication4.Repositery.Register_Repositery;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly Iregister _iregister;

        public RegisterController(Iregister iregister)
        {
            _iregister = iregister;
        }

        // GET: api/Register
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _iregister.GetUsersAsync();
            return Ok(users);   // wrap result in Ok()
        }

        // GET: api/Register/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
           var User = await _iregister.GetUserAsync(id);
            if (User == null) {
                return BadRequest();

            }
            return Ok(User);
        }


        // PUT: api/Register/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            var _user = await _iregister.UpdateUserAsync(id, user);
            if (_user == null) { 
                return BadRequest();
            }
            return Ok(_user);
        }

        // POST: api/Register
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)

        {
            user.Id = 0;
            await _iregister.PostUserAsync(user);

            return CreatedAtAction("GetUser", new { id = user.Id }, user);
        }

        // DELETE: api/Register/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user= await _iregister.DeleteUserAsync(id);
            if (user == false)
            {
                return BadRequest();
            }
            return Ok();
        }


    }
}
