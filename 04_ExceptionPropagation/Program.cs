namespace _04_ExceptionPropagation
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// 1) Using Thread - Unhandled exception
			//try
			//{
			//	var t = new Thread(ThrowException);
			//	t.Start();
			//	t.Join();
			//}
			//catch
			//{
			//	Console.WriteLine("Exception is thrown!!");
			//}

			// 2) Using Thread - Handle the exception inside the method itself
			//var t = new Thread(ThrowExceptionWithTryCatchBlock);
			//t.Start();
			//t.Join();

			// 3) Using Task - Propagate the exception to the main thread
			try
			{
				Task.Run(ThrowException).Wait();
			}
			catch
			{
				Console.WriteLine("Exception is thrown!!");
			}

			Console.ReadKey();
		}

		static void ThrowException()
		{
			throw new NullReferenceException();
		}

		static void ThrowExceptionWithTryCatchBlock()
		{
			try
			{
				throw new NullReferenceException();
			}
			catch
			{
				Console.WriteLine("Exception is thrown!!");
			}
		}
	}
}
