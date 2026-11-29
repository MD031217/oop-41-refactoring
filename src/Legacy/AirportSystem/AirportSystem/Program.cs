using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;

namespace OOP41Itog.Legacy
{
    public interface IAirportManager
    {
        string ProcessEverything(string operation, string param1, string param2, int param3, double param4);
    }

    public class AirportService
    {
        public List<string> Airports { get; private set; } = new List<string>();
        public List<string> Airlines { get; private set; } = new List<string>();
        public string AddAirport(string code, string name)
        {
            if (string.IsNullOrEmpty(code) || code.Length == 0)
                return "Invalid airport name";
            if (code.Length <= 3)
                return "Airport code too short";
            if (Airports.Contains(code))
                return "Airport already exists";
            Airports.Add(code);
            return "Airport added: " + code;
        }
        public string AddAirline(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length == 0)
                return "Invalid airline name";
            if (code.Length <= 3)
                return "Airline code too short";
            if (Airlines.Contains(code))
                return "Airline already exists";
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
            if (string.IsNullOrEmpty(flightNumber) || string.IsNullOrEmpty(destination) || capacity <= 0)
                return "Invalid flight parameters";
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
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(passport) || flightId <= 0)
                return "Invalid passenger data";

            string passengerRecord = name + "|" + passport + "|" + flightId.ToString();
            Passengers.Add(passengerRecord);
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
            if (string.IsNullOrEmpty(passengerId) || weight <= 0)
                return "Invalid luggage data";
            bool isOverweight = weight > 23.0;
            bool isFragile = type == "fragile";
            bool isSpecial = type == "special";
            double fee = 0;
            if (isOverweight) fee += (weight - 23.0) * 10.0;
            if (isFragile) fee += 50.0;
            if (isSpecial) fee += 100.0;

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
                if (parts.Length >= 3)
                {
                    foreach (var lugg in luggage)
                    {
                        if (lugg.StartsWith(parts[0]))
                        {
                            if (parts[0].Contains("BAD"))
                            {
                                allClear = false;
                                return "Security threat detected!";
                            }
                        }
                    }
                }
            }
            return allClear ? "Security check passed" : "";
        }
    }
    public class ReportService
    {
        public string GenerateReport(List<string> airports, List<string> airlines,
                                      int totalFlights, int totalPassengers,
                                      int totalRevenue, DateTime lastUpdate)
        {
            Console.WriteLine("Total Airports: " + airports.Count);
            Console.WriteLine("Total Airlines: " + airlines.Count);
            Console.WriteLine("Total Flights: " + totalFlights);
            Console.WriteLine("Total Passengers: " + totalPassengers);
            Console.WriteLine("Total Revenue: " + totalRevenue);
            Console.WriteLine("Last Update: " + lastUpdate);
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
        public List<string> crew => new List<string>();
        public List<string> luggage => _luggageService.Luggage;
        public int totalRevenue => _flightService.TotalRevenue;
        public int totalPassengers => _passengerService.TotalPassengers;
        public int totalFlights => _flightService.TotalFlights;
        public bool isOperational = true;
        public string currentStatus = "Active";
        public DateTime lastUpdate = DateTime.Now;

        public AirportManager()
        {
        }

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
                    result = _reportService.GenerateReport(airports, airlines, totalFlights,
                                                            totalPassengers, totalRevenue, lastUpdate);
                    break;
                default:
                    result = "Unknown operation";
                    break;
            }
            lastUpdate = DateTime.Now;
            return result;
        }
    }

    public enum LuggageType
    {
        HandLuggage,
        CheckedLuggage,
        SpecialLuggage
    }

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
        public HandLuggage()
        {
            Type = LuggageType.HandLuggage;
        }
        public bool IsWithinLimits()
        {
            return Weight <= MAX_WEIGHT && Size <= MAX_SIZE;
        }
        public override string ToString()
        {
            return $"Ручная кладь: {Description}, Вес: {Weight}кг, Размер: {Size}см";
        }
    }

    public class CheckedLuggage : Luggage
    {
        public bool IsFragile { get; set; }
        public bool NeedsSpecialHandling { get; set; }
        public double HandlingFee { get; set; }
        public CheckedLuggage()
        {
            Type = LuggageType.CheckedLuggage;
        }
        public double CalculateFee()
        {
            double fee = HandlingFee;
            if (IsFragile) fee += 50.0;
            if (NeedsSpecialHandling) fee += 100.0;
            if (Weight > 23.0) fee += (Weight - 23.0) * 10.0;
            return fee;
        }

        public override string ToString()
        {
            return $"Регистрируемый багаж: {Description}, Вес: {Weight}кг, Хрупкий: {IsFragile}, Сбор: {CalculateFee()}руб";
        }
    }

    // НЕДОСТАТОК 21: Параллельные иерархии наследования
    public abstract class Vehicle
    {
        public string Model;
        public int Capacity;
    }

    public class PassengerVehicle : Vehicle
    {
        public int SeatCount;
    }

    public class CargoVehicle : Vehicle
    {
        public double MaxWeight;
    }

    public abstract class VehicleValidator
    {
        public abstract bool Validate(Vehicle vehicle);
    }

    public class PassengerVehicleValidator : VehicleValidator
    {
        public override bool Validate(Vehicle vehicle)
        {
            if (vehicle is PassengerVehicle pv)
            {
                return pv.SeatCount > 0;
            }
            return false;
        }
    }

    public class CargoVehicleValidator : VehicleValidator
    {
        public override bool Validate(Vehicle vehicle)
        {
            if (vehicle is CargoVehicle cv)
            {
                return cv.MaxWeight > 0;
            }
            return false;
        }
    }

    // НЕДОСТАТОК 22: Посредник
    public class FlightService
    {
        private readonly IAirportManager _manager;

        public FlightService(IAirportManager manager)
        {
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        }

        public string AddFlight(string flightNumber, string destination, int capacity)
        {
            return _manager.ProcessEverything("createFlight", flightNumber, destination, capacity, 0);
        }

        public string AddPassenger(string name, string passport, int flightId)
        {
            return _manager.ProcessEverything("addPassenger", name, passport, flightId, 0);
        }
    }

    // НЕДОСТАТОК 23: Расходящиеся модификации
    public class Flight
    {
        public string FlightNumber;
        public string Destination;
        public DateTime DepartureTime;
        public DateTime ArrivalTime;
        public int PassengerCount;
        public double TotalRevenue;
        public string Status;
        public bool IsDelayed;
        public string DelayReason;
        public int DelayMinutes;
        public string Gate;
        public string Terminal;
        public List<string> Crew;
        public List<string> Passengers;
        public void UpdateDepartureTime(DateTime newTime)
        {
            DepartureTime = newTime;
        }

        public void UpdateArrivalTime(DateTime newTime)
        {
            ArrivalTime = newTime;
        }

        public void SetStatus(string newStatus)
        {
            Status = newStatus;
        }

        public void SetDelay(bool isDelayed, string reason, int minutes)
        {
            IsDelayed = isDelayed;
            DelayReason = reason;
            DelayMinutes = minutes;
        }

        public void AddPassenger(string passenger)
        {
            if (Passengers == null) Passengers = new List<string>();
            Passengers.Add(passenger);
            PassengerCount++;
        }

        public void RemovePassenger(string passenger)
        {
            if (Passengers != null && Passengers.Contains(passenger))
            {
                Passengers.Remove(passenger);
                PassengerCount--;
            }
        }

        public void AddCrew(string crewMember)
        {
            if (Crew == null) Crew = new List<string>();
            Crew.Add(crewMember);
        }
    }

    // НЕДОСТАТОК 24: Завистливые функции
    public class FlightReporter
    {
        public string GenerateDetailedReport(Flight flight)
        {
            // Класс знает слишком много о внутренностях Flight
            string report = "";
            report += "Flight: " + flight.FlightNumber + "\n";
            report += "Destination: " + flight.Destination + "\n";
            report += "Departure: " + flight.DepartureTime + "\n";
            report += "Arrival: " + flight.ArrivalTime + "\n";
            report += "Passengers: " + flight.PassengerCount + "\n";
            report += "Revenue: " + flight.TotalRevenue + "\n";
            report += "Status: " + flight.Status + "\n";
            if (flight.IsDelayed)
            {
                report += "DELAYED: " + flight.DelayReason + " (" + flight.DelayMinutes + " min)\n";
            }
            report += "Gate: " + flight.Gate + "\n";
            report += "Terminal: " + flight.Terminal + "\n";
            if (flight.Passengers != null)
            {
                report += "Passenger List:\n";
                foreach (var p in flight.Passengers)
                {
                    report += "  - " + p + "\n";
                }
            }
            return report;
        }
    }

    // НЕДОСТАТОК 25: Группы данных
    public class BookingSystem
    {
        // Одна и та же группа параметров передается везде
        public bool CreateBooking(string passengerName, string passportNumber, string flightNumber,
                                   string seatClass, int luggageCount, double totalWeight,
                                   bool hasSpecialNeeds, string contactEmail, string contactPhone)
        {
            // Валидация
            if (string.IsNullOrEmpty(passengerName)) return false;
            if (string.IsNullOrEmpty(passportNumber)) return false;
            if (string.IsNullOrEmpty(flightNumber)) return false;
            Console.WriteLine("Booking created for: " + passengerName);
            return true;
        }

        public bool UpdateBooking(string passengerName, string passportNumber, string flightNumber,
                                   string seatClass, int luggageCount, double totalWeight,
                                   bool hasSpecialNeeds, string contactEmail, string contactPhone)
        {
            // Та же валидация
            if (string.IsNullOrEmpty(passengerName)) return false;
            if (string.IsNullOrEmpty(passportNumber)) return false;
            if (string.IsNullOrEmpty(flightNumber)) return false;
            Console.WriteLine("Booking updated for: " + passengerName);
            return true;
        }

        public bool CancelBooking(string passengerName, string passportNumber, string flightNumber,
                                   string seatClass, int luggageCount, double totalWeight,
                                   bool hasSpecialNeeds, string contactEmail, string contactPhone)
        {
            // Та же валидация
            if (string.IsNullOrEmpty(passengerName)) return false;
            if (string.IsNullOrEmpty(passportNumber)) return false;
            if (string.IsNullOrEmpty(flightNumber)) return false;
            Console.WriteLine("Booking cancelled for: " + passengerName);
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система управления аэропортом\n");
            var manager = new AirportManager();
            manager.ProcessEverything("addAirport", "SVOO", "Sheremetyevo", 0, 0);
            manager.ProcessEverything("createFlight", "SU100", "Istanbul", 180, 0);
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}