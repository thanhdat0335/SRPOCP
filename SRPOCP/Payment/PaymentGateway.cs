using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Payment
{
    public class PaymentGateway: IPaymentProcessor
    {
        private readonly IPaymentProcessor _paymentProcessor;
        public PaymentGateway(IPaymentProcessor paymentProcessor)
        {
            _paymentProcessor = paymentProcessor;
        }
        public void ProcessPayment(decimal amount)
        {
            _paymentProcessor.ProcessPayment(amount);
        }
    }
}
