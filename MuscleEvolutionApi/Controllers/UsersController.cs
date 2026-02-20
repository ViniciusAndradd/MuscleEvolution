using Microsoft.AspNetCore.Mvc;
using MuscleEvolutionApi.Repositories;
using MuscleEvolutionApi.Entities;

namespace MuscleEvolutionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(string name, string email, string password)
        {
            var user = new User(name, email, password);
            var result = await _userRepository.Register(user);
            return Ok(result);
        }

    }
}
