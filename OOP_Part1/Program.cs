namespace OOP_Part1
{

    class Room
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public double PricePerNight { get; set; }
        public bool IsAvailable { get; set; }

        public Room(int roomNumber, string roomType, double pricePerNight)
        {
            RoomNumber = roomNumber;
            RoomType = roomType;
            PricePerNight = pricePerNight;
            IsAvailable = true;
        }

        public void DisplayRoom()
        {
            string status = IsAvailable ? "Available" : "Booked";
            Console.WriteLine("RoomNumber   |    RoomType    |    PricePerNight OMR    |   status");
        }
    }

    class Guest
    {
        public string GuestId { get; set; }
        public string GuestName { get; set; }
        public string RoomNumber { get; set; }
        public string CheckInDate { get; set; }
        public int TotalNights { get; set; }
        public double PricePerNight { get; set; }

        public Guest(string guestId, string guestName, string checkInDate, int totalNights)
        {
            GuestId = guestId;
            GuestName = guestName;
            CheckInDate = checkInDate;
            TotalNights = totalNights;
            RoomNumber = "Not Assigned";
            PricePerNight = 0;
        }

        public double CalculateTotalCost()
        {
            return PricePerNight * TotalNights;
        }

        public void DisplayGuest()
        {
            Console.WriteLine("ID: GuestId | Name: GuestName | Room: RoomNumber |  Check in: CheckInDate |  Nights: TotalNights |  Total: OMR CalculateTotalCost");
        }
    }


    class Program
    {

        static void Main(string[] args)
        {
            List<Room> rooms = new List<Room>();
            List<Guest> guests = new List<Guest>();


            rooms.Add(new Room(101, "Single", 25.00));
            rooms.Add(new Room(102, "Single", 30.00));
            rooms.Add(new Room(201, "Double", 55.00));
            rooms.Add(new Room(202, "Double", 60.00));
            rooms.Add(new Room(301, "Suite", 120.00));
            rooms.Add(new Room(302, "Suite", 150.00));

            bool running = true;
            while (running)
            {
                Console.WriteLine("================================================");
                Console.WriteLine("      GRAND VISTA HOTEL — MANAGEMENT SYSTEM");
                Console.WriteLine("================================================");
                Console.WriteLine("1. Add New Room");
                Console.WriteLine("2. Register New Guest");
                Console.WriteLine("3. Book a Room for a Guest");
                Console.WriteLine("4. Search & Filter Rooms");
                Console.WriteLine("5. Guest & Booking Statistics");
                Console.WriteLine("6. Check Out a Guest");
                Console.WriteLine("7. Remove Unavailable Rooms");
                Console.WriteLine("0. Exit");
                Console.WriteLine("================================================");
                Console.Write("Enter your choice: _");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewRoom(rooms);
                        break;

                    case "2":
                        RegisterGuest(guests);
                        break;

                    case "3":
                        BookRoom(rooms, guests);
                        break;

                    case "4":
                        SearchFilterRooms(rooms);
                        break;

                    case "5":

                        break;

                    case "6":

                        break;

                    case "7":

                        break;

                    case "0":
                        running = false; Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice Try again");
                        break;

                } // switch

            } // while
        } // main
        static void AddNewRoom(List<Room> rooms)
        {
            Console.WriteLine("Add New Room: ");

            int roomNumber;
            while (true)
            {
                Console.Write("Enter room number: ");
                if (int.TryParse(Console.ReadLine(), out roomNumber) && roomNumber > 0)
                    break;
                Console.WriteLine("Error: Please enter a valid positive room number.");
            }

            if (rooms.Any(r => r.RoomNumber == roomNumber))
            {
                Console.WriteLine("Error: Room roomNumber already exists No changes made.");
                return;
            }

            string roomType;
            while (true)
            {
                Console.Write("Enter room type (Single / Double / Suite): ");
                roomType = Console.ReadLine().Trim().ToLower();
                if (roomType == "single" || roomType == "double" || roomType == "suite")
                {
                    double price;
                    while (true)
                    {
                        Console.Write("Enter price per night (OMR): ");
                        if (double.TryParse(Console.ReadLine(), out price) && price > 0)
                            break;

                        Console.WriteLine("Error: Please enter a valid positive price.");
                    }

                    rooms.Add(new Room(roomNumber, roomType, price));

                    Console.WriteLine("Room added successfully!");
                    Console.WriteLine("RoomNumber  |   roomType  |  OMR price night  |   Available");
                    Console.WriteLine("Total rooms now: rooms Count");
                }
                else
                {
                    Console.WriteLine("Error: Type must be Single, Double, or Suite");
                }
            }
        }
        static void RegisterGuest(List<Guest> guests)
        {
            Console.WriteLine("Register New Guest: ");

            Console.Write("Enter guest name: ");
            string name = Console.ReadLine().Trim();

            Console.Write("Enter check in date 2025-06-15: ");
            string checkIn = Console.ReadLine().Trim();

            int nights;
            while (true)
            {
                Console.Write("Enter number of nights: ");
                if (int.TryParse(Console.ReadLine(), out nights) && nights > 0) break;
                Console.WriteLine("Error: Nights must be a positive integer.");
            }

            string guestId = $"{(guests.Count + 1):D3}";

            guests.Add(new Guest(guestId, name, checkIn, nights));

            Console.WriteLine("Guest registered successfully!");
            Console.WriteLine($"ID: {guestId} | Name: {name}  Check in: {checkIn} | Nights: {nights}");
            Console.WriteLine("Room: Not Assigned (book via menu option 3)");

        }
        static void BookRoom(List<Room> rooms, List<Guest> guests)
        {
            Console.WriteLine("Book a Room");

            Console.Write("Enter guest ID (e.g. G001): ");
            string guestId = Console.ReadLine().Trim().ToUpper();

            Guest guest = guests.FirstOrDefault(g => g.GuestId == guestId);
            if (guest == null)
            {
                Console.WriteLine("Error: Guest '{guestId}' not found.");
                return;
            }

            int roomNumber;
            while (true)
            {
                Console.Write("Enter room number to book: ");
                if (int.TryParse(Console.ReadLine(), out roomNumber)) break;
                Console.WriteLine("Error: Please enter a valid room number.");
            }

            Room room = rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (room == null)
            {
                Console.WriteLine($"Error: Room {roomNumber} not found.");
                return;
            }

            if (!room.IsAvailable)
            {
                Console.WriteLine("Error: Room is already booked.");
                return;
            }

            guest.RoomNumber = roomNumber.ToString();
            guest.PricePerNight = room.PricePerNight;
            room.IsAvailable = false;

            Console.WriteLine(" Booking confirmed!");
            Console.WriteLine($"Guest: {guest.GuestName}");
            Console.WriteLine($"Room: #{room.RoomNumber} ({room.RoomType})");
            Console.WriteLine($"Price/Night: OMR {room.PricePerNight:F2}");
            Console.WriteLine($"Total Nights: {guest.TotalNights}");
            Console.WriteLine($"Total Cost: OMR {guest.CalculateTotalCost():F2}");
        }
        static void SearchFilterRooms(List<Room> rooms)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Search & Filter Rooms ---");
                Console.WriteLine("1. Show all available rooms");
                Console.WriteLine("2. Filter by room type");
                Console.WriteLine("3. Filter by max price");
                Console.WriteLine("4. Room price statistics");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                string sub = Console.ReadLine();

                switch (sub)
                {
                    case "1":
                        var available = rooms
                            .Where(r => r.IsAvailable)
                            .OrderBy(r => r.PricePerNight)
                            .ToList();

                        Console.WriteLine($"Available Rooms ({available.Count} found):");
                        if (available.Count == 0)
                            Console.WriteLine("No rooms found for the selected criteria.");
                        else
                            available.ForEach(r => r.DisplayRoom());
                        break;

                    case "2":
                        Console.Write("Enter room type (Single / Double / Suite): ");
                        string type = Console.ReadLine().Trim();

                        var byType = rooms
                            .Where(r => r.RoomType.ToLower() == type.ToLower())
                            .ToList();

                        Console.WriteLine($"Rooms of type '{type}' ({byType.Count} found):");
                        if (byType.Count == 0)
                            Console.WriteLine("No rooms found for the selected criteria.");
                        else
                            byType.ForEach(r => r.DisplayRoom());
                        break;

                    case "3":
                        double maxPrice;
                        while (true)
                        {
                            Console.Write("Enter maximum price per night (OMR): ");
                            if (double.TryParse(Console.ReadLine(), out maxPrice) && maxPrice > 0) break;
                            Console.WriteLine("Error: Enter a valid positive price.");
                        }

                        var byPrice = rooms
                            .Where(r => r.IsAvailable && r.PricePerNight <= maxPrice)
                            .OrderBy(r => r.PricePerNight)
                            .ToList();

                        Console.WriteLine($"Available rooms at or below OMR {maxPrice:F2} ({byPrice.Count} found):");
                        if (byPrice.Count == 0)
                            Console.WriteLine("No rooms found for the selected criteria.");
                        else
                            byPrice.ForEach(r => r.DisplayRoom());
                        break;

                    case "4":
                        int totalRooms = rooms.Count();
                        int availableCount = rooms.Count(r => r.IsAvailable);
                        double avgPrice = rooms.Average(r => r.PricePerNight);
                        double minPrice = rooms.Min(r => r.PricePerNight);
                        double maxPriceStat = rooms.Max(r => r.PricePerNight);

                        Console.WriteLine("Room Price Statistics!");
                        Console.WriteLine($"Total Rooms: {totalRooms}");
                        Console.WriteLine($"Available Rooms: {availableCount}");
                        Console.WriteLine($"Average Price: OMR {avgPrice:F2}");
                        Console.WriteLine($"Cheapest Room: OMR {minPrice:F2}");
                        Console.WriteLine($"Most Expensive: OMR {maxPriceStat:F2}");
                        break;

                    case "0": back = true; break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;

                }
            } 
        } 
    }
}
