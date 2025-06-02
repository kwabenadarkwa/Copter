using System.Threading.Tasks;

namespace Copter.Services.Interfaces;

public interface IAuthService
{
    
    Models.Employee? CurrentEmployee { get; }
    Task SetCurrentEmployeeAsync(Models.Employee employee);
    Task ClearCurrentEmployeeAsync();
    bool IsAuthenticated { get; }
}