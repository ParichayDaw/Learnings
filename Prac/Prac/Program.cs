using Prac.GfgDSA;
namespace Prac;

public class Program
{
    public static void Main(string[] args)
    {

        // ------------------ Members initialized ---------------------

        List<int> newList = new List<int>();
        //newList.Add(1);
        //newList.Add(2);
        //newList.Add(3);
        //newList.Add(4);
        //newList.Add(5);
        //newList.Add(6);
        //newList.Add(7);
        //newList.Add(-2);
        //newList.Add(8);
        //newList.Add(2);
        //newList.Add(5);

        // ------------------ Methods called ---------------------

        //Member mem = new Member();
        //mem.print();                                                                  // non static func are called like this 
        //Member.print();                                                               // function should be static to call this func like this
        //BasicQuestions.AlternateSorting(newList);                                     // alternate sorting
        //BasicQuestions.AlterPrint(newList);                                           // Alternate printing
        //BasicQuestions.ArraySearch(newList, 3);                                       // search array with some para
        //if (BasicQuestions.PalindromeArray(newList))                                  // palindrome check in array
        //{
        //    Console.Write("Hai");
        //}
        //else { Console.Write("nhi Hai"); }
        //Console.WriteLine(newList.Sum(x => x));                                       // in built function for sum
        //BasicQuestions.KthValSwitch(newList, 3);                                      // Kth value swith from begin and end 
        //var (feet, inches) = BasicQuestions.heightOfMan(184);                         // height of a man 
        //Console.WriteLine($"Height: {feet} ft {inches} in");
        //AsyncAwait.Method1();                                                         // async method
        //AsyncAwait.Method2();                                                         // async method with timeout                  
        //AsyncAwait.Method3();                                                         // async method with cancellation token
        //Text t1 = new format();
        //ConstructorInjection obj = new ConstructorInjection(t1);                      // Dependency injection using Constructor 
        //obj.print();
        //PropertyInjection elw = new PropertyInjection();                              // Dependency injection using Property
        //simple at = new simple();
        //at.notify(elw, "Property Injection Implemented");

        //bool validateAge;
        //Console.Write("enter age - ");
        //int age = int.Parse(Console.ReadLine());
        ////validateAge = (age >= 18) && (age <= 65);

        ////Console.WriteLine($" you Valid Age Flag is - {validateAge}");

        //switch (age)
        //{
        //    default:
        //        Console.WriteLine("works");
        //        break;
        //    case < 18:
        //        Console.WriteLine("no");
        //        break;
        //}

        //List<long> list = new List<long>    
        //{
        //    969008233,
        //    969008233,
        //    969909889,
        //    969909882,
        //    969023335,
        //    969038644,
        //    678776149,
        //    678776157,
        //    969253699,
        //    678776149,
        //    678776165,
        //    678776173,
        //    678776149,
        //    678776149,
        //    678776157,
        //    678776165,
        //    678776173,
        //    658150500,
        //};
        //var result = list.Distinct().ToList().OrderDescending();

        //int total = newList.Count();
        //double zero = 0;
        //double neg = 0;
        //double pos = 0;
        //foreach (double val in newList)
        //{
        //    if (val == 0)
        //    {
        //        zero = zero + 1;
        //    }
        //    else if (val > 0)
        //    {
        //        pos = pos + 1;
        //    }
        //    else
        //    {
        //        neg = neg + 1;
        //    }
        //}

        //zero = zero / total;
        //pos = pos / total;
        //neg = neg / total;
        //Console.WriteLine(pos.ToString("0.000000"));
        //Console.WriteLine(neg.ToString("0.000000"));
        //Console.WriteLine(zero.ToString("0.000000"));

        //string s = "07:05:45PM";
        //DateTime dt = DateTime.ParseExact(s,"hh:mm:sstt",CultureInfo.InvariantCulture);
        //Console.WriteLine(dt.ToString("hh:mm:ss"));
        //int sum = 0;
        //for (int i = 0; i < newList.Count; i++)
        //{
        //    for (int j = i+1; j < newList.Count; j++) 
        //    {
        //        if ((newList[i] + newList[j])!=0)
        //        {
        //            sum = sum + (newList[i] * newList[j]);
        //        }
        //        Console.WriteLine(sum);
        //    }
        //}
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////



        //var res = gfgMath.Opticompuitingpower(3, 5);

        //var res = 
        int[] arr = { 1, 2, 3, 4, 5 };
        

        Console.WriteLine(gfgArray.maxSumSubArray());


        //foreach (var item in res)
        //{
        //    Console.WriteLine(item);
        //}


    } 
}

