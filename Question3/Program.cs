using System;

namespace RoomRental
{
    enum RoomType
    {
        Single,
        Double,
        Flat,
        Apartment
    }

    class Room
    {
        public decimal RentPerMonth { get; set; }
        public int NumberOfRooms { get; set; }

        public RoomType Type { get; set; }

        public decimal TotalRent
        {
            get
            {
                return RentPerMonth * NumberOfRooms;
            }
        }

        public Room()
        {
            RentPerMonth = 0;
            NumberOfRooms = 0;
            Type = RoomType.Single;
        }

        public Room(decimal rentPerMonth, int numberOfRooms, RoomType type)
        {
            RentPerMonth = rentPerMonth;
            NumberOfRooms = numberOfRooms;
            Type = type;
        }

        public void PrintDetails()
        {
            Console.WriteLine("Room Details");
            Console.WriteLine("-------------------------");
            Console.WriteLine($"Room Type      : {Type}");
            Console.WriteLine($"Rent Per Month : {RentPerMonth}");
            Console.WriteLine($"No. of Rooms   : {NumberOfRooms}");
            Console.WriteLine($"Total Rent     : {TotalRent}");
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Room room1 = new Room();

            room1.RentPerMonth = 12000;
            room1.NumberOfRooms = 2;
            room1.Type = RoomType.Double;

            Room room2 = new Room(18000, 3, RoomType.Apartment);

            Console.WriteLine("Object Created Using Default Constructor");
            room1.PrintDetails();

            Console.WriteLine("Object Created Using Parameterized Constructor");
            room2.PrintDetails();
        }
    }
}