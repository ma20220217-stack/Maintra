using Maintra.Models;
using Maintra.ViewModels;
using Maintra.Repositories.IRepositories;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace Maintra.Repositories
{
    public class RequestService : IRequestService
    {
        private readonly IRepository<Request> _requestRepository;

        public RequestService(IRepository<Request> requestRepository)
        {
            _requestRepository = requestRepository;
        }

        public async Task<RequestVM> CreateRequestAsync(RequestVM vm, string userId, CancellationToken cancellationToken = default)
        {
            var request = new Request()
            {
                ApplicationUserId = userId,
                CreatedAt = DateTime.UtcNow,
                Description = vm.Description,
                Status = vm.Status,
                LocationId = vm.locationId

            };

            await _requestRepository.AddAsync(request, cancellationToken);
            await _requestRepository.CommitAsync(cancellationToken);

            return vm;
        }

        public async Task<RequestVM?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _requestRepository.GetOneAsync(r => r.Id == id, cancellationToken: cancellationToken);
            return entity?.Adapt<RequestVM>();
        }

        public async Task<IEnumerable<RequestVM>> GetUserRequestsAsync(string userId, CancellationToken cancellationToken = default)
        {
            var entities = await _requestRepository.GetAsync(r => r.ApplicationUserId == userId, cancellationToken: cancellationToken);
            return entities.Adapt<IEnumerable<RequestVM>>();
        }

        public async Task<RequestVM> UpdateRequestAsync(RequestVM vm, CancellationToken cancellationToken = default)
        {
            var entity = await _requestRepository.GetOneAsync(r => r.Id == vm.Id, cancellationToken: cancellationToken);
            if (entity is null) throw new Exception("Request not found");

            vm.Adapt(entity);
            _requestRepository.Update(entity);
            await _requestRepository.CommitAsync(cancellationToken);

            return entity.Adapt<RequestVM>();
        }

        public async Task DeleteRequestAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _requestRepository.GetOneAsync(r => r.Id == id, cancellationToken: cancellationToken);
            if (entity is null) throw new Exception("Request not found");

            _requestRepository.Delete(entity);
            await _requestRepository.CommitAsync(cancellationToken);
        }
    }
}