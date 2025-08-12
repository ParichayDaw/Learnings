namespace Prac.PracQuestions;

public class BasicQuestionsgfg
{
    public static void AlternateSorting(List<int> arr)                   // alternate sorting 
    {
        arr.Sort();
        int low = 0;
        int size = arr.Count;
        int high = size - 1;
        int mid = high / 2;
        while (low < high)
        {
            Console.Write(arr[high] + " ");
            Console.Write(arr[low] + " ");
            high--;
            low++;
        }
        if (high % 2 == 0)
        {
            Console.WriteLine(arr[mid]);
        }
    }

    public static void AlterPrint(List<int> arr)                        // alter printing 
    {
        int size = arr.Count();
        for (int i = 0; i < size; i += 2)
        {
            Console.Write(arr.ElementAt(i) + " ");
        }
    }

    public static void ArraySearch(List<int> arr, int x)                 //searching list for specific element 
    {
        x = x - 1;
        Console.WriteLine(arr.ElementAt(x));
    }
    public static bool PalindromeArray(List<int> arr)                   // Plaindromw check in array
    {
        int low = 0;
        int size = arr.Count;
        int high = size - 1;
        while (low < high)
        {
            if (arr.ElementAt(low) == arr.ElementAt(high))
            {
                low++;
                high--;
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    public static void KthValSwitch(List<int> arr, int x)                // kth element switch 
    {
        x = x - 1;
        int size = arr.Count() - 1;
        int temp = arr[x];
        arr[x] = arr[size - x];
        arr[size - x] = temp;
        foreach (int i in arr)
        {
            Console.Write(i + " ");
        }
    }

    public static (int feet, int inches) heightOfMan(int x)              // height of man from cm to ft'inch
    {
        double totalInches = x / 2.54;
        int j = (int)totalInches / 12;
        int k = (int)totalInches % 12;
        return (j, k);
    }
}
