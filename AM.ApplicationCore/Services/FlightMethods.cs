using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AM.ApplicationCore.Services
{
    public class FlightMethods
    {
        public delegate void FlightDetailsDel(Plane plane);
        public delegate double DurationAverageDel(string destination);

        public FlightDetailsDel FlightDetailsDelegate;
        public DurationAverageDel DurationAverageDelegate;

        public List<Flight> Flights { get; set; } = new List<Flight>();

        public FlightMethods()
        {
            FlightDetailsDelegate = ShowFlightDetails;
            DurationAverageDelegate = DurationAverage;
        }


        public List<DateTime> GetFlightDates(string destination)
        {
            var query = from f in Flights
                        where f.Destination == destination
                        select f.FlightDate;

            return query.ToList();

        }

        public void ShowFlightDetails(Plane plane)
        {
            Flights
                .Where(f => f.Plane == plane || f.PlaneId == plane.PlaneId)
                .Select(f => new { f.FlightDate, f.Destination })
                .ToList()
                .ForEach(f => Console.WriteLine($"{f.FlightDate:dd/MM/yyyy HH:mm:ss} - {f.Destination}"));
        }

        public int ProgrammedFlightNumber(DateTime startDate)
        {
            return Flights.Count(f => f.FlightDate >= startDate && f.FlightDate < startDate.AddDays(7));
        }

        public double DurationAverage(string destination)
        {
            return Flights
                .Where(f => f.Destination == destination)
                .Select(f => f.EstimatedDuration)
                .DefaultIfEmpty(0)
                .Average();
        }

        public List<Flight> OrderedDurationFlights()
        {
            return Flights.OrderByDescending(f => f.EstimatedDuration).ToList();
        }

        public List<Traveller> SeniorTravellers(Flight flight)
        {
            return flight.Passengers
                .OfType<Traveller>()
                .OrderBy(t => t.BirthDate)
                .Take(3)
                .ToList();
        }

        public void DestinationGroupedFlights()
        {
            var groupedFlights = Flights.GroupBy(f => f.Destination);

            foreach (var group in groupedFlights)
            {
                Console.WriteLine($"Destination {group.Key}");
                foreach (var flight in group.OrderBy(f => f.FlightDate))
                {
                    Console.WriteLine($"Décollage : {flight.FlightDate:dd/MM/yyyy HH : mm : ss}");
                }
            }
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
