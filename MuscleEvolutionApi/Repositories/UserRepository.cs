using MuscleEvolutionApi.Entities;
using Microsoft.AspNetCore.Identity;
using MuscleEvolutionApi.Context;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MuscleEvolutionApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public Task<IEnumerable<User>> Login()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<User>> Logout()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<User>> Register(User user)
        {
            var passwordHasher = new PasswordHasher<object>();
            string hashPassword = passwordHasher.HashPassword(null, user.Password);
            // Verificar senha
            var result = passwordHasher.VerifyHashedPassword(null, hashPassword, user.Password);
            if (result == PasswordVerificationResult.Success)
            {
                user.Password = hashPassword;
                _context.Users.Add(user);
                _context.SaveChanges();
            }

            return null;


        }
    }
}
