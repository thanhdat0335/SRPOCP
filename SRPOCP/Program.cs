using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape shape = new Circle(5);
            Console.WriteLine($"Area of Circle with radius {5} is {shape.Area()}");
            IShape square = new Square(4);
            Console.WriteLine($"Area of Square with side {4} is {square.Area()}");
            IShape triangle = new Triangle(3, 6);
            Console.WriteLine($"Area of Triangle with base {3} and height {6} is {triangle.Area()}");
            IShape rectangle = new Rectangle(4, 5);
            Console.WriteLine($"Area of Rectangle with length {4} and width {5} is {rectangle.Area()}");

            Console.WriteLine("----------------------------------------------");

            ILogger filelogger = new FileLogger();
            Logger logger = new Logger(filelogger);
            logger.Log("This is a log message to file.");

            ILogger logger1 = new DatabaseLogger();
            Logger Logger2 = new Logger(logger1);
            Logger2.Log("This is a log message to database.");

            Console.WriteLine("----------------------------------------------");

            
            IPaymentProcessor momoPayment = new MomoPayment();
            IPaymentProcessor paymentGateway1 = new PaymentGateway(momoPayment);
            paymentGateway1.ProcessPayment(100.00m);
            IPaymentProcessor paypalPayment = new PayPalPayment();
            IPaymentProcessor paymentGateway2 = new PaymentGateway(paypalPayment);
            paymentGateway2.ProcessPayment(200.00m);


        }
    }
}
