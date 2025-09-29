namespace Chapchap.Interfaces
{
    public interface IMobileAction
    {
        void PerformSendSMS(int idJobPhone, string msg, string destinationPhone);
        void PerformMoneyRetrait(int idJobPhone, decimal retraitAmount, string destinationPhone);
    }
}