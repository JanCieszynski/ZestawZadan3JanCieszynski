using System;

namespace KalkulatorBmiApp
{
	/// <summary>
	/// Klasa reprezentująca osobę.
	/// </summary>
	public class Osoba
	{
		protected string imie;
		protected int wiek;
		/// <summary>
		/// Pobiera lub ustawia imię osoby.
		/// </summary>
		public string Imie
		{
			get { return imie; }
			set { imie = value; }
		}

		/// <summary>
		/// Pobiera lub ustawia wiek osoby.
		/// </summary>
		public int Wiek
		{
			get { return wiek; }
			set { wiek = value; }
		}

		/// <summary>
		/// Konstruktor 
		/// </summary>
		public Osoba()
		{
			imie = "Nieznany";
			wiek = 0;
		}

		/// <summary>
		/// Konstruktor 
		/// </summary>
		public Osoba(string imie, int wiek)
		{
			this.imie = imie;
			this.wiek = wiek;
		}

		/// <summary>
		/// Metoda do wyświetlania informacji.
		/// </summary>
		public virtual void WyswietlInformacje()
		{
			Console.WriteLine($"Osoba: {imie}, Wiek: {wiek} lat.");
		}
	}
}