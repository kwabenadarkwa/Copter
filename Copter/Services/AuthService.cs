using System.Threading.Tasks;
using Copter.Services.Interfaces;

namespace Copter.Services;


public class AuthService : IAuthService
{
    private Models.Employee? _currentEmployee;
    
    public Models.Employee? CurrentEmployee => _currentEmployee;
    public bool IsAuthenticated => _currentEmployee != null;

    public Task SetCurrentEmployeeAsync(Models.Employee employee)
    {
        _currentEmployee = employee;
        return Task.CompletedTask;
    }

    public Task ClearCurrentEmployeeAsync()
    {
        _currentEmployee = null;
        return Task.CompletedTask;
    }
}
