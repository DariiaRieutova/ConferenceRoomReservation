using ConferenceRoomReservation.Domain.UserDomain.Entities;

namespace ConferenceRoomReservation.Domain.UserDomain.Contracts
{
    public interface IUserRepository
    {
        Task<UserDomainEntity?> GetById(long id);
    }
}
