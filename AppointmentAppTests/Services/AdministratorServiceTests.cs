using AppointmentApp.Models;
using AppointmentApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentAppTests.Services
{
    public class AdministratorServiceTests
    {
        // 1. Olyan szakterület inaktiválása, ami egy pszichológus egyetlen aktív szakterülete
        [Fact]
        public void ModifyProfession_DeactivatingOnlyActiveProfessionOfPsychologist_ThrowsException()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Kognitív viselkedésterápia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Nagy Béla", "+36709998877", "bela@praxis.hu", new List<Profession> { prof });

            Assert.Throws<ArgumentException>(() =>
                admin.ModifyProfession(prof, prof.Name, prof.Description, active: false));
            Assert.True(prof.Active);
        }

        // 2. Statisztika: nulla meghirdetett idősáv esetén a kihasználtság nem értelmezhető
        [Fact]
        public void GetUsageAboutPsychologist_NoSlotsInPeriod_ReportsNotApplicable()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Párterápia", "Leírás");
            admin.AddPsychologist("Dr. Molnár Éva", "+36307778899", "eva@praxis.hu", new List<Profession> { storage.Professions[0] });

            string report = admin.GetUsageAboutPsychologist(DateTime.Today.AddDays(1), DateTime.Today.AddDays(30));

            Assert.Contains("N/A", report);
        }

        // 3. Statisztika: legkeresettebb szakterületek a lemondott (Cancelled) foglalásokat is beleszámítják
        [Fact]
        public void GetMostWantedProfession_IncludesCancelledBookingsInCount()
        {
            var storage = TestStorageHelper.CreateCleanStorage();
            var admin = new AdministratorService("Admin", storage);
            admin.AddProfession("Klinikai szakpszichológia", "Leírás");
            var prof = storage.Professions[0];
            admin.AddPsychologist("Dr. Szabó Ilona", "+36301234567", "ilona@praxis.hu", new List<Profession> { prof });

            var psyService = new PsychologistService("Dr. Szabó Ilona", storage);
            var start1 = DateTime.Now.AddDays(3);
            var start2 = DateTime.Now.AddDays(4);
            psyService.AddAppointment(prof, start1, start1.AddMinutes(50), true, 18000);
            psyService.AddAppointment(prof, start2, start2.AddMinutes(50), true, 18000);

            var clientService = new ClientService("Kliens", storage);
            var b1 = clientService.BookAppointment(storage.Appointments[0]);
            var b2 = clientService.BookAppointment(storage.Appointments[1]);
            clientService.CancelAppointment(b2);

            string report = admin.GetMostWantedProfession(DateTime.Today, DateTime.Today.AddDays(10));

            Assert.Contains("Bookings: 2", report);
        }
    }
}
