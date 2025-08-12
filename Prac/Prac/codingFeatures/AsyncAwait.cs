using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prac.codingFeatures
{
   public class AsyncAwait
    {
        int count = 0;
        public static async Task Method1()                                     // simple async await code 
        {
            await Task.Run(() => {
               // for (int i = 0; i < 1; i++) {
                    Console.WriteLine("From Method 1 ");
                    //Task.Delay(100).Wait();
                //}
            });
        }

        public static async Task Method2()                                     // Cancellation token to stop a func
        {
            await Task.Run(() =>
            {
                CancellationTokenSource cts = new CancellationTokenSource();   
                cts.Cancel();
                try
                {
                    for (int i = 0; i < 36; i++)
                    {
                        Console.WriteLine("From Method 2 " + i);
                        Task.Delay(100).Wait(cts.Token);
                    }
                }
                catch (Exception ex) 
                {
                    Console.WriteLine($"Exception: {ex}");
                }
            });
        }

        public static async Task Method3()                                     // int32 type function cancels after this much time
        {
            await Task.Run(() =>
            {
                   
                CancellationTokenSource cts = new CancellationTokenSource();   
                cts.Cancel();
                try
                { 
                    int t = 50;
                    for (int i = 0; i < 36; i++)
                    {
                        Task.Delay(t).Wait();
                        Console.WriteLine("From Method 3 " + i);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex}");
                }
            });
        }
    }
}
