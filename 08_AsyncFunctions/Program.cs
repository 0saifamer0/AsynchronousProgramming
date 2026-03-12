namespace _08_AsyncFunctions
{
	internal class Program
	{
		static async Task Main(string[] args)
		{
			// 1) Old Approach
			//var task = Task.Run(() => ReadContent("https://www.youtube.com/c/Metigator"));
			//var awaiter = task.GetAwaiter();
			//awaiter.OnCompleted(() => Console.WriteLine(awaiter.GetResult()));

			// 2) New Approach
			var content = await ReadContentAsync("https://www.youtube.com/c/metigator");
			Console.WriteLine(content);

			Console.ReadKey();
		}

		// This is not an async method but contain async operation
		static Task<string> ReadContent(string url)
		{
			var client = new HttpClient();

			var task = client.GetStringAsync(url);

			return task;
		}

		// This is an async method and contain async operation
		static async Task<string> ReadContentAsync(string url)
		{
			var client = new HttpClient();

			var content = await client.GetStringAsync(url);

			return content;
		}
	}
}
