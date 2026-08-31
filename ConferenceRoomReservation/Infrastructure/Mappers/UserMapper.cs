using ConferenceRoomReservation.Domain.UserDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Mappers
{
    public static class UserMapper
    {
        public static UserDomainEntity MapToDomainEntity(User userEntity)
        {
            return new UserDomainEntity
            {
                Id = userEntity.Id,
                Name = userEntity.Name,
                PhoneNumber = userEntity.PhoneNumber,
                Role = (UserDomainEntity.UserRole)userEntity.Role,
                CreatedAt = userEntity.CreatedAt,
                UpdatedAt = userEntity.UpdatedAt
            };
        }

        public static User MapToEntity(UserDomainEntity userDomainEntity)
        {
            return new User
            {
                Id = userDomainEntity.Id,
                Name = userDomainEntity.Name,
                PhoneNumber = userDomainEntity.PhoneNumber,
                Role = (User.UserRole)userDomainEntity.Role,
                CreatedAt = userDomainEntity.CreatedAt,
                UpdatedAt = userDomainEntity.UpdatedAt
            };
        }
    }
}
