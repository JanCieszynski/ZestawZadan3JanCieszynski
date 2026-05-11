namespace KalkulatorBmiApp
{
	/// <summary>
	/// Interfejs definiujący metody do obliczania i kategoryzacji BMI.
	/// </summary>
	public interface IKalkulatorBmi
	{
		/// <summary>
		/// Oblicza wartość wskaźnika BMI.
		/// </summary>
		/// <returns>Wartość BMI jako liczba zmiennoprzecinkowa.</returns>
		double ObliczBmi();

		/// <summary>
		/// Wpisuje BMI na podstawie obliczonego wskaźnika.
		/// </summary>
		/// <returns>Kategoria BMI z typu wyliczeniowego KategoriaBmi.</returns>
		KategoriaBmi PobierzKategorie();
	}
}