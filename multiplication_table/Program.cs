class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the multiple: ");
        int num = 0 ;
        if (!int.TryParse(Console.ReadLine(),out num))
        {
            Console.WriteLine("please enter the valid number");
        }
        Console.WriteLine("enter the repititions :");
        int rep=0;
        if(!int.TryParse(Console.ReadLine(),out rep)  && rep>0)
        {
            Console.WriteLine("please enter the valid number ");
        }
        int []result = Multable(num,rep);
        foreach (var i in result)
        {
            Console.WriteLine(i);
        }
    }
    static int[] Multable(int num, int rep)
    {
        int []ans=new int[rep];
        int count =1 ; 
        for(int i =1 ; i<=rep ; i++)
        {
            ans[i-1]=num*i;
        }
        return ans;
    }
}