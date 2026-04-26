using AM.ApplicationCore.Domain;
using System;

namespace AM.ApplicationCore.Services
{
    public static class PassengerExtension
    {
        public static string UpperFullName(this Passenger passenger)
        {
            if (passenger == null)
            {
                throw new ArgumentNullException(nameof(passenger));
            }

            passenger.FirstName = Capitalize(passenger.FirstName);
            passenger.LastName = Capitalize(passenger.LastName);

            return $"{passenger.FirstName} {passenger.LastName}";
        }

        private static string Capitalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            value = value.Trim();
            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }
    }
}
