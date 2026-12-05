using AppointmentApp.Data;
using AppointmentApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppointmentAppTests
{
    public static class TestStorageHelper
    {
        public static Storage CreateCleanStorage()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"appointment_test_{Guid.NewGuid()}.json");
            var storage = new Storage(tempFile);
            storage.Administrators.Add(new Administrator("Admin"));
            return storage;
        }
    }
}
