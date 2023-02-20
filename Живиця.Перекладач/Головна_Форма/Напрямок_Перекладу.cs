using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Живиця_Перекладач
{
	public partial class Головна_Форма
	{
		/// <summary>
		/// Напрямок перекладу - абетка, що ліворуч
		/// </summary>
		private Абетка Абетка_Ліворуч = Абетка.Кирилиця;




		private void Поміняти_Напрямок_Перекладу()
		{
			if (Абетка_Ліворуч == Абетка.Кирилиця)
			{
				Абетка_Ліворуч = Абетка.Живиця;
			}
			else if (Абетка_Ліворуч == Абетка.Живиця)
			{
				Абетка_Ліворуч = Абетка.Кирилиця;
			}
			else
			{
				throw new Exception($"Абетка може бути тільки Кирилицею або Живицею - виконання не має доходити до цієї точки");
			}




			Відобразити_Напрямок_Перекладу();




			string Текст_Праворуч = TextBox_Текст_Праворуч.Text;

			TextBox_Текст_Праворуч.Text = null;

			TextBox_Текст_Ліворуч.Text = Текст_Праворуч;
		}




		// Кольори з малюнків і буклету

		private const string Текст_Кирилиця = "Кирилиця";

		private static readonly Color Колір_Кирилиця = Color.FromArgb(red: 0, green: 127, blue: 14); // Зелений з палітри Paint.NET




		private const string Текст_Живиця = "Z̈ȋvȋcă";

		private static readonly Color Колір_Живиця = Color.FromArgb(red: 0, green: 38, blue: 255); // Блакитний з палітри Paint.NET




		private void Відобразити_Напрямок_Перекладу()
		{
			if (Абетка_Ліворуч == Абетка.Кирилиця)
			{
				Label_Абетка_Ліворуч.Text = Текст_Кирилиця;

				Label_Абетка_Ліворуч.ForeColor = Колір_Кирилиця;




				Label_Абетка_Праворуч.Text = Текст_Живиця;

				Label_Абетка_Праворуч.ForeColor = Колір_Живиця;
			}
			else if (Абетка_Ліворуч == Абетка.Живиця)
			{
				Label_Абетка_Ліворуч.Text = Текст_Живиця;

				Label_Абетка_Ліворуч.ForeColor = Колір_Живиця;




				Label_Абетка_Праворуч.Text = Текст_Кирилиця;

				Label_Абетка_Праворуч.ForeColor = Колір_Кирилиця;
			}
			else
			{
				throw new Exception($"Абетка може бути тільки Кирилицею або Живицею - виконання не має доходити до цієї точки");
			}
		}
	}
}
