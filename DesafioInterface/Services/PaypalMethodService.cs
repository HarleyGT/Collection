using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioInterface.Services
{
    internal class PaypalMethodService : IOnlinePaymentService
    {
        private const double FeePercentage = 0.02;
        private const double MonthlyInterest = 0.01;
        public double Interest(int month, double amount)
        {
            return amount * (MonthlyInterest * month);
        }
        public double PaymentRate(double amount)
        {
            return amount * FeePercentage;
        }
    }
}
