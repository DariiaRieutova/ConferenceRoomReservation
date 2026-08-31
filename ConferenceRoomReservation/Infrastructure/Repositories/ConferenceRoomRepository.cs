using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Contracts;
using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Data;
using ConferenceRoomReservation.Infrastructure.Entities;
using ConferenceRoomReservation.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomReservation.Infrastructure.Repositories
{
    public class ConferenceRoomRepository : IConferenceRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public ConferenceRoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ConferenceRoomDomainEntity> CreateNewConferenceRoom(ConferenceRoomDomainEntity conferenceRoom)
        {
            var conferenceRoomEntity = ConferenceRoomMapper.MapToEntity(conferenceRoom);

            await _context.ConferenceRooms.AddAsync(conferenceRoomEntity);

            await _context.SaveChangesAsync();

            return ConferenceRoomMapper.MapToDomainEntity(conferenceRoomEntity);
        }

        public async Task<ConferenceRoomDomainEntity?> DeactivateConferenceRoom(long id)
        {
            var conferenceRoomEntity = await _context.ConferenceRooms.FirstOrDefaultAsync(cr => cr.Id == id);

            if (conferenceRoomEntity == null)
            {
                return null; //todo: add error handling
            }

            conferenceRoomEntity.IsActive = false;

            await _context.SaveChangesAsync();

            return ConferenceRoomMapper.MapToDomainEntity(conferenceRoomEntity);
        }

        public async Task<List<ConferenceRoomDomainEntity>> GetAll()
        {
            var conferenceRoomEntities = await _context.ConferenceRooms.ToListAsync();

            var conferenceRoomDomainEntities = conferenceRoomEntities.Select(ConferenceRoomMapper.MapToDomainEntity).ToList();

            return conferenceRoomDomainEntities;
        }

        public async Task<ConferenceRoomDomainEntity?> GetById(long id)
        {
            var conferenceRoomEntity = await _context.ConferenceRooms.FirstOrDefaultAsync(cr => cr.Id == id);

            if (conferenceRoomEntity == null)
            {
                return null; //todo: add error handling
            }

            return ConferenceRoomMapper.MapToDomainEntity(conferenceRoomEntity);
        }

        public async Task<List<ConferenceRoomDomainEntity>> SearchAvailableConferenceRooms(
            DateTime startTime,
            DateTime endTime,
            int capacity)
        {
            var availableConferenceRooms = await _context.ConferenceRooms
                .Where(cr => cr.Capacity >= capacity && cr.IsActive)
                .Where(cr => !_context.Orders
                    .Any(o => o.ConferenceRoomId == cr.Id &&
                              ((o.StartTime < endTime && o.EndTime > startTime) &&
                               (o.Status == Order.OrderStatus.Reserved || o.Status == Order.OrderStatus.InProgress))))
                .ToListAsync();

            return availableConferenceRooms.Select(ConferenceRoomMapper.MapToDomainEntity).ToList();
        }

        public async Task<ConferenceRoomDomainEntity?> UpdateConferenceRoomInfo(long id, ConferenceRoomDomainEntity updatedConferenceRoom)
        {
            var existingConferenceRoom = await _context.ConferenceRooms
                   .FirstOrDefaultAsync(cr => cr.Id == id);

            if (existingConferenceRoom == null)
            {
                return null; //todo: add error handling
            }

            existingConferenceRoom.Name = updatedConferenceRoom.Name;
            existingConferenceRoom.Capacity = updatedConferenceRoom.Capacity;
            existingConferenceRoom.PricePerHour = updatedConferenceRoom.PricePerHour;
            existingConferenceRoom.AddedServices = updatedConferenceRoom.AddedServices
                .Select(AddedServiceMapper.MapToEntity)
                .ToList();
            existingConferenceRoom.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedConferenceRoomDomainEntity = ConferenceRoomMapper.MapToDomainEntity(existingConferenceRoom);

            return updatedConferenceRoomDomainEntity;
        }
    }
}
