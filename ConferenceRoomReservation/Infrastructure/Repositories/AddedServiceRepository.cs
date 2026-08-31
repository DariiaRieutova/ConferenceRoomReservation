using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Data;
using ConferenceRoomReservation.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomReservation.Infrastructure.Repositories
{
    public class AddedServiceRepository : IAddedServiceRepository
    {
        private readonly ApplicationDbContext _context;

        public AddedServiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AddedServiceDomainEntity> CreateAddedService(AddedServiceDomainEntity addedService)
        {
            var addedServiceEntity = AddedServiceMapper.MapToEntity(addedService);

            await _context.AddedServices.AddAsync(addedServiceEntity);

            await _context.SaveChangesAsync();

            return AddedServiceMapper.MapToDomainEntity(addedServiceEntity);
        }

        public async Task<AddedServiceDomainEntity?> DeactivateAddedService(long id)
        {
            var addedServiceEntity = await _context.AddedServices.FindAsync(id);

            if (addedServiceEntity == null)
            {
                return null; //todo: add error handling
            }

            addedServiceEntity.IsActive = false;

            await _context.SaveChangesAsync();

            return AddedServiceMapper.MapToDomainEntity(addedServiceEntity);
        }

        public async Task<AddedServiceDomainEntity?> GetAddedServiceById(long id)
        {
            var addedServiceEntity = await _context.AddedServices.FindAsync(id);

            if (addedServiceEntity == null)
            {
                return null; //todo: add error handling
            }

            return AddedServiceMapper.MapToDomainEntity(addedServiceEntity);
        }

        public async Task<List<AddedServiceDomainEntity>> GetAddedServicesByIds(List<long> ids)
        {
            var addedServiceEntities = await _context.AddedServices
                 .Where(service => ids.Contains(service.Id))
                 .ToListAsync();

            return addedServiceEntities
                .Select(AddedServiceMapper.MapToDomainEntity)
                .ToList();
        }

        public async Task<List<AddedServiceDomainEntity>> GetAllAddedServices()
        {
            var addedServiceEntities = await _context.AddedServices.ToListAsync();

            return addedServiceEntities.Select(AddedServiceMapper.MapToDomainEntity).ToList();
        }

        public async Task<AddedServiceDomainEntity?> UpdateAddedService(long id, AddedServiceDomainEntity updatedAddedService)
        {
            var addedServiceEntity = await _context.AddedServices
                   .FirstOrDefaultAsync(cr => cr.Id == id);

            if (addedServiceEntity == null)
            {
                return null; //todo: add error handling
            }

            addedServiceEntity.Name = updatedAddedService.Name;
            addedServiceEntity.Price = updatedAddedService.Price;
            addedServiceEntity.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedAddedServiceDomainEntity = AddedServiceMapper.MapToDomainEntity(addedServiceEntity);

            return updatedAddedServiceDomainEntity;
        }
    }
}
