using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Domain.Enum
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        Rescheduled,
        Completed
    }
}
