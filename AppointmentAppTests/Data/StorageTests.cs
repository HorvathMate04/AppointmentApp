using AppointmentApp.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentAppTests.Data
{
    public class StorageTests
    {
        // 1. Hibás JSON hivatkozás (nem létező szakterület ID)
        [Fact]
        public void LoadData_InvalidReferenceInJson_ThrowsInvalidDataException()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"invalid_ref_{Guid.NewGuid()}.json");
            string badJson = """
            {
              "specializations": [],
              "psychologists": [
                {
                  "psychologistId": "PSY01",
                  "name": "Dr. Hiba",
                  "email": "hiba@praxis.hu",
                  "specializationIds": ["NON_EXISTENT_SPEC"],
                  "active": true
                }
              ],
              "clients": [],
              "timeSlots": [],
              "bookings": [],
              "waitingList": []
            }
            """;
            File.WriteAllText(tempFile, badJson);

            Assert.Throws<InvalidDataException>(() => new Storage(tempFile));
        }

        // 2. Üzleti szabály megsértése a bemeneti fájlban (átfedő idősávok a JSON-ben)
        [Fact]
        public void LoadData_OverlappingTimeSlotsInJson_ThrowsInvalidDataException()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"overlap_{Guid.NewGuid()}.json");
            string badJson = """
            {
              "specializations": [
                { "specId": "SPEC01", "name": "Terápia", "description": "Leírás", "active": true }
              ],
              "psychologists": [
                { "psychologistId": "PSY01", "name": "Dr. Teszt", "email": "teszt@praxis.hu", "specializationIds": ["SPEC01"], "active": true }
              ],
              "clients": [],
              "timeSlots": [
                { "slotId": "S1", "psychologistId": "PSY01", "specializationId": "SPEC01", "startTime": "2026-12-10T10:00:00", "durationMinutes": 60, "type": "online", "price": 15000 },
                { "slotId": "S2", "psychologistId": "PSY01", "specializationId": "SPEC01", "startTime": "2026-12-10T10:30:00", "durationMinutes": 60, "type": "online", "price": 15000 }
              ],
              "bookings": [],
              "waitingList": []
            }
            """;
            File.WriteAllText(tempFile, badJson);

            Assert.Throws<InvalidDataException>(() => new Storage(tempFile));
        }
    }
}
