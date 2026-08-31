namespace ConferenceRoomReservation.RequestResponseModels.AddedServices
{
    public class UpdateAddedServiceRequest
    {
        public long Id { get; set; }

        public string NewName { get; set; }

        public decimal NewPrice { get; set; }
    }
}
