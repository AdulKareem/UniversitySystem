using UniversitySystem.Core.Models;

namespace UniversitySystem.Core.Service
{
    public interface ILoginService
    {
        string? Authentication(Login login);
    }
}