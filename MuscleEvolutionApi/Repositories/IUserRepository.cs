using MuscleEvolutionApi.Entities;

namespace MuscleEvolutionApi.Repositories
{
    public interface IUserRepository
    {
        public Task<IEnumerable<User>> Login();
        public Task<IEnumerable<User>> Logout();
        public Task<IEnumerable<User>> Register(User user);
    }
}
