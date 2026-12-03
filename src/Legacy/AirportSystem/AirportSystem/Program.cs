using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP41Itog.Legacy
{
    public interface IAirportManager
    {
        string ProcessEverything(string operation, string param1, string param2, int param3, double param4);
    }

    public interface IVehicle
    {
        string Model { get; set; }
        int Capacity { get; set; }
        bool IsValid();
    }

    public static class LuggageFeeRules
    {
        public const double StandardWeightLimitKg = 23.0;
        public const double OverweightRatePerKg = 10.0;
        public const double FragileFee = 50.0;
        public const double SpecialHandlingFee = 100.0;
    }

    public static class ValidationRules
    {
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrEmpty(name) && name.Length > 0;
        }

        public static bool IsValidCode(string code, int minLength = 3)
        {
            return !string.IsNullOrEmpty(code) && code.Length >= minLength;
        }

        public static bool IsValidPassport(string passport)
        {
            return !string.IsNullOrEmpty(passport) && passport.Length >= 6;
        }
    }

    public class BookingRequest
    {
        public string PassengerName { get; set; }
        public string PassportNumber { get; set; }
        public string FlightNumber { get; set; }
        public string SeatClass { get; set; }
        public int LuggageCount { get; set; }
        public double TotalWeight { get; set; }
        public bool HasSpecialNeeds { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
    }

    public class FlightSchedule
    {
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string Gate { get; set; }
        public string Terminal { get; set; }
        public void UpdateDepartureTime(DateTime newTime) { DepartureTime = newTime; }
        public void UpdateArrivalTime(DateTime newTime) { ArrivalTime = newTime; }
    }

    public class FlightStatus
    {
        public string Status { get; set; }
        public bool IsDelayed { get; set; }
        public string DelayReason { get; set; }
        public int DelayMinutes { get; set; }
        public void SetStatus(string newStatus) { Status = newStatus; }
        public void SetDelay(bool isDelayed, string reason, int minutes)
        {
            IsDelayed = isDelayed;
            DelayReason = reason;
            DelayMinutes = minutes;
        }
    }

    public class PassengerManifest
    {
        public List<string> Passengers { get; set; } = new List<string>();
        public List<string> Crew { get; set; } = new List<string>();
        public int PassengerCount { get; private set; }

        public void AddPassenger(string passenger)
        {
            Passengers.Add(passenger);
            PassengerCount++;
        }

        public void RemovePassenger(string passenger)
        {
            if (Passengers.Remove(passenger))
                PassengerCount--;
        }
        public void AddCrew(string crewMember) { Crew.Add(crewMember); }
    }

    public class Flight
    {
        public string FlightNumber { get; set; }
        public string Destination { get; set; }
        public double TotalRevenue { get; set; }
        public FlightSchedule Schedule { get; set; } = new FlightSchedule();
        public FlightStatus Status { get; set; } = new FlightStatus();
        public PassengerManifest Manifest { get; set; } = new PassengerManifest();
        public DateTime DepartureTime { get => Schedule.DepartureTime; set => Schedule.DepartureTime = value; }
        public DateTime ArrivalTime { get => Schedule.ArrivalTime; set => Schedule.ArrivalTime = value; }
        public int PassengerCount => Manifest.PassengerCount;
        public List<string> Passengers => Manifest.Passengers;
        public List<string> Crew => Manifest.Crew;
        public string Gate { get => Schedule.Gate; set => Schedule.Gate = value; }
        public string Terminal { get => Schedule.Terminal; set => Schedule.Terminal = value; }
        public bool IsDelayed => Status.IsDelayed;
        public string DelayReason => Status.DelayReason;
        public int DelayMinutes => Status.DelayMinutes;
        public void UpdateDepartureTime(DateTime newTime) => Schedule.UpdateDepartureTime(newTime);
        public void UpdateArrivalTime(DateTime newTime) => Schedule.UpdateArrivalTime(newTime);
        public void SetStatus(string newStatus) => Status.SetStatus(newStatus);
        public void SetDelay(bool isDelayed, string reason, int minutes) => Status.SetDelay(isDelayed, reason, minutes);
        public void AddPassenger(string passenger) => Manifest.AddPassenger(passenger);
        public void RemovePassenger(string passenger) => Manifest.RemovePassenger(passenger);
        public void AddCrew(string crewMember) => Manifest.AddCrew(crewMember);
        public string GenerateDetailedReport()
        {
            string report = "";
            report += "Flight: " + FlightNumber + "\n";
            report += "Destination: " + Destination + "\n";
            report += "Departure: " + Schedule.DepartureTime + "\n";
            report += "Arrival: " + Schedule.ArrivalTime + "\n";
            report += "Passengers: " + Manifest.PassengerCount + "\n";
            report += "Revenue: " + TotalRevenue + "\n";
            report += "Status: " + Status.Status + "\n";
            if (Status.IsDelayed)
                report += "DELAYED: " + Status.DelayReason + " (" + Status.DelayMinutes + " min)\n";
            report += "Gate: " + Schedule.Gate + "\n";
            report += "Terminal: " + Schedule.Terminal + "\n";
            if (Manifest.Passengers != null)
            {
                report += "Passenger List:\n";
                foreach (var p in Manifest.Passengers)
                    report += "  - " + p + "\n";
            }
            return report;
        }
    }

    public class PassengerAircraft : IVehicle
    {
        public string Model { get; set; }
        public int Capacity { get; set; }
        public int SeatCount { get; set; }

        public bool IsValid() => SeatCount > 0 && Capacity > 0 && !string.IsNullOrEmpty(Model);
    }

    public class CargoAircraft : IVehicle
    {
        public string Model { get; set; }
        public int Capacity { get; set; }
        public double MaxWeight { get; set; }

        public bool IsValid() => MaxWeight > 0 && Capacity > 0 && !string.IsNullOrEmpty(Model);
    }

    public enum LuggageType { HandLuggage, CheckedLuggage, SpecialLuggage }
    public abstract class Luggage
    {
        public string OwnerPassport { get; set; }
        public double Weight { get; set; }
        public LuggageType Type { get; set; }
        public string Description { get; set; }
        public bool IsSecurityRisk { get; set; }
    }

    public class HandLuggage : Luggage
    {
        private const double MAX_WEIGHT = 10.0;
        private const double MAX_SIZE = 55.0;
        public double Size { get; set; }
        public HandLuggage() { Type = LuggageType.HandLuggage; }
        public bool IsWithinLimits() => Weight <= MAX_WEIGHT && Size <= MAX_SIZE;
    }

    public class CheckedLuggage : Luggage
    {
        public bool IsFragile { get; set; }
        public bool NeedsSpecialHandling { get; set; }
        public double HandlingFee { get; set; }

        public CheckedLuggage() { Type = LuggageType.CheckedLuggage; }

        public double CalculateFee()
        {
            double fee = HandlingFee;
            if (IsFragile) fee += LuggageFeeRules.FragileFee;
            if (NeedsSpecialHandling) fee += LuggageFeeRules.SpecialHandlingFee;
            if (Weight > LuggageFeeRules.StandardWeightLimitKg)
                fee += (Weight - LuggageFeeRules.StandardWeightLimitKg) * LuggageFeeRules.OverweightRatePerKg;
            return fee;
        }
    }

    public class AirportService
    {
        public List<string> Airports { get; private set; } = new List<string>();
        public List<string> Airlines { get; private set; } = new List<string>();
        public string AddAirport(string code, string name)
        {
            if (!ValidationRules.IsValidName(code)) return "Invalid airport name";
            if (!ValidationRules.IsValidCode(code, 4)) return "Airport code too short";
            if (Airports.Contains(code)) return "Airport already exists";
            Airports.Add(code);
            return "Airport added: " + code;
        }

        public string AddAirline(string code)
        {
            if (!ValidationRules.IsValidName(code)) return "Invalid airline name";
            if (!ValidationRules.IsValidCode(code, 4)) return "Airline code too short";
            if (Airlines.Contains(code)) return "Airline already exists";
            Airlines.Add(code);
            return "Airline added: " + code;
        }
    }

    public class FlightOperationsService
    {
        public List<string> Flights { get; private set; } = new List<string>();
        public int TotalFlights { get; private set; }
        public int TotalRevenue { get; private set; }
        public string CreateFlight(string flightNumber, string destination, int capacity)
        {
            if (!ValidationRules.IsValidName(flightNumber)) return "Invalid flight parameters";
            if (!ValidationRules.IsValidName(destination)) return "Invalid flight parameters";
            if (capacity <= 0) return "Invalid flight parameters";
            string flightId = flightNumber + "-" + destination + "-" + capacity.ToString();
            Flights.Add(flightId);
            double basePrice = 150.50;
            double taxRate = 0.18;
            double fuelSurcharge = 45.75;
            double serviceFee = 12.00;
            double totalPrice = basePrice + (basePrice * taxRate) + fuelSurcharge + serviceFee;
            TotalRevenue += (int)totalPrice;
            TotalFlights++;
            return "Flight created: " + flightId + ", Price: " + totalPrice.ToString("F2");
        }
    }

    public class PassengerService
    {
        public List<string> Passengers { get; private set; } = new List<string>();
        public int TotalPassengers { get; private set; }
        public string AddPassenger(string name, string passport, int flightId)
        {
            if (!ValidationRules.IsValidName(name)) return "Invalid passenger data";
            if (!ValidationRules.IsValidPassport(passport)) return "Invalid passenger data";
            if (flightId <= 0) return "Invalid passenger data";

            string p = name + "|" + passport + "|" + flightId.ToString();
            Passengers.Add(p);
            TotalPassengers++;

            string tempTicket = DateTime.Now.Ticks.ToString();
            return "Passenger added: " + name + ", Ticket: " + tempTicket;
        }
    }

    public class LuggageService
    {
        public List<string> Luggage { get; private set; } = new List<string>();

        public string ProcessLuggage(string passengerId, string type, double weight)
        {
            if (!ValidationRules.IsValidName(passengerId)) return "Invalid luggage data";
            if (weight <= 0) return "Invalid luggage data";
            var luggage = new CheckedLuggage
            {
                Weight = weight,
                IsFragile = type == "fragile",
                NeedsSpecialHandling = type == "special",
                HandlingFee = 0
            };
            double fee = luggage.CalculateFee();

            string luggageId = passengerId + "-" + Luggage.Count.ToString();
            Luggage.Add(luggageId + ":" + weight.ToString() + ":" + fee.ToString());
            return "Luggage processed: " + luggageId + ", Fee: " + fee.ToString("F2");
        }
    }

    public class SecurityService
    {
        public string PerformSecurityCheck(List<string> passengers, List<string> luggage)
        {
            bool allClear = true;
            foreach (var passenger in passengers)
            {
                string[] parts = passenger.Split('|');
                if (parts.Length >= 3 && parts[0].Contains("BAD"))
                {
                    allClear = false;
                    return "Security threat detected!";
                }
            }
            return allClear ? "Security check passed" : "";
        }
    }

    public class ReportService
    {
        public string GenerateReport(AirportService airportService, FlightOperationsService flightService,
                                      PassengerService passengerService, DateTime lastUpdate)
        {
            Console.WriteLine("=== AIRPORT REPORT ===");
            Console.WriteLine("Total Airports: " + airportService.Airports.Count);
            Console.WriteLine("Total Airlines: " + airportService.Airlines.Count);
            Console.WriteLine("Total Flights: " + flightService.TotalFlights);
            Console.WriteLine("Total Passengers: " + passengerService.TotalPassengers);
            Console.WriteLine("Total Revenue: " + flightService.TotalRevenue);
            Console.WriteLine("Last Update: " + lastUpdate);
            Console.WriteLine("=====================");
            return "Report generated";
        }
    }

    public class AirportManager : IAirportManager
    {
        private readonly AirportService _airportService = new AirportService();
        private readonly FlightOperationsService _flightService = new FlightOperationsService();
        private readonly PassengerService _passengerService = new PassengerService();
        private readonly LuggageService _luggageService = new LuggageService();
        private readonly SecurityService _securityService = new SecurityService();
        private readonly ReportService _reportService = new ReportService();
        public List<string> airports => _airportService.Airports;
        public List<string> airlines => _airportService.Airlines;
        public List<string> flights => _flightService.Flights;
        public List<string> passengers => _passengerService.Passengers;
        public List<string> luggage => _luggageService.Luggage;
        public int totalRevenue => _flightService.TotalRevenue;
        public int totalPassengers => _passengerService.TotalPassengers;
        public int totalFlights => _flightService.TotalFlights;
        public bool isOperational = true;
        public string currentStatus = "Active";
        public DateTime lastUpdate = DateTime.Now;
        public AirportManager() { }
        public string ProcessEverything(string operation, string param1, string param2, int param3, double param4)
        {
            string result;
            switch (operation)
            {
                case "addAirport":
                    result = _airportService.AddAirport(param1, param2);
                    break;
                case "addAirline":
                    result = _airportService.AddAirline(param1);
                    break;
                case "createFlight":
                    result = _flightService.CreateFlight(param1, param2, param3);
                    break;
                case "addPassenger":
                    result = _passengerService.AddPassenger(param1, param2, param3);
                    break;
                case "processLuggage":
                    result = _luggageService.ProcessLuggage(param1, param2, param4);
                    break;
                case "securityCheck":
                    result = _securityService.PerformSecurityCheck(passengers, luggage);
                    break;
                case "generateReport":
                    result = _reportService.GenerateReport(_airportService, _flightService, _passengerService, lastUpdate);
                    break;
                default:
                    result = "Unknown operation";
                    break;
            }
            lastUpdate = DateTime.Now;
            return result;
        }
    }

    public class FlightService
    {
        private readonly IAirportManager _manager;

        public FlightService(IAirportManager manager)
        {
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        }

        public string AddFlight(string flightNumber, string destination, int capacity)
        {
            if (string.IsNullOrEmpty(flightNumber))
                return "Ошибка: номер рейса не может быть пустым";
            if (string.IsNullOrEmpty(destination))
                return "Ошибка: направление не может быть пустым";
            if (capacity <= 0)
                return "Ошибка: вместимость должна быть больше нуля";
            if (capacity > 500)
                return "Ошибка: вместимость не может превышать 500 пассажиров";

            return _manager.ProcessEverything("createFlight", flightNumber, destination, capacity, 0);
        }

        public string AddPassenger(string name, string passport, int flightId)
        {
            if (string.IsNullOrEmpty(name))
                return "Ошибка: имя пассажира не может быть пустым";
            if (string.IsNullOrEmpty(passport))
                return "Ошибка: номер паспорта не может быть пустым";
            if (passport.Length < 6)
                return "Ошибка: номер паспорта должен содержать минимум 6 символов";
            if (flightId <= 0)
                return "Ошибка: идентификатор рейса должен быть положительным";

            return _manager.ProcessEverything("addPassenger", name, passport, flightId, 0);
        }
    }

    public class BookingSystem
    {
        public bool CreateBooking(BookingRequest request)
        {
            if (!ValidationRules.IsValidName(request.PassengerName)) return false;
            if (!ValidationRules.IsValidPassport(request.PassportNumber)) return false;
            if (!ValidationRules.IsValidCode(request.FlightNumber)) return false;
            Console.WriteLine("Booking created for: " + request.PassengerName);
            return true;
        }

        public bool UpdateBooking(BookingRequest request)
        {
            if (!ValidationRules.IsValidName(request.PassengerName)) return false;
            if (!ValidationRules.IsValidPassport(request.PassportNumber)) return false;
            if (!ValidationRules.IsValidCode(request.FlightNumber)) return false;
            Console.WriteLine("Booking updated for: " + request.PassengerName);
            return true;
        }

        public bool CancelBooking(BookingRequest request)
        {
            if (!ValidationRules.IsValidName(request.PassengerName)) return false;
            if (!ValidationRules.IsValidPassport(request.PassportNumber)) return false;
            if (!ValidationRules.IsValidCode(request.FlightNumber)) return false;
            Console.WriteLine("Booking cancelled for: " + request.PassengerName);
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система управления аэропортом (после рефакторинга)\n");

            var manager = new AirportManager();
            manager.ProcessEverything("addAirport", "SVOO", "Sheremetyevo", 0, 0);
            manager.ProcessEverything("createFlight", "SU100", "Istanbul", 180, 0);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}