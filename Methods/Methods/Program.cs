namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            method_One method_One = new method_One();
           int b= method_One.TOadd(3);
            Method_two method_Two = new Method_two();
            Console.WriteLine(b);
            Console.WriteLine(method_Two.Sqrroot(b));



            /*
             * int a = 10;
            int b = 20;
            int c = a + b;
                
            int sqr = c*c;

             */

        }
    }
}
