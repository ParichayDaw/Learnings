namespace Prac.PracQuestions;

class arrayHackerRank
{

    public arrayHackerRank() {
        Console.WriteLine("Hacker rank questions :- ");
    }

    public static List<int> reverseArray(List<int> a)
    {
        a.Reverse();
        return a;
    }       // Array DS

    public static int hourglassSum(List<List<int>> arr)
    {
        int sum = 0;
        int result = int.MinValue;
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                sum = arr[i][j] + arr[i][j + 1] + arr[i][j + 2];
                sum += arr[i + 1][j + 1];
                sum += arr[i + 2][j] + arr[i + 2][j + 1] + arr[i + 2][j + 2];
                if (sum > result)
                {
                    result = sum;
                }
            }
        }
        return result;
    }       // Arreay 2D - DS (max hourglass sum)

    public static long arrayManipulationbadtime(int n, List<List<int>> queries)
    {
        List<int> resList = Enumerable.Repeat(0, n).ToList();
        int len = queries.Count();
        for (int i = 0; i < len; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (j >= queries[i][0] - 1 && j <= queries[i][1] - 1)
                {
                    Console.WriteLine($"j - {j} i - {i}");
                    resList[j] = resList[j] + queries[i][2];
                    Console.Write(resList[j] + " ");
                }
            }
            Console.WriteLine();
        }

        return resList.Max();
    }   // Array manipulation bad time

    public static long arrayManipulation(int n, List<List<int>> queries)
    {
        long sum = 0;
        long max = 0;
        List<int> resList = Enumerable.Repeat(0, n + 2).ToList();
        int len = queries.Count();
        for (int i = 0; i < len; i++)
        {
            int a = queries[i][0] - 1;
            int b = queries[i][1] - 1;
            int k = queries[i][2];

            resList[a] = resList[a] + k;
            resList[b + 1] = resList[b + 1] - k;

        }

        foreach (long val in resList)
        {
            sum = sum + val;
            if (max < sum)
            {
                max = sum;
            }
        }

        return max;
    }           // Array manipulation better approach using difference array trick

    public static void rotateit(List<int> a, int d, int n)
    {
        int low = d;
        int high = n;
        while (low < high)
        {
            int temp = a[low];
            a[low] = a[high];
            a[high] = temp;
            low++;
            high--;
        }
    }   // L rotation cont

    public static List<int> rotLeft(List<int> a, int d)
    {
        int n = a.Count();
        rotateit(a, 0, d - 1);
        rotateit(a, d, n - 1);
        rotateit(a, 0, n - 1);
        return a;
    }      // L rotation Main

    public static List<int> matchingStrings(List<string> stringList, List<string> queries)
    {
        List<int> res = new List<int>();
        for (int i = 0; i < queries.Count(); i++)
        {
            int count = 0;
            foreach (string match in stringList)
            {
                if (match == queries[i])
                {
                    count++;
                }
            }
            res.Add(count);
        }
        return res;
    }   //Spare Array

    // DYNAMIC ARRAY IS LEFT    


}
