using System.Threading;
using System.Threading.Tasks;
using NovieTech.API.Core.Interfaces;

namespace NovieTech.API.Infrastructure.Services.Security
{
    public class PermissionService : IPermissionService
    {
        public Task<bool> HasPermissionAsync(string permission, CancellationToken cancellationToken)
        {
            return Task.FromResult(true);
        }
    }
}
