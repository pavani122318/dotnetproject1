using DOTNETPROJECT.Interface;
namespace DOTNETPROJECT.Service;
 public class UpiPaymentService: IPayment
{
   public void processpayments(decimal Amount)
    {
        Console.WriteLine($"Upi payment success:{Amount}");
    } 
}
