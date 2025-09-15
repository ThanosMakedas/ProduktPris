namespace ProduktPris
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Price Calculator");
            Console.WriteLine("How many products do you wanna buy?");
            var totalProducts = int.Parse(Console.ReadLine());

            Console.WriteLine("How much do you wanna pay for each product?");
            var price = int.Parse(Console.ReadLine());

            Console.WriteLine("How much is the VAT in procent?");
            var vat = double.Parse(Console.ReadLine());

            double totalPrice = 0;
            if (vat <= 0)
            {                
                totalPrice = CalculatorPrice(totalProducts, price);
            }
            else
            {
                totalPrice = CalculatorPrice(totalProducts, price, vat);
            }
            Console.WriteLine($"Total Price inc. VAT: {totalPrice} kr");
        }

        private static double CalculatorPrice(
            int totalProducts,
            int price,
            double vat = 0.25)
        {
            var totalPrice = (totalProducts*price)*(1+vat);
            return totalPrice;
        }
        
            
        }
    }

