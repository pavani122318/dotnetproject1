using DOTNETPROJECT.Exceptions;
using DOTNETPROJECT.Interface;
using DOTNETPROJECT.Models;

namespace DOTNETPROJECT.Service;

public class BookingServices
{
    private readonly IPayment _paymentService;
    private readonly INotification _notificationsService;

    private readonly FileServices _fileService;

    public BookingServices(IPayment paymentService, INotification notificationsService, FileServices fileService)
    {
        _paymentService = paymentService;
        _notificationsService = notificationsService;
        _fileService = fileService;
    }

    public void BookTicket(Booking booking)
    {
        if (booking.TicketCount <= 0)
        {
            throw new BookingException("Ticket Must Be Greater Than Zero");
        }

        if (booking.Amount <= 0)
        {
            throw new BookingException("Amount Must Be Greater Than Zero");
        }

        _paymentService.processpayments(booking.Amount);
        _notificationsService.sendNotification("Booking Successful");

        string bookingRecord =
        $"Customer : {booking.CustomerName} | " +
        $"Movie : {booking.Show.Movie.Title} | " +
        $"Theater : {booking.Show.Theater.Name} | " +
        $"Show Time : {booking.Show.ShowTime} | " +
        $"Tickets : {booking.TicketCount} | " +
        $"Amount : {booking.Amount}";


        _fileService.SaveBooking(bookingRecord);

        Console.WriteLine("\nBooking Completed Successfully");


    }


}