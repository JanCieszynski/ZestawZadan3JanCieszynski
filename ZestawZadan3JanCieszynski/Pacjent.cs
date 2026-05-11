using System;

namespace KalkulatorBmiApp
{
	/// <summary>
	/// Dziedziczy po Osoba i implementuje IKalkulatorBmi.
	/// </summary>
	public class Pacjent : Osoba, IKalkulatorBmi
	{
		private double waga;
		private double wzrost;
		public double Waga
		{
			get { return waga; }
			set { waga = value > 0 ? value : 1; }
		}
		public double Wzrost
		{
			get { return wzrost; }
			set { wzrost = value > 0 ? value : 1; }
		}

		/// <summary>
		/// Konstruktor przeciążony dla klasy Pacjent.
		/// </summary>
		public Pacjent(string imie, int wiek, double waga, double wzrost) : base(imie, wiek)
		{
			Waga = waga;
			Wzrost = wzrost;
		}
		public double ObliczBmi()
		{
			return Waga / (Wzrost * Wzrost);
		}
		public KategoriaBmi PobierzKategorie()
		{
			double bmi = ObliczBmi();
			if (bmi < 18.5) return KategoriaBmi.Niedowaga;
			if (bmi < 24.9) return KategoriaBmi.Norma;
			if (bmi < 29.9) return KategoriaBmi.Nadwaga;
			return KategoriaBmi.Otylosc;
		}
		public override void WyswietlInformacje()
		{
			double bmi = ObliczBmi();
			KategoriaBmi kategoria = PobierzKategorie();
			Console.WriteLine($"Pacjent: {Imie}, Wiek: {Wiek}, Waga: {Waga}kg, Wzrost: {Wzrost}m");
			Console.WriteLine($"BMI: {Math.Round(bmi, 2)} -> Kategoria: {kategoria}");
		}
	}
}