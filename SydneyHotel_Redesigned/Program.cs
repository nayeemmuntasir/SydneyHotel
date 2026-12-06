using System;
using System.Collections.Generic;
using System.Linq;

namespace SydneyHotel
{
    public class Reservation
    {
        public const int MinNights = 1;
        public const int MaxNights = 20;

        const decimal ShortStayRate = 100m;
        const decimal MediumStayRate = 80.5m;
        const decimal LongStayRate = 75.3m;
        const decimal RoomServiceCharge = 0.10m;

        public string CustomerName { get; set; }
        public int Nights { get; set; }
        public bool RoomService { get; set; }

        public Reservation(string customerName, int nights, bool roomService)
        {
            CustomerName = customerName;
            Nights = nights;
            RoomService = roomService;
        }

        // longer stays get a cheaper rate per night
        public decimal GetNightlyRate()
        {
            if (Nights <= 3)
                return ShortStayRate;
            else if (Nights <= 10)
                return MediumStayRate;
            else
                return LongStayRate;
        }

        public decimal TotalPrice
        {
            get
            {
                decimal price = GetNightlyRate() * Nights;
                if (RoomService)
                    price += price * RoomServiceCharge;
                return price;
            }
        }
    }

    class Program
    {
        const string Line = "--------------------------------------------------------------------";

        static void Main(string[] args)
        {
            Console.WriteLine(".................Welcome to Sydney Hotel...............");

            int count = ReadNumber("\nEnter no. of customers: ", 1, 100);
            Console.WriteLine(Line);

            List<Reservation> reservations = new List<Reservation>();

            for (int i = 0; i < count; i++)
            {
                string name = ReadName("Enter customer name: ");
                int nights = ReadNumber("Enter the number of nights (1-20): ", Reservation.MinNights, Reservation.MaxNights);
                bool roomService = ReadYesNo("Do you want room service? (yes/no): ");

                Reservation booking = new Reservation(name, nights, roomService);
                reservations.Add(booking);

                Console.WriteLine($"The total price for {booking.CustomerName} is ${booking.TotalPrice:F2}");
                Console.WriteLine(Line);
            }

            Reservation highest = reservations.OrderByDescending(r => r.TotalPrice).First();
            Reservation lowest = reservations.OrderBy(r => r.TotalPrice).First();

            PrintSummary(reservations, highest, lowest);

            Console.WriteLine("Press any key to continue....");
            Console.ReadKey();
        }

        // keeps asking until the user types a number in the allowed range
        static int ReadNumber(string message, int min, int max)
        {
            int number;
            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out number) || number < min || number > max)
            {
                Console.WriteLine($"Please enter a number between {min} and {max}.");
                Console.Write(message);
            }

            return number;
        }

        // keeps asking until the user types a name that is not blank
        static string ReadName(string message)
        {
            Console.Write(message);
            string name = Console.ReadLine().Trim();

            while (name == "")
            {
                Console.WriteLine("Name cannot be empty.");
                Console.Write(message);
                name = Console.ReadLine().Trim();
            }

            return name;
        }

        static bool ReadYesNo(string message)
        {
            Console.Write(message);
            string answer = Console.ReadLine().Trim().ToLower();

            while (answer != "yes" && answer != "no")
            {
                Console.WriteLine("Please type yes or no.");
                Console.Write(message);
                answer = Console.ReadLine().Trim().ToLower();
            }

            return answer == "yes";
        }

        static void PrintSummary(List<Reservation> reservations, Reservation highest, Reservation lowest)
        {
            Console.WriteLine("\n\t\t\tSummary of reservations");
            Console.WriteLine(Line);
            Console.WriteLine("{0,-20}{1,10}{2,16}{3,14}", "Name", "Nights", "Room service", "Charge");

            foreach (Reservation r in reservations)
            {
                string service = r.RoomService ? "Yes" : "No";
                Console.WriteLine("{0,-20}{1,10}{2,16}{3,14}", r.CustomerName, r.Nights, service, "$" + r.TotalPrice.ToString("F2"));
            }

            Console.WriteLine(Line);
            Console.WriteLine($"The customer spending most is {highest.CustomerName} ${highest.TotalPrice:F2}");
            Console.WriteLine($"The customer spending least is {lowest.CustomerName} ${lowest.TotalPrice:F2}");
            Console.WriteLine($"Total income: ${reservations.Sum(x => x.TotalPrice):F2}");
            Console.WriteLine($"Average spend per customer: ${reservations.Average(x => x.TotalPrice):F2}");
            Console.WriteLine(Line);
        }
    }
}
