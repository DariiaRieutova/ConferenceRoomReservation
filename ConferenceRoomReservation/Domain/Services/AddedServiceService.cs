using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.DTO.AddedServices;
using ConferenceRoomReservation.Domain.Interfaces.Repositories;
using ConferenceRoomReservation.Domain.Interfaces.Services;

namespace ConferenceRoomReservation.Domain.Services
{
    public class AddedServiceService : IAddedServiceService
    {
        private readonly IAddedServiceRepository _addedServiceRepository;

        public AddedServiceService(IAddedServiceRepository addedServiceRepository)
        {
            _addedServiceRepository = addedServiceRepository;
        }

        public async Task<AddedServiceResponse> CreateAddedService(CreateAddedServiceRequest request)
        {
            var addedService = new AddedServiceDomainEntity
            {
                Name = request.Name,
                Price = request.Price,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdAddedService = await _addedServiceRepository.CreateAddedService(addedService);

            return new AddedServiceResponse
            {
                Id = createdAddedService.Id,
                Name = createdAddedService.Name,
                Price = createdAddedService.Price
            };

        }

        public async Task<DeactivateAddedServiceResponse?> DeactivateAddedService(DeactivateAddedServiceRequest request)
        {
            var deactivatedService = await _addedServiceRepository.DeactivateAddedService(request.Id);

            if (deactivatedService == null)
            {
                return null; // todo: add error handling
            }

            return new DeactivateAddedServiceResponse
            {
                Id = request.Id,
                Message = "Added service deactivated successfully"
            };
        }

        public async Task<List<AddedServiceResponse>> GetAddedServicesByIds(List<long> ids)
        {
            var addedServices = await _addedServiceRepository.GetAddedServicesByIds(ids);

            return addedServices.Select(addedService => new AddedServiceResponse
            {
                Id = addedService.Id,
                Name = addedService.Name,
                Price = addedService.Price
            }).ToList();
        }

        public async Task<List<AddedServiceResponse>> GetAllAddedServices()
        {
            var allAddedServices = await _addedServiceRepository.GetAllAddedServices();
            
            return allAddedServices.Select(addedService => new AddedServiceResponse
            {
                Id = addedService.Id,
                Name = addedService.Name,
                Price = addedService.Price
            }).ToList();
        }

        public async Task<AddedServiceResponse?> UpdateAddedService(UpdateAddedServiceRequest request) //todo: double search in DB, first for existing service, second for update. Can be optimized with one query
        {
            var existingAddedService = await _addedServiceRepository.GetAddedServiceById(request.Id);

            if (existingAddedService == null)
            {
                return null; // todo: add error handling
            }

            existingAddedService.Name = request.NewName;

            existingAddedService.Price = request.NewPrice;

            var updatedAddedService =
                await _addedServiceRepository.UpdateAddedService(
                    request.Id,
                    existingAddedService);

            if (updatedAddedService == null)
            {
                return null; // todo: add error handling
            }

            return new AddedServiceResponse
            {
                Id = updatedAddedService.Id,
                Name = updatedAddedService.Name,
                Price = updatedAddedService.Price
            };
        }
    }
}
