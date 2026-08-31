using ConferenceRoomReservation.RequestResponseModels.AddedServices;

namespace ConferenceRoomReservation.API.Contracts
{
    public interface IAddedServiceService
    {
        public Task<AddedServiceResponse> CreateAddedService(CreateAddedServiceRequest request);

        public Task<AddedServiceResponse?> UpdateAddedService(UpdateAddedServiceRequest request);

        public Task<DeactivateAddedServiceResponse?> DeactivateAddedService(DeactivateAddedServiceRequest request);

        public Task<List<AddedServiceResponse>> GetAllAddedServices();

        public Task<List<AddedServiceResponse>> GetAddedServicesByIds(List<long> ids);

    }
}
