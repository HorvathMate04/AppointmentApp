using AppointmentApp.Enums;
using AppointmentApp.Models;
using AppointmentApp.Data;

namespace AppointmentApp.Services;

public class PsychologistService: Service
{
        public PsychologistService(String clientName, Storage storage) : base(clientName, 2, storage) { }

        public void AddAppointment(Appointment appointment)
        {
                throw new NotImplementedException();
        }

        public void SetAppointmentStatus(Appointment appointment, Status status)
        {
                throw new NotImplementedException();
        }
        
        public void CloseAppointment(Appointment appointment)
        {
            throw new NotImplementedException();
        }
}