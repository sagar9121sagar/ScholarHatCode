namespace HandsOnLabs.GettingStarted
{
    class SwapNumWith3Variable
    {
        public void SwapNumbers(int num1, int num2)
        {
            Console.WriteLine($"before Swapping: num1 = {num1}, num2 = {num2}");
            //int temp;
            //temp = num1;
            //num1 = num2;
            //num2 = temp;
            num1 = num1 + num2;//30
             num2 = num1 - num2;//
            num1 = num1 - num2; 
            Console.WriteLine($"After Swapping: num1 = {num1}, num2 = {num2}");
        }
    }
}
