using UniversitySystem.Core.Models;

namespace UniversitySystem.Core.Repository
{
    public interface ILoginRepository
    {
        User? Authentication(Login login);
    }
}