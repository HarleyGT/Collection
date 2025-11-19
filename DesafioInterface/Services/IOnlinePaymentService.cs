using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DesafioInterface.Services
{
    interface IOnlinePaymentService
    {
        double Interest(int months, double amount);
        double PaymentRate(double amount);
    }
}
