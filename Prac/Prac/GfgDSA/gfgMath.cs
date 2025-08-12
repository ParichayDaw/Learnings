namespace Prac.GfgDSA;

public static class gfgMath
{
    static gfgMath()
    {
        Console.WriteLine("You are using math func :-");
    }

    public static void dummyprac(int a, int b)           // HERE YOU TAKE TESTS
    {

    }

    public static int countDigits(int num)
    {
        int res = 0;
        
        while (num > 0)
        {
            num = num / 10;
            res++;
        }
        res = num % 10;
        return res;
    }

    public static bool palindrome(int num)
    {
        int comp = num;
        int rev = 0;
        while (comp != 0) 
        {
            rev = rev * 10 + (comp % 10);
            comp = comp / 10;
        }
        if(rev == num)
            return true;
        else
            return false;
    }

    public static double factorialOfNum(int num)
    {
        double res = 1,temp = num;
        if(num ==0)
            return 1;
        while (temp != 0) {
            res = res * temp;
            temp--;
        }
        return res;
    }

    public static int samefunc(int num)
    {
        int res = 1;
        if(num == 0)
            return 0;
        for (int i = 2; i <= num; i++)
        {
            res = res * i;
        }
        return res;
    }

    public static int trailingZeros(int num)         //Naive -- data will over flow as num = 20 will have 19 digits which is overflow for integer
    {
        int res = 0;
        double fac = factorialOfNum(num);
        while (fac % 10 == 0)
        {
            fac = fac / 10;
            res++;
        }
        return res;
    }

    public static int OptiTrailingZeros(int num)        // Optimal as there will be trialing 0's for number of 5 and multiples of it of it checks (n/5 + n/25 + n/125..............n)
    {
        int res = 0,div=5;
        while (div < num)
        { 
            res= res + num/div;
            div *= 5;
        }
        return res;
    }

    public static int GCD(int a, int b)                 // naive approach as the time complexity is O(b(a,b))
    { 
        int res =0;
        if (a > b)
        { res = b; }
        else if(b<a)
            { res = a; }
        else 
            { res = a; }
        while(res >0)
        { if (a % res == 0 && b % res == 0)
            {
                break;
            }
            res--;
        }
        return res;
    }

    public static int GCDbyAlgo(int a,int b)          //  Euclidean Algorithm    gcd(a,b) = gcd(a-b,b) where b < a  => a = gx ,b = gy and GCD(x,y)=1 == (a - b = g(x - y))
    {
        while (a!=b)
        {
            if (a > b)
                a = a - b;
            else
                b = b - a;
        }
        return a;
    }

    public static int optiGCD(int a,int b)              // opti Eucliden Algorithm
    {
        if (b == 0)
            return 0;
        else
            return optiGCD(b, a % b);
    }

    public static int LCM(int a, int b)                 // naive approach where we take max and keep res++ till we find LCM
    { 
        int res = 0;
        if (a > b)
        { res = a; }
        else if (b < a)
        { res = b; }
        else
        { res = a; }

        while (true)
        {
            if (res % a == 0 && res % b == 0)
            {
                return res;
            }
            res++;
        }
    }               

    public static int optiLCM(int a, int b)             // opti using formula which says A*B = LCM(A,B)*GCD(A,B)  =>  LCM of two number = A*B / GCD(A,B)
    {
        return (a * b) / (GCD(a, b));
    }

    public static bool OpticheckPrime(int num)              //opt using formula x*y = num => x<=y => x*x <= num  we need to run loop from 0 to sqroot of n only
    {
        if(num == 1 || num == 2 || num ==3)
            { return true; }
        if (num % 2 == 0 || num % 3 == 0)
            return false;
        for (int i = 4; i * i <= num; i++)
        { 
            if(num%i==0)
                return false;
        }

        return true;
    }

    public static List<int> primefactor(int num)            //opti using the same approach as check for prime the only new thing is that we check how many times a single prime divides it 
    { 
        List<int> list = new List<int>();
        if (OpticheckPrime(num))
        {
            list.Add(num);
            return list;
        }
        for (int i = 2; i * i <= num; i++)
        {
            int x = i;
            while (OpticheckPrime(i))
            {
                if (num % x == 0)
                {
                    list.Add(i);
                    x = x * i;
                }
                else
                {
                    break;
                }
            }

        }
        return list;

    }

    public static List<int> alldivisor(int num)             // opti same approach as of the above as the divisors will be present in pairs 
    {
        List<int> list = new List<int>();
        list.Add(1);

        if (OpticheckPrime(num))
        {
            list.Add(num);
            return list;
        }

        for (int i = 2; i * i <= num; i++)
        {
            if (num % i == 0)
            {
                list.Add((int)i);
                if (i != num / i)
                    list.Add(num / i);
            }
        }

        return list;
    }

    public static List<int> ListofPrimeNumber(int num)
    {
        List<int> list = new();
        int i =2;
        while (i<=num) 
        {
            if (OpticheckPrime(i))
            {
                list.Add(i);
            }
            i++;
        }

        return list;
    }

    public static List<int> optiListofPrime(int num)        //opti approach using Sieve of Erathothenes
    {
        List<int> list = new();
        List<bool> isprime = Enumerable.Repeat(true, num+1).ToList();
        isprime[0] = false;
        isprime[1] = false;

        for (int i= 2;i<=num; i++)
        {
            if (isprime[i])
            {
                for (int j = i * i; j <= num; j+=i)
                {
                    isprime[j]=false;
                }
            }
        }
        for(int i=0;i<num+1;i++)
        {
            if (isprime[i])
            {
                list.Add(i);
            }
        }

        return list;
    }

    public static double computingpower(int a, int b)
    {
        double res = 2;
        res = Math.Pow(a, b);

        return res;
    }

    public static int Opticompuitingpower(int x, int y)    //opti approach using recurrsion
    {
        if(y==0)
            return 1;
        int temp = Opticompuitingpower(x, y / 2);
        temp = temp * temp;
        if(y%2==0)
            return temp;
        else
            return temp*x;
    }
    public static int iterativePower(int a)     // nhi aay smjh kuch bhi 
    {
        int res=0;
        return res;
    }

}   