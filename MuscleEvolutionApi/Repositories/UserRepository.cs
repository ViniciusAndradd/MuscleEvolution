using MuscleEvolutionApi.Entities;

namespace MuscleEvolutionApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        public Task<IEnumerable<User>> Login()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<User>> Logout()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<User>> Register(User user)
        {
            throw new NotImplementedException();
        }
    }
}
