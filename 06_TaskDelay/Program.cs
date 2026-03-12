namespace _06_TaskDelay
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//DelayUsingTask(3000);

			//SleepUsingThread(3000);

			Console.ReadKey();
		}

		static void DelayUsingTask(int ms)
		{
			//Task.Delay() → Make the main thread not idle
			//Task.Delay(ms);
			//Console.WriteLine($"Completed after Task.Delay({ms})");

			//Wait for the task to complete
			Task.Delay(ms).GetAwaiter().OnCompleted(() =>
			{
				Console.WriteLine($"Completed after Task.Delay({ms})");
			});
		}

		static void SleepUsingThread(int ms)
		{
			//Thread.Sleep() → Make the main thread idle
			Thread.Sleep(ms);
			Console.WriteLine($"Completed after Thread.Sleep({ms})");
		}
	}
}
