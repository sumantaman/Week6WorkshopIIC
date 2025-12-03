using System;

namespace Task_2
{
    public class DelegateTask2
    {
        public delegate double DiscountStrategy(double price);

        // FestivalDiscount: 20% off, so return 80% of the price.
        public static double FestivalDiscount(double price)
        {
            // Correction: Return price * (1 - 0.20)
            return price * 0.80;
        }

        // SeasonDiscount: 10% off, so return 90% of the price.
        public static double SeasonDiscount(double price)
        {
            // Correction: Return price * (1 - 0.10)
            return price * 0.90;
        }

        // noDiscount: returns price as it is (this one was already correct).
        public static double noDiscount(double price) => price;

        public static void RunTask2()
        {
            Console.WriteLine("--- Discount Strategy Demonstration ---");
            double originalPrice = 2000;
            Console.WriteLine($"Original Price: {originalPrice:C}\n");

            // 1. Festival Discount (20% off)
            DiscountStrategy ss1 = FestivalDiscount;
            double price1 = ss1(originalPrice);
            Console.WriteLine($"Price with Festival Discount (20% off): {price1:C}");

            // 2. Seasonal Discount (10% off)
            DiscountStrategy ss2 = SeasonDiscount;
            double price2 = ss2(originalPrice);
            Console.WriteLine($"Price with Seasonal Discount (10% off): {price2:C}");

            // 3. No Discount (0% off)
            DiscountStrategy ss3 = noDiscount;
            double price3 = ss3(originalPrice);
            Console.WriteLine($"Price with No Discount (0% off): {price3:C}");
        }
    }
}


