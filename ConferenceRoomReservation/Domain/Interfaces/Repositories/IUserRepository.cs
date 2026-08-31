using ConferenceRoomReservation.Domain.DomainEntities;

namespace ConferenceRoomReservation.Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<UserDomainEntity?> GetById(long id);
    }
}
