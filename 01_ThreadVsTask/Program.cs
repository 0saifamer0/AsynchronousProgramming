namespace _01_ThreadVsTask
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Thread
			var t = new Thread(() => Display("Saif using Thread"));
			t.Start();
			t.Join();

			// Task
			Task.Run(() => Display("Saif using Task")).Wait();

			Console.ReadKey();
		}

		static void Display(string message)
		{
			ShowThreadInfo(Thread.CurrentThread);
			Console.WriteLine(message);
		}

		static void ShowThreadInfo(Thread th)
		{
			Console.WriteLine($"TID:{th.ManagedThreadId}, Pooled:{th.IsThreadPoolThread}, Background:{th.IsBackground}");
		}
	}
}
