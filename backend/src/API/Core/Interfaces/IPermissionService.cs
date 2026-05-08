using System.Threading;
using System.Threading.Tasks;

namespace NovieTech.API.Core.Interfaces
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(string permission, CancellationToken cancellationToken);
    }
}
