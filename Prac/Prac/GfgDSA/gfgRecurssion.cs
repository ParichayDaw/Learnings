using System.Diagnostics.CodeAnalysis;

namespace Prac.GfgDSA;

public static class gfgRecurssion
{
    static gfgRecurssion()
    {
        Console.WriteLine("You are using recurrsion func :- ");
    }

    public static void Practice()
    { 
    }

    /// Applications of recursion can be found in or should be used in 
    /// Alog like :- Dyanamic Programming , BackTracking , Divide and Conquer (Binary search , quick Sort (tail recursive) and merge sort)
    /// Questions like :- Tower of hanoi , DFS based traversal (inorder(tail recursive),preorder(tail recursive),postorder)
    /// Requires More space and more time 

    public static int printNnumber(int n)
    {
        if (n == 0)
        {
            return n;
        }
        Console.WriteLine(n);
        printNnumber(n - 1);
        return 0;
    }

    public static int printNnumberResverse(int n)
    {
        if (n == 0) 
        {
            return n;
        }
        printNnumberResverse(n - 1);
        Console.WriteLine(n);
        return 0;
    }

    // Tail recusrsive :- when it does not have anything to do after recusrsive call which makes it faster like print N numbers function (No state is saved) also know as tail call elimination

    public static int convertToTailRecursive(int n, int k=1)        // made 1 to N as tail recursive
    {
        if (n == 0)
        {
            return n;
        }
        Console.WriteLine(k);
        convertToTailRecursive(n - 1,k+1);
        return 0;
    }

    public static int factorial(int n,int k=1)      // factorial made to tail recursive
    {
        if (n == 0)
        {
            return k;
        }

        return factorial(n-1,k*n);
    }

    public static int fibonacci(int n)
    {
        if (n == 0)
            return 0;
        if (n == 1)
            return 1;

        return fibonacci(n - 1) + fibonacci( n - 2 );
    }

    public static int sumofN(int n)
    {
        if (n == 0)
            return 0;
        return n+ sumofN(n-1);
    }

    public static bool palindrome(string s)     // part 1 here we only pass the string and the corresponding lenght is figured inside the func 
    {
        return palindrome(s, 0, s.Length - 1);
    }

    public static bool palindrome(string s, int start  , int end)   // part 2 here we check the start and end char and also right the bae condition
    {
        if (start >= end)
        {
            return true;
        }
        return (s[start] == s[end]) && palindrome(s, start+1, end-1);
    }

    public static int sumofdigits(int num, int k=0)
    { 
        if(num<=0)
            return 0;

        k = num % 10;

        return k + sumofdigits(num / 10);

    }

    public static int cutTheRope(int n, int a, int b, int c)        // cut the rope function 
    {
        if (n == 0)
            return 0;
        if (n < 0)
            return -1;
         int res = int.Max(int.Max(cutTheRope(n-a,a,b,c), cutTheRope(n - b, a, b, c)), cutTheRope(n - c, a, b, c));

        if (res == -1)
            return -1;

        return res + 1;
    }

    public static void generateSubsets(string s, string curr="",int i=0)            // write subsets using recurrsion
    {
        if(i==s.Length)
            { Console.WriteLine(curr); return; }

        generateSubsets(s, curr, i + 1);
        generateSubsets(s, curr + s[i],i+1);
    }

    public static void toweOfHanoi(int n, char a, char b, char c)      // A is source , B as auxilarry and C as destination
    {
        if (n == 1)
            { Console.WriteLine($"Move 1 from {a} to {c}"); return; }

        toweOfHanoi(n-1,a,c,b);
        Console.WriteLine($"Move {n} from {a} to {c}");
        toweOfHanoi(n-1,b,a,c);
        return;
    }

    public static int josephProblem(int n , int k)          // josephPromblem kill person on kth position and find the last one standing
    {

        if (n == 1)
            return 0;

        return (josephProblem(n - 1, k)+k)%n;
    }

    public static int subsetsum(int[] arr, int sum, int n)       // return how many pair equal to the sum
    {
        if (n == 0)
        {
            return (sum == 0) ? 1 : 0;
        }

        return subsetsum(arr,n-1,sum)+ subsetsum(arr, n - 1, sum-arr[n-1]);
    }

    public static void Permutation(string s, int i = 0)         // Main calling function 
    {
        char[] chars = s.ToCharArray();
        Permute(chars, i);
    }

    private static void Permute(char[] s, int i)
    {
        if (i == s.Length - 1)
        {
            Console.WriteLine(new string(s));
            return;
        }

        for (int j = i; j < s.Length; j++)
        {
            Swap(ref s[i], ref s[j]);         // Swap current index with j
            Permute(s, i + 1);                 // Recurse with next index
            Swap(ref s[i], ref s[j]);         // Backtrack (undo swap)
        }
    }

    private static void Swap(ref char a, ref char b)
    {
        if (a == b) return;
        char temp = a;
        a = b;
        b = temp;
    }


}