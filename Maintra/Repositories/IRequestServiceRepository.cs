using Maintra.Models;
using Maintra.ViewModels;

namespace Maintra.Repositories.IRepositories
{
    public interface IRequestService
    {
        Task<RequestVM> CreateRequestAsync(RequestVM vm, string userId, CancellationToken cancellationToken = default);
        Task<RequestVM?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<RequestVM>> GetUserRequestsAsync(string userId, CancellationToken cancellationToken = default);
        Task<RequestVM> UpdateRequestAsync(RequestVM vm, CancellationToken cancellationToken = default);
        Task DeleteRequestAsync(int id, CancellationToken cancellationToken = default);
    }
}