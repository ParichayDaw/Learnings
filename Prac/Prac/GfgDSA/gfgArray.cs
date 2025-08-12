namespace Prac.GfgDSA;

static class gfgArray
{
    static int[] arrUnsorted = { 20, 5, 7, 25 ,68,34,12,463,68};
    static int[] arrSorted = { 5, 5, 12, 20, 20, 20, 68, 68, 463 };
    static int[] arr = {-6,-2,-8};
    static int[] arrdupli = { 10, 20, 20, 30, 40, 40, 50 };
    static int[] arrZero = { 0, 1, 2, 3, 0, 4, 0, 5 };

    static gfgArray()
    {
        Console.WriteLine("You are using Array functions :-");
    }

    public static int searchElementInUnsorted(int x)
    {

        for (int i = 0; i < arrUnsorted.Length; i++)
        {
            if (arrUnsorted[i] == x)
                return i;
        }

        return -1;
    }

    public static int searchElementInSorted(int x)
    {
        int low = 0;
        int high = arrSorted.Length - 1;
        while (low <= high) {
            int mid = (low + high) / 2;
            if (arrSorted[mid] < x)
                low = mid + 1; 
            if(arrSorted[mid] > x)
                high = mid - 1;
            if (arrSorted[mid] == x)
                return mid;
        }
        return -1;
    }

    public static void insertAtPos(int pos, int val)
    {
        for (int i = pos - 1; i < arr.Length; i++)
        {
            int temp = val;
            val = arr[i];
            arr[i] = temp;
            if (arr[i+1]== null)
            { return; }
        }

        foreach (int i in arr)
        {
            Console.WriteLine(i);
        }
    }

    public static void deinteAtPos(int pos)
    {
        for (int i = pos - 1; i < arr.Length-1; i++)
        {
            arr[i] = arr[i + 1];
            arr[i + 1] = 0;
        }
        foreach (int i in arr)
        {
            Console.WriteLine(i);
        }
    }

    public static int largetElement()
    {
        int max = 0;
        for (int i = 0; i < arrUnsorted.Length; i++)
        {
            if (max < arrUnsorted[i])
                max = arrUnsorted[i];
        }

        return max;
    }

    public static int secondLargestElement()
    {
        int max = 0;
        int secondlargest = 0;
        for (int i = 0; i < arrUnsorted.Length; i++)
        {
            if (max < arrUnsorted[i])
            {
                secondlargest = max;
                max = arrUnsorted[i];
            }
            else if (arrUnsorted[i] > secondlargest && arrUnsorted[i] != max)
            {
                secondlargest = arrUnsorted[i];
            }
        }
        return secondlargest;
    }

    public static bool ifSorted()
    {
        for (int i = 0; i < arrSorted.Length-1; i++)
        {
            if (arrSorted[i] > arrSorted[i + 1])
            {
                return false;
            }
        }
        return true;
    }

    public static void ReverseArray()
    {
        int low = 0;
        int high = arrSorted.Length-1;
        while (low < high) 
        {
            int temp = arrSorted[low];
            arrSorted[low] = arrSorted[high];
            arrSorted[high] = temp;
            low++;
            high--;
        }
        foreach (int i in arrSorted)
        {
            Console.WriteLine(i);
        }
    }

    public static void removeDuplicates()
    {
        for (int i = 1; i < arrdupli.Length-1; i++)
        {
            if (arrdupli[i] == 0)
            {
                arrdupli[i] = arrdupli[i + 1];
            }
            if (arrdupli[i] == arrdupli[i + 1]) 
            {
                arrdupli[i + 1] = 0;
            }
            if (arrdupli[i] == arrdupli[i - 1])
            {
                arrdupli[i] = 0;
            }
        }
        foreach (int i in arrdupli)
        {
            Console.WriteLine(i);
        }
    }

    public static void removeDuplicates2()
    {
        int size = arrdupli.Length;
        int[] temp =  new int[size];
        int j = 0;
        for (int i = 0; i < size - 1; i++)
        {
            if (arrdupli[i] != arrdupli[i + 1])
            {
                temp[j] = arrdupli[i];
                j++;
            }
        }
        if (arrdupli[size-1] != temp[j - 1])
        {
            temp[j]= arrdupli[size-1];
        }

        foreach (int i in temp)
        {
            if (i == 0)
                break;
            Console.WriteLine(i);
        }
    }

    public static void optiDuplicateArray()
    { 
        int res = 1;
        for (int i = 1; i < arrdupli.Length; i++)
        {
            if (arrdupli[i] != arrdupli[i-1])
            {
                arrdupli[res] = arrdupli[i];
                res++;
            }
        }
        foreach (int i in arrdupli)
        {
            if (i == 0)
                break;
            Console.WriteLine(i);
        }

    }

    public static void moveZeroToEnd()
    {
        int temp = 0;
        for (int i = 0; i < arrZero.Length; i++)
        {
            if (arrZero[i] != 0)
            {
                arrZero[temp] = arrZero[i];
                temp++;
            }
        }
        for (int i = temp; i < arrZero.Length; i++)
        {
            arrZero[i] = 0;
        }
        foreach (int i in arrZero)
        {
            Console.WriteLine(i);
        }
    }

    public static void rotatebyone()
    {
        int size = arr.Length;
        int temp = arr[0];

        for (int i = 0; i < size-1; i++)
        {
            arr[i]=arr[i+1];
        }
        arr[size-1] = temp;
        foreach (int i in arr)
        {
            Console.WriteLine(i);
        }
    }

    public static void ReverseArray(int start, int end, int[] arrary)
    {
        int low = start;
        int high = end-1;
        while (low < high)
        {
            int temp = arrary[low];
            arrary[low] = arrary[high];
            arrary[high] = temp;
            low++;
            high--;
        }
    }

    public static void rotatebyD(int n, int[] inarr) 
    {
        int size = inarr.Length;
        ReverseArray(0, n, inarr);
        ReverseArray(n,size, inarr);
        ReverseArray(0, size, inarr);

        foreach (int i in inarr)
        {
            Console.WriteLine(i);
        }
    }

    public static void leadersInArray()
    {
        int temp = int.MinValue;
        for(int i= arrUnsorted.Length - 1; i >= 0;i--)
        {
            if (arrUnsorted[i] > temp)
            {
                Console.WriteLine(arrUnsorted[i]);
                temp = arrUnsorted[i];  
            }
        }
    }

    public static void MazimunDifference()
    { 
        int min = int.MaxValue;
        int max = int.MinValue;
        for (int i = 0; i < arr.Length; i++)
        { 
            if(min > arr[i])
                min = arr[i];
            if(max < arr[i])
                max = arr[i];
        }
        Console.WriteLine(max-min);
    }

    public static void maxDiffByIndex()
    {
        int res = arr[1] - arr[0];
        int min = arr[0];

        for(int i =0;i < arr.Length;i++)
        {
            res = Math.Max(res, arr[i]-min);
            min = Math.Min(min, arr[i]);
        }
         Console.WriteLine(res);
    }

    public static void frequencyInSortedArray()
    {
        int count = 0;
        for (int i = 0;i < arrSorted.Length-1;i++)
        {
            if (arrSorted[i] != arrSorted[i+1])
            {
                Console.WriteLine(" " + arrSorted[i] + " " + ++count);
                count = 0;
            }
            else
                count++;
        }
        Console.WriteLine(arrSorted[arrSorted.Length - 1] + " " + ++count);
    }

    public static int stockBuyAndSell()         // valley peak approach 
    {
        int profit = 0;
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > arr[i - 1])
            {
                profit = profit + (arr[i] - arr[i - 1]);
            }
        }
        return profit;
    }

    public static int TrappingWater()
    {
        int n = arr.Length;
        if (n == 0) return 0;

        int res = 0;
        int[] lMax = new int[n];
        int[] rMax = new int[n];

        // Fill lMax array
        lMax[0] = arr[0];
        for (int i = 1; i < n; i++)
            lMax[i] = Math.Max(arr[i], lMax[i - 1]);

        // Fill rMax array
        rMax[n - 1] = arr[n - 1];
        for (int i = n - 2; i >= 0; i--)
            rMax[i] = Math.Max(arr[i], rMax[i + 1]);

        // Calculate trapped water
        for (int i = 1; i < n - 1; i++)
            res += Math.Min(lMax[i], rMax[i]) - arr[i];

        return res;
    }

    public static int consecutive1s()
    {
        int[] binary = { 0, 0,1,0,1,1 };
        int max = 0;
        int count = 0;
        for (int i = 0; i < binary.Length; i++)
        {
            if (binary[i] == 1)
                count++;
            else
            {
                max = Math.Max(max, count);
                count = 0;
            }
            max = Math.Max(max, count);
        }
        return max;
    }

    public static int maxSumSubArray()
    {
        int res = int.MinValue;
        int sum=0;
        for(int i =0;i<arr.Length;i++)
        {
            sum += arr[i];
            res = Math.Max(sum,res);
            if (sum < 0)
            {
                sum = 0;
            }

        }
        return res;
    }

    public static int maxOddEvenSubArray()
    {
        return 0;
    }

}
