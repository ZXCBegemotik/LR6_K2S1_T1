using System;
using System.IO;

namespace LR6_K2S1_T1
{
	class Program
	{
		static void Main(string[] args)
		{
			StreamWriter noFileWriter = null;
			StreamWriter badDataWriter = null;
			StreamWriter overflowWriter = null;

			try
			{
				noFileWriter = new StreamWriter("no_file.txt", false);
				badDataWriter = new StreamWriter("bad_data.txt", false);
				overflowWriter = new StreamWriter("overflow.txt", false);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"нізя створити або оновити один з файлів ({ex.Message}).");
				noFileWriter?.Dispose();
				badDataWriter?.Dispose();
				overflowWriter?.Dispose();
				return;
			}
			long sum = 0;
			int count = 0;
			try
			{
				for (int i = 10; i <= 29; i++)
				{
					string fileName = $"{i}.txt";

					try
					{
						using (StreamReader sr = new StreamReader(fileName))
						{
							string line1 = sr.ReadLine();
							string line2 = sr.ReadLine();

							//ArgumentNullException  якщо null
							//FormatException якщо там кал
							//OverflowException якщо не поміщається в int
							int a = int.Parse(line1);
							int b = int.Parse(line2);

							//checked робит OverflowException якщо добуток виходить за межі int
							int product = checked(a * b);//про простому множені пише діч

							sum += product;
							count++;
						}
					}
					catch (FileNotFoundException)
					{
						noFileWriter.WriteLine(fileName);
					}
					catch (DirectoryNotFoundException)
					{
						noFileWriter.WriteLine(fileName);
					}
					catch (FormatException)
					{
						badDataWriter.WriteLine(fileName);
					}
					catch (ArgumentNullException)
					{
						badDataWriter.WriteLine(fileName);
					}
					catch (OverflowException)
					{
						overflowWriter.WriteLine(fileName);
					}
				}
			}
			finally
			{
				noFileWriter.Dispose(); //.Dispose-спаси і сохрани
				badDataWriter.Dispose();
				overflowWriter.Dispose();
			}
			//середнє арифметичне
			//count == 0 або завалений checked дасть DivideByZeroException
			try
			{
				int checkNotZero = 1 / count;
				double average = (double)sum / count;
				Console.WriteLine($"Середнє арифметичне: {average}");
			}
			catch (DivideByZeroException)
			{
				Console.WriteLine("ділення на нуль");
			}
		}
	}
}