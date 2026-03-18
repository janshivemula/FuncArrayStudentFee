


namespace Array_Collection
{
    class Array
    {
        static void Main(string[] args)
        {
            int[] fees = new int[5];

            for(int i =0; i<=fees.Length-1; i++)
            {
                Console.WriteLine("Enter fees for student {0} :  ",(i+1));
                fees[i] = int.Parse(Console.ReadLine());
                 while (fees[i] <5000 || fees[i] > 10000)
                {
                    Console.WriteLine("Invalid fees! Enter between 5000 and 10000");
                    fees[i] = int.Parse(Console.ReadLine());
                }

            }
            Discount(fees);
            Console.WriteLine("fees after discount applied is : ");
            foreach (int f in fees)
            {
                Console.WriteLine(f);
            }

        }
        static void Discount(int[] fees)
        {
            for (int i = 0; i < fees.Length; i++)
            {
                if (fees[i] > 7000)
                {
                    fees[i] = fees[i] - (fees[i] * 5 / 100);
                }
            }
        }
    }
}
