using ConferenceRoomReservation.Domain.DomainEntities;

namespace ConferenceRoomReservation.Domain.Interfaces.Repositories
{
    public interface IConferenceRoomRepository
    {
        public Task<ConferenceRoomDomainEntity?> GetById(long id);  

        public Task<List<ConferenceRoomDomainEntity>> GetAll();

        public Task<List<ConferenceRoomDomainEntity>> SearchAvailableConferenceRooms(
            DateTime startTime,
            DateTime endTime,
            int capacity);
        
        public Task<ConferenceRoomDomainEntity> CreateNewConferenceRoom(ConferenceRoomDomainEntity conferenceRoom);

        public Task<ConferenceRoomDomainEntity?> UpdateConferenceRoomInfo(long id, ConferenceRoomDomainEntity updatedConferenceRoom); //todo: add response model?

        public Task<ConferenceRoomDomainEntity?> DeactivateConferenceRoom(long id);

    }
}
