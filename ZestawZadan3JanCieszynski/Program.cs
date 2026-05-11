using System;
using System.Collections.Generic;

namespace KalkulatorBmiApp
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("--- System Kalkulatora BMI ---");
			List<Pacjent> pacjenci = new List<Pacjent>();
			pacjenci.Add(new Pacjent("Jan", 20, 75.3, 1.80));
			pacjenci.Add(new Pacjent("Anna", 23, 55.5, 1.67));
			pacjenci.Add(new Pacjent("Tomasz", 41, 105.7, 1.75));
			foreach (var pacjent in pacjenci)
			{
				pacjent.WyswietlInformacje();
			}
			Console.ReadLine();
		}
	}
}
