using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Domain.Enum
{
    public enum PaymentStatus
    {
        Unpaid,
        Paid,
        Refunded,
        Pending,
        Completed,
        Failed
    }
}
