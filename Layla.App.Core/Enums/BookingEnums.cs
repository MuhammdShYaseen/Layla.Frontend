using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layla.App.Core.Enums
{
    public class BookingEnums
    {
        public enum BookingStatus
        {
            Pending = 0,
            Accepted = 1,
            Confirmed = 2,
            Rejected = 3,
            CancelledByRenter = 4,
            CancelledByOwner = 5,
            Completed = 6,
        }
    }
}
