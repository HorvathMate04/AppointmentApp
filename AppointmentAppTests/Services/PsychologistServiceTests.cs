using AppointmentApp.Enums;
using AppointmentApp.Models;
using AppointmentApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentAppTests.Services
{
    public class PsychologistServiceTests
    {
        // 1. Pszichológusnak nem lehet két átfedő aktív idősávja
        [Fact]
        public void AddAppointment_OverlappingWithExistingActiveSlot_ThrowsInvalidOperationException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Gyermekpszichológia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Tóth Márta", "+36301119999", "marta@praxis.hu", new List<Profession> { prof });

            var psyService = new PsychologistService("Dr. Tóth Márta", storage);
            var start1 = DateTime.Now.AddDays(2).Date.AddHours(10);
            psyService.AddAppointment(prof, start1, start1.AddMinutes(50), false, 16000);

            var start2 = start1.AddMinutes(30); // Átfedő intervallum

            Assert.Throws<InvalidOperationException>(() =>
                psyService.AddAppointment(prof, start2, start2.AddMinutes(50), false, 16000));
        }

        // 2. Új idősáv csak jelenlegi vagy későbbi időpontra hozható létre
        [Fact]
        public void AddAppointment_InThePast_ThrowsArgumentException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Gyermekpszichológia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Tóth Márta", "+36301119999", "marta@praxis.hu", new List<Profession> { prof });

            var psyService = new PsychologistService("Dr. Tóth Márta", storage);
            var pastStart = DateTime.Now.AddHours(-2);

            Assert.Throws<ArgumentException>(() =>
                psyService.AddAppointment(prof, pastStart, pastStart.AddMinutes(50), true, 16000));
        }

        // 3. Pszichológus csak hozzá rendelt és aktív szakterülethez hozhat létre idősávot
        [Fact]
        public void AddAppointment_UnassignedProfession_ThrowsArgumentException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Saját szakterület", "Leírás 1");
            admin.AddProfession("Másik szakterület", "Leírás 2");
            var assignedProf = storage.Professions[0];
            var unassignedProf = storage.Professions[1];

            admin.AddPsychologist("Dr. Fekete Gábor", "+36304445566", "gabor@praxis.hu", new List<Profession> { assignedProf });
            var psyService = new PsychologistService("Dr. Fekete Gábor", storage);

            var start = DateTime.Now.AddDays(3);

            Assert.Throws<ArgumentException>(() =>
                psyService.AddAppointment(unassignedProf, start, start.AddMinutes(50), true, 17000));
        }

        // 4. Inaktív pszichológus nem hozhat létre új idősávot
        [Fact]
        public void AddAppointment_InactivePsychologist_ThrowsInvalidOperationException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Pszichoterápia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Inaktív", "+36301112222", "inaktiv@praxis.hu", new List<Profession> { prof }, active: false);

            var psyService = new PsychologistService("Dr. Inaktív", storage);
            var start = DateTime.Now.AddDays(2);

            Assert.Throws<InvalidOperationException>(() =>
                psyService.AddAppointment(prof, start, start.AddMinutes(50), true, 15000));
        }

        // 5. Lezárt foglalás (Completed / NoShow) státusza utólag már nem módosítható
        [Fact]
        public void CloseAppointment_AlreadyClosedBooking_CannotBeModifiedAgain()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Párterápia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Molnár Éva", "+36307778899", "eva@praxis.hu", new List<Profession> { prof });

            var client = new Client("Múltbeli Kliens");
            storage.Clients.Add(client);

            var pastStart = DateTime.Now.AddHours(-3);
            var pastSlot = new Appointment(storage.Psychologists[0], prof, pastStart, pastStart.AddMinutes(50), false, 15000);
            storage.Appointments.Add(pastSlot);

            var booking = new Booking(client, pastSlot, pastStart.AddDays(-2));
            storage.Bookings.Add(booking);

            var psyService = new PsychologistService("Dr. Molnár Éva", storage);
            psyService.CloseAppointment(pastSlot, Status.Completed);

            Assert.Throws<InvalidOperationException>(() => booking.Close(Status.NoShow));
        }
    }
}
