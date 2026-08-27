using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            var services = new List<AddedService>
            {
                new AddedService
                {
                    Name = "Projector",
                    Price = 500.00m
                },

                new AddedService
                {
                    Name = "Wi-Fi",
                    Price = 300.00m
                },

                new AddedService
                {
                    Name = "Sound",
                    Price = 700.00m
                }
            };

            foreach (var service in services)
            {
                if (!context.AddedServices.Any(a => a.Name == service.Name))
                {
                    context.AddedServices.Add(service);
                }
            }

            context.SaveChanges();

            var projectorService = context.AddedServices.Single(a => a.Name == "Projector");

            var wifiService = context.AddedServices.Single(a => a.Name == "Wi-Fi");

            var soundService = context.AddedServices.Single(a => a.Name == "Sound");

            var conferenceRooms = new List<ConferenceRoom>
            {
                new ConferenceRoom
                {
                    Name = "Conference Room A",
                    Capacity = 50,
                    PricePerHour = 2000.00m,
                    AddedServices = new List<AddedService> { projectorService, wifiService }
                },

                new ConferenceRoom
                {
                    Name = "Conference Room B",
                    Capacity = 100,
                    PricePerHour = 3500.00m,
                    AddedServices = new List<AddedService> { wifiService, soundService }
                },

                new ConferenceRoom
                {
                    Name = "Conference Room C",
                    Capacity = 30,
                    PricePerHour = 1500.00m,
                    AddedServices = new List<AddedService> { projectorService, soundService } 
                }
            };

            foreach (var room in conferenceRooms)
            {
                if (!context.ConferenceRooms.Any(r => r.Name == room.Name))
                {
                    context.ConferenceRooms.Add(room);
                }
            }

            context.SaveChanges();
        }

    }
}
