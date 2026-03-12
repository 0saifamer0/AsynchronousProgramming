namespace _09_CancellationToken
{
	internal class Program
	{
		static async Task Main()
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

			//await DoCheck01(cancellationTokenSource);
			//await DoCheck02(cancellationTokenSource);
			await DoCheck03(cancellationTokenSource);

			Console.ReadKey();
		}

		static async Task DoCheck01(CancellationTokenSource cancellationTokenSource)
		{
			Task.Run(() =>
			{
				var input = Console.ReadKey();
				if (input.Key == ConsoleKey.Q)
				{
					cancellationTokenSource.Cancel(); // Cancellation
					Console.WriteLine("Task has been cancelled !!!");
				}
			});

			while (!cancellationTokenSource.Token.IsCancellationRequested)
			{
				Console.Write("Checking...");
				await Task.Delay(4000);
				Console.Write($" Completed on{DateTime.Now}");
				Console.WriteLine();
			}

			Console.WriteLine("Check was Terminated");
			cancellationTokenSource.Dispose();
		}

		static async Task DoCheck02(CancellationTokenSource cancellationTokenSource)
		{
			Task.Run(() =>
			{
				var input = Console.ReadKey();
				if (input.Key == ConsoleKey.Q)
				{
					cancellationTokenSource.Cancel(); // Cancellation
					Console.WriteLine("Task has been cancelled !!!");
				}
			});

			while (true)
			{
				Console.Write("Checking...");
				await Task.Delay(4000, cancellationTokenSource.Token); // Cancellation
				Console.Write($" Completed on{DateTime.Now}");
				Console.WriteLine();
			}

			Console.WriteLine("Check was Terminated");
			cancellationTokenSource.Dispose();
		}

		static async Task DoCheck03(CancellationTokenSource cancellationTokenSource)
		{
			Task.Run(() =>
			{
				var input = Console.ReadKey();
				if (input.Key == ConsoleKey.Q)
				{
					cancellationTokenSource.Cancel(); // Cancellation
					Console.WriteLine("Task has been cancelled !!!");
				}
			});

			try
			{
				while (true)
				{
					cancellationTokenSource.Token.ThrowIfCancellationRequested(); // Throws an exception if this token has had cancellation requested
					Console.Write("Checking...");
					await Task.Delay(4000);
					Console.Write($" Completed on{DateTime.Now}");
					Console.WriteLine();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"The exception message is:{ex.Message}");
			}

			Console.WriteLine("Check was Terminated");
			cancellationTokenSource.Dispose();
		}
	}
}
