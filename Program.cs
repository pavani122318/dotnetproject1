using DOTNETPROJECT.Exceptions;
using DOTNETPROJECT.Interface;
using DOTNETPROJECT.Models;
using DOTNETPROJECT.Service;

namespace DOTNETPROJECT;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Program Started");

        try
        {
            Movie movie = new Movie(1, "OG", "Telugu", 180);

            Theater theater = new Theater(1, "PSX", "Hyderabad");

            Show show = new Show(
                1,
                movie,
                theater,
                DateTime.Now.AddHours(2)
            );

            // Corrected Booking constructor order
            Booking booking = new Booking(
                101,
                "Neelapu",
                4,
                800,
                show
            );

            IPayment paymentService = new UpiPaymentService();
            INotification notificationService = new EmailNotification();

            FileServices fileService = new FileServices();

            BookingServices bookingService = new BookingServices(
                paymentService,
                notificationService,
                fileService
            );

            bookingService.BookTicket(booking);

            fileService.DisplayBookingHistory();
        }
        catch (BookingException ex)
        {
            Console.WriteLine($"Booking Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"System Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nApplication Closed");
        }
    }
}