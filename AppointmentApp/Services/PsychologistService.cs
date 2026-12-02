using AppointmentApp.Enums;
using AppointmentApp.Models;

namespace AppointmentApp.Services;

public class PsychologistService: Service
{
        public PsychologistService(String clientName) : base(clientName) { }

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