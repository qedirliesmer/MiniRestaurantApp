using Microsoft.EntityFrameworkCore;
using MiniRestaurantApp.Context;
using MiniRestaurantApp.DTOs.DiningTableDTOs;
using MiniRestaurantApp.DTOs.ReservationDTOs;
using MiniRestaurantApp.DTOs.RestaurantDTOs;
using MiniRestaurantApp.Entities;
using MiniRestaurantApp.Validations.DiningTableValidations;
using MiniRestaurantApp.Validations.ReservationValidations;
using MiniRestaurantApp.Validations.RestaurantValidations;

Console.WriteLine("Hello, World!");

AppDbContext _context = new();
_context.Database.Migrate();

while (true)
{
    Console.WriteLine("\n======= RESTAURANT SYSTEM MENU =======");
    Console.WriteLine("--- Restaurant ---");
    Console.WriteLine("1. Add Restaurant | 2. List Restaurants | 3. Delete Restaurant");
    Console.WriteLine("--- Dining Tables ---");
    Console.WriteLine("4. Add Table to Restaurant | 5. List Tables by Restaurant");
    Console.WriteLine("--- Reservations ---");
    Console.WriteLine("6. Create Reservation | 7. List Reservations | 8. Update Reservation | 9. Cancel Reservation");
    Console.WriteLine("0. Exit");
    Console.Write("\nSelect an option: ");

    string choice = Console.ReadLine() ?? "";
    if (choice == "0") break;

    if (choice == "1")
    {
        Console.Write("Enter Restaurant Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter City: ");
        string city = Console.ReadLine() ?? "";

        var request = new CreateRestaurantRequest { Name = name, City = city };
        var validator = new CreateRestaurantValidation();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            foreach (var error in result.Errors) Console.WriteLine("Validation Error: " + error.ErrorMessage);
            continue;
        }

        try
        {
            _context.Restaurants.Add(new Restaurant { Name = name, City = city });
            _context.SaveChanges();
            Console.WriteLine("Success: Restaurant added!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("DB Error: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }

    else if (choice == "2")
    {
        var list = _context.Restaurants.ToList();
        Console.WriteLine("\nRestaurants:");
        foreach (var r in list) Console.WriteLine($"ID: {r.Id}, Name: {r.Name}");
    }
    else if (choice == "3")
    {
        Console.Write("Enter Restaurant ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var res = _context.Restaurants.Find(id);
            if (res != null)
            {
                try
                {
                    _context.Restaurants.Remove(res);
                    _context.SaveChanges();
                    Console.WriteLine("Success: Restaurant deleted!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("DB Error: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }
            else
            {
                Console.WriteLine("Error: Restaurant not found!");
            }
        }
    }


    else if (choice == "4")
    {
        Console.Write("Enter Restaurant ID: ");
        int.TryParse(Console.ReadLine(), out int resId);

        Console.Write("Enter Table Number (e.g. 1, 2, 3): ");
        int.TryParse(Console.ReadLine(), out int tableNum);

        Console.Write("Enter Table Capacity: ");
        int.TryParse(Console.ReadLine(), out int cap);

        var request = new CreateDiningTableRequest { RestaurantId = resId, Capacity = cap };
        var validator = new CreateDiningTableValidation();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            foreach (var error in result.Errors) Console.WriteLine("Error: " + error.ErrorMessage);
            continue;
        }

        try
        {
            _context.DiningTables.Add(new DiningTable
            {
                RestaurantId = resId,
                Capacity = cap,
                DiningTableNumber = tableNum 
            });
            _context.SaveChanges();
            Console.WriteLine("Success: Table added!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Constraint Error: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }
    else if (choice == "5") 
    {
        Console.Write("Enter Restaurant ID to see its tables: ");
        if (int.TryParse(Console.ReadLine(), out int resId))
        {
            var tables = _context.DiningTables
                                 .Where(t => t.RestaurantId == resId)
                                 .ToList();

            if (tables.Count == 0)
            {
                Console.WriteLine("No tables found for this restaurant.");
            }
            else
            {
                Console.WriteLine($"\n--- Tables for Restaurant ID: {resId} ---");
                foreach (var t in tables)
                {
                    Console.WriteLine($"Table ID: {t.Id} | Capacity: {t.Capacity}");
                }
            }
        }
    }


    else if (choice == "6")
    {
        Console.Write("Customer Name: ");
        string cName = Console.ReadLine() ?? "";
        Console.Write("Guest Count: ");
        int.TryParse(Console.ReadLine(), out int guests);
        Console.Write("Table ID: ");
        int.TryParse(Console.ReadLine(), out int tId);

        var table = _context.DiningTables.Find(tId);

        if (table == null)
        {
            Console.WriteLine("Error: Table not found!");
            continue;
        }

        var request = new CreateReservationRequest
        {
            CustomerName = cName,
            GuestCount = guests,
            DiningTableId = tId,
            ReservationDate = DateTime.UtcNow.AddDays(1)
        };

        var validator = new CreateReservationValidation();
        var vResult = validator.Validate(request);

        if (!vResult.IsValid)
        {
            foreach (var err in vResult.Errors) Console.WriteLine("Error: " + err.ErrorMessage);
            continue;
        }

        try
        {
            _context.Reservations.Add(new Reservation
            {
                CustomerName = cName,
                GuestCount = guests,
                DiningTableId = tId,
                RestaurantId = table.RestaurantId, 
                ReservationDate = request.ReservationDate
            });

            _context.SaveChanges();
            Console.WriteLine("Success: Reservation created!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("DB Constraint Error: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }
    else if (choice == "7") 
    {
        Console.Write("Enter Restaurant ID: ");
        if (int.TryParse(Console.ReadLine(), out int resId))
        {
            var reservations = _context.Reservations
                .Include(r => r.DiningTable)
                .Where(r => r.DiningTable.RestaurantId == resId)
                .ToList();

            if (reservations.Count == 0)
            {
                Console.WriteLine("No reservations found for this restaurant.");
            }
            else
            {
                Console.WriteLine($"\n--- Reservations for Restaurant ID: {resId} ---");
                foreach (var r in reservations)
                {
                    Console.WriteLine($"ID: {r.Id} | Customer: {r.CustomerName} | Guests: {r.GuestCount} | Table: {r.DiningTableId}");
                }
            }
        }
    }

    else if (choice == "8")
    {
        Console.Write("Enter Reservation ID to update: ");
        int.TryParse(Console.ReadLine(), out int resId);

        var res = _context.Reservations.Find(resId);
        if (res == null) { Console.WriteLine("Not found!"); continue; }

        Console.Write("New Guest Count: ");
        int.TryParse(Console.ReadLine(), out int newGuests);

        var request = new UpdateReservationRequest
        {
            Id = resId,
            GuestCount = newGuests,
            CustomerName = res.CustomerName,
            DiningTableId = res.DiningTableId,
            ReservationDate = DateTime.UtcNow.AddDays(1)
        };

        var validator = new UpdateReservationValidation();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            foreach (var error in result.Errors) Console.WriteLine("Error: " + error.ErrorMessage);
            continue;
        }

        res.GuestCount = newGuests;
        _context.SaveChanges();
        Console.WriteLine("Updated successfully!");
    }

    else if (choice == "9")
    {
    Console.Write("Enter Reservation ID to cancel: ");
    int.TryParse(Console.ReadLine(), out int id);
    var r = _context.Reservations.Find(id);
    if (r != null)
    {
        _context.Reservations.Remove(r);
        _context.SaveChanges();
        Console.WriteLine("Cancelled!");
    }
    }
}