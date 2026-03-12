namespace _05_TaskContinuation
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Task<int> task = Task.Run(() => CountPrimeNumberInARange(2, 3_000_000));

			// 1) Using task.Result
			//Console.WriteLine(task.Result); // Bad as it blocks the main thread (make it idle) until the result is ready
			//Console.WriteLine("Saif");


			// 2) Using awaiter.OnCompleted
			//var awaiter = task.GetAwaiter();
			//awaiter.OnCompleted(() =>
			//{
			//	Console.WriteLine(awaiter.GetResult()); // Block the main thread but task is completed
			//});
			//Console.WriteLine("Saif");


			// 3) Using task.ContinueWith
			task.ContinueWith(x => Console.WriteLine(x.Result)); // Block the main thread but task is completed
			Console.WriteLine("Saif");

			Console.ReadKey();
		}

		static int CountPrimeNumberInARange(int lowerBound, int upperBound)
		{
			var count = 0;
			for (int i = lowerBound; i < upperBound; i++)
			{
				var j = 2;
				var isPrime = true;
				while (j <= (int)Math.Sqrt(i))
				{
					if (i % j == 0)
					{
						isPrime = false;
						break;
					}
					++j;
				}

				if (isPrime)
					++count;
			}
			return count;
		}
	}
}
