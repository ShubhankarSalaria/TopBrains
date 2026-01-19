class Program
{
    public static void Main(string[] args)
    {
        int num = 0;
        if(!int.TryParse(Console.ReadLine(),out num))
        {
            Console.WriteLine("please enter valid number");
        }
        if (!IsPrime(num)&&num>0)
        {
            Console.WriteLine(((Islucky(num))?"lUCKY NUMBER": "NON LUCKY NUMBER"));
        }
        else
        {
            Console.WriteLine("Non lucky number");
        }
    }
    public static bool IsPrime(int num)
    {
        for(int i =2 ; i <= Math.Sqrt(num);i++)
        {
            if (num%i==0)
            {
                return false;
            }
        }
        return true;
    }
    public static bool Islucky(int num)
    {
        int sumD = SumOfDigit(num);
        int Dsqr=sumD*sumD;
        int numSqr=num*num;
        int numSqrsum=SumOfDigit(numSqr);
        return Dsqr==numSqrsum;
    }
    public static int SumOfDigit(int num)
    {
        int sum =0 ;
        while (num > 0)
        {
            sum += num%10;
            num/=10;
        }
        return sum;
    }
}