namespace _02_TaskReturnsValue
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Task<DateTime> task = Task.Run(() => DateTime.Now);

			// Get the task result
			Console.WriteLine(task.Result); // Bad as it blocks the main thread (make it idle) until the result is ready

			// Another way to get the task result
			Console.WriteLine(task.GetAwaiter().GetResult());

			Console.ReadKey();
		}
	}
}
