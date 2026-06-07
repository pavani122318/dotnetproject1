namespace DOTNETPROJECT.Exceptions
{
    using System;

    public class BookingException : Exception
    {
        public BookingException(string message) : base(message)
        {
        }
    }
}