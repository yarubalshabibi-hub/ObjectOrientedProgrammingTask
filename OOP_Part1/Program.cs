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

                        break;

                    case "3":

                        break;

                    case "4":

                        break;

                    case "5": 

                        break;

                    case "6": 

                        break;

                    case "7": 

                        break;

                    case "0": running = false; Console.WriteLine("Goodbye!");
                        break;

                    default: Console.WriteLine("Invalid choice Try again");
                        break;

                }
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
            }
        }
    }
}





        

