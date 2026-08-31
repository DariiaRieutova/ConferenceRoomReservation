using ConferenceRoomReservation.Domain.UserDomain.Contracts;
using ConferenceRoomReservation.Domain.UserDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Data;
using ConferenceRoomReservation.Infrastructure.Mappers;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserDomainEntity?> GetById(long id)
    {
        var userEntity = await _context.Users.FindAsync(id);

        if (userEntity == null)
        {
            return null;
        }

        return UserMapper.MapToDomainEntity(userEntity);
    }
}