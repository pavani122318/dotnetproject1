using DOTNETPROJECT.Interface;
namespace DOTNETPROJECT.Service;
 public class  CardPaymentService: IPayment
{
   public void processpayments(decimal Amount)
    {
        Console.WriteLine($"Cardpayment success:{Amount}");
    } 
}
