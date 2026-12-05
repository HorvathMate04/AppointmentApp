using AppointmentApp.Enums;
using AppointmentApp.Models;
using AppointmentApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentAppTests.Services
{
    public class ClientServiceTests
    {
        // 1. Kliens lemondás kevesebb mint 24 órával a konzultáció kezdete előtt (hibás eset)
        [Fact]
        public void CancelBooking_LessThan24HoursBeforeStart_ThrowsExceptionAndKeepsBookingActive()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Klinikai szakpszichológia", "Szorongásos zavarok kezelése");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Szabó Ilona", "+36301234567", "ilona@praxis.hu", new List<Profession> { prof });
            var psy = storage.Psychologists[0];

            var psyService = new PsychologistService(psy.Name, storage);
            var start = DateTime.Now.AddHours(12); // Kevesebb mint 24 óra
            psyService.AddAppointment(prof, start, start.AddMinutes(50), true, 18000);

            var clientService = new ClientService("Horváth Tamás", storage);
            var booking = clientService.BookAppointment(storage.Appointments[0]);

            Assert.Throws<InvalidOperationException>(() => clientService.CancelAppointment(booking));
            Assert.Equal(Status.Active, booking.Status);
        }

        // 2. Foglalt időpontra várólista + másik kliens lemondja (>24ó) -> Várólistás kliens bekerül
        [Fact]
        public void CancelBooking_WithMatchingWaitingList_AutomaticallyAssignsSlotToWaitingClient()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Családterápia", "Kapcsolati konfliktusok");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Varga Eszter", "+36201112233", "eszter@praxis.hu", new List<Profession> { prof });
            var psy = storage.Psychologists[0];

            var psyService = new PsychologistService(psy.Name, storage);
            var slotStart = DateTime.Now.AddDays(5);
            psyService.AddAppointment(prof, slotStart, slotStart.AddMinutes(50), false, 20000);
            var slot = storage.Appointments[0];

            var client1Service = new ClientService("Első Kliens", storage);
            var booking1 = client1Service.BookAppointment(slot);

            var client2Service = new ClientService("Várólistás Kliens", storage);
            client2Service.AddQueue(prof, psy, DateTime.Today.AddDays(1), DateTime.Today.AddDays(10));

            client1Service.CancelAppointment(booking1);

            Assert.Equal(Status.Cancelled, booking1.Status);
            var activeBooking = storage.Bookings.Single(b => b.Appointment == slot && b.Status == Status.Active);
            Assert.Equal("Várólistás Kliens", activeBooking.Client.Name);
        }

        // 3. Sikeres lemondás (>24 órával előtte): a foglalás megmarad Cancelled státusszal a statisztikákhoz
        [Fact]
        public void CancelBooking_MoreThan24HoursBefore_SetsStatusToCancelledAndPreservesRecord()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Pszichoterápia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Kiss Anna", "+36305556677", "anna@praxis.hu", new List<Profession> { prof });

            var psyService = new PsychologistService("Dr. Kiss Anna", storage);
            var start = DateTime.Now.AddDays(3);
            psyService.AddAppointment(prof, start, start.AddMinutes(50), true, 15000);

            var clientService = new ClientService("Teszt Kliens", storage);
            var booking = clientService.BookAppointment(storage.Appointments[0]);

            clientService.CancelAppointment(booking);

            Assert.Single(storage.Bookings);
            Assert.Equal(Status.Cancelled, booking.Status);
        }

        // 4. Kliens csak a saját foglalását mondhatja le
        [Fact]
        public void CancelBooking_ByDifferentClient_ThrowsArgumentException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Pszichoterápia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Kiss Anna", "+36305556677", "anna@praxis.hu", new List<Profession> { prof });

            var psyService = new PsychologistService("Dr. Kiss Anna", storage);
            var start = DateTime.Now.AddDays(4);
            psyService.AddAppointment(prof, start, start.AddMinutes(50), true, 15000);

            var ownerService = new ClientService("Tulajdonos Kliens", storage);
            var booking = ownerService.BookAppointment(storage.Appointments[0]);

            var otherClientService = new ClientService("Idegen Kliens", storage);

            Assert.Throws<ArgumentException>(() => otherClientService.CancelAppointment(booking));
        }

        // 5. Egy kliens ugyanarra a pszichológusra legfeljebb egy aktív várólista-bejegyzéssel rendelkezhet
        [Fact]
        public void AddQueue_DuplicateActiveQueueForSamePsychologist_ThrowsInvalidOperationException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Párterápia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Molnár Éva", "+36307778899", "eva@praxis.hu", new List<Profession> { prof });
            var psy = storage.Psychologists[0];

            var clientService = new ClientService("Várakozó Kliens", storage);
            clientService.AddQueue(prof, psy, DateTime.Today.AddDays(1), DateTime.Today.AddDays(7));

            Assert.Throws<InvalidOperationException>(() =>
                clientService.AddQueue(prof, psy, DateTime.Today.AddDays(8), DateTime.Today.AddDays(14)));
        }
    }
}
