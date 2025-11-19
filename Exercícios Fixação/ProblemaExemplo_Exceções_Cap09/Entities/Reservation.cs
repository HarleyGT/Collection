using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProblemaExemplo_Exceções_Cap09.Entities.Exceptions;

namespace ProblemaExemplo_Exceções_Cap09.Entities
{
    internal class Reservation
    {
        public int RoomNumber { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public Reservation()
        {
        }

        public Reservation(int roomNumber, DateTime checkIn, DateTime checkOut)
        {
            if (checkOut <= CheckIn)
            {
                throw new DomainException("Check-out date must be after Check-in date");
            }
            RoomNumber = roomNumber;
            CheckIn = checkIn;
            CheckOut = checkOut;
        }

        public int Duration()
        {
            TimeSpan duration = CheckOut.Subtract(CheckIn);
            return (int)duration.TotalDays; 
        }

        public void UpdateDates(DateTime cIn, DateTime cOut)
        {
            DateTime now = DateTime.Now;
            if (cIn < now || cOut < now)
            {
                throw new DomainException("Reservation dates for update must be future dates");
            }
            if (cOut <= cIn)
            {
                throw new DomainException("Check-out date must be after Check-in date");
            }


            CheckIn = cIn;
            CheckOut = cOut;
        }

        public override string ToString()
        {
            return "Room " + RoomNumber 
                + ", check-in: " + CheckIn.ToString("dd/MM/yyyy") 
                + ", check-out: " + CheckOut.ToString("dd/MM/yyyy") 
                + ", " + Duration() + " nights";
        }
    }
}
