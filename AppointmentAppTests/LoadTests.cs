using AppointmentApp.Data;
using AppointmentApp.Enums;
using AppointmentApp.Models;
using AppointmentApp.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AppointmentAppTests
{
    public class LoadTests
    {
        [Fact]
        public void StressTest_MassBookingCancellationAndAutoBook_MaintainsConsistencyAndSpeed()
        {
            // Arrange
            string tempFile = Path.Combine(Path.GetTempPath(), $"stress_test_{Guid.NewGuid()}.json");
            var storage = new Storage(tempFile);
            storage.Administrators.Add(new Administrator("Admin"));

            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Klinikai szakpszichológia", "Stresszteszt szakterület");
            var prof = storage.Professions[0];

            // 10 pszichológus, fejenként 30 idősáv = 300 valódi idősáv létrehozása üzleti validációval
            for (int p = 0; p < 10; p++)
            {
                string psyName = $"Dr. Teszt {p}";
                admin.AddPsychologist(psyName, "+36301112233", $"psy{p}@praxis.hu", new List<Profession> { prof });
                var psyService = new PsychologistService(psyName, storage);

                for (int s = 0; s < 30; s++)
                {
                    var start = DateTime.Now.AddDays(5).AddHours(s * 2);
                    psyService.AddAppointment(prof, start, start.AddMinutes(50), true, 18000);
                }
            }

            var stopwatch = Stopwatch.StartNew();

            // Act 1: 300 kliens lefoglalja az összes idősávot valódi ClientService hívásokkal (minden lépésnél JSON mentéssel)
            var activeBookings = new List<Booking>();
            for (int i = 0; i < 300; i++)
            {
                var clientService = new ClientService($"Kliens_{i}", storage);
                var booking = clientService.BookAppointment(storage.Appointments[i]);
                activeBookings.Add(booking);
            }

            // Act 2: További 150 kliens várólistára áll a foglalt pszichológusokra
            for (int i = 0; i < 150; i++)
            {
                var waitingClient = new ClientService($"Varolistas_{i}", storage);
                var targetPsy = storage.Psychologists[i % 10];
                waitingClient.AddQueue(prof, targetPsy, DateTime.Today.AddDays(1), DateTime.Today.AddDays(60));
            }

            // Act 3: 150 kliens lemondja a foglalását (egyenletesen elosztva a pszichológusok között -> 150 felszabaduló hely)
            for (int i = 0; i < 300; i += 2)
            {
                var bookingToCancel = activeBookings[i];
                var ownerService = new ClientService(bookingToCancel.Client.Name, storage);
                ownerService.CancelAppointment(bookingToCancel);
            }

            // Act 4: Teljes JSON fájl újrabetöltése és inkonzisztencia-ellenőrzése (ValidateLoadedData)
            var reloadedStorage = new Storage(tempFile);
            var reloadedAdmin = new AdministratorService("Admin", reloadedStorage);
            string usage = reloadedAdmin.GetUsageAboutPsychologist(DateTime.Today, DateTime.Today.AddDays(90));
            string wanted = reloadedAdmin.GetMostWantedProfession(DateTime.Today, DateTime.Today.AddDays(90));

            stopwatch.Stop();

            // Assert:
            // 1. Nincs dupla foglalás egyetlen idősávon sem
            int activeCount = reloadedStorage.Bookings.Count(b => b.Status == Status.Active);
            Assert.Equal(300, activeCount);

            // 2. Mind a 150 várólistás kérés automatikusan teljesült
            Assert.Equal(150, reloadedStorage.Queues.Count(q => q.Status == Status.Completed));

            // 3. A statisztika mind a 450 foglalási eseményt (300 aktív + 150 lemondott) látja
            Assert.Contains("Bookings: 450", wanted);
            Assert.False(string.IsNullOrWhiteSpace(usage));

            // 4. Teljesítménykorlát (pl. 10 másodperc alatt végez 600+ teljes lemezre írással és validációval)
            Assert.True(stopwatch.ElapsedMilliseconds < 20000, $"Túl lassú volt a stresszteszt: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
