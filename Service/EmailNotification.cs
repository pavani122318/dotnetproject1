using System.Transactions;
using DOTNETPROJECT.Interface;
namespace DOTNETPROJECT.Service;
public class EmailNotification : INotification
{
    public void sendNotification(string message)
    {
        Console.WriteLine($" send message");
    }
}