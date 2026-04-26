using AM.ApplicationCore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Services
{
    public class FlightMethods
    {
        public List<Flight> Flights { get; set; } = new List<Flight>();


        public List<DateTime> GetFlightDates(string destination)
        {

            var query1 = from f in Flights
                         where f.Destination == destination
                         select f.FlightDate;


            var query2 = Flights.Where(f => f.Destination == destination)
                .Select(f => f.FlightDate);
            return query1.ToList();

        }

        public void GetFlights(string filterType, string filterValue)
        {
            switch (filterType)
            {
                case "destination":
                    foreach (var f in Flights)
                    {
                        if (f.Destination == filterValue)
                        {
                            Console.WriteLine(f.ToString());
                        }
                    }
                    break;

                case "flightdate":
                    foreach (var f in Flights)
                    {
                        if (f.FlightDate.ToString() == filterValue)
                        {
                            Console.WriteLine(f.ToString());
                        }
                    }
                    break;

                case "effectivearrival":
                    foreach (var f in Flights)
                    {
                        if (!f.EffectiveArrival.Equals(filterValue))
                        {
                            Console.WriteLine(f.ToString());
                        }
                    }
                    break;


            }
        }
    }
}
