using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Живиця_Перекладач
{
	public partial class Головна_Форма
	{
		const int Відступ = 8;




		private void Встановити_Положення_Button_Закрити()
		{
			Button_Закрити.Left = (SplitContainer_Головний.Panel2.Width - Button_Закрити.Width) / 2;
		}




		private void Встановити_Положення_Та_Розмір_Елементів_TabPage_Текст()
		{
			// Положення CheckBox_Перекладати_Автоматично

			int Зліва = Відступ;

			int Зверху = TabPage_Текст.Height - CheckBox_Перекладати_Автоматично.Height - Відступ;

			var Положення = new Point(x: Зліва, y: Зверху);

			CheckBox_Перекладати_Автоматично.Location = Положення;




			// Положення Button_Поміняти_Напрямок_Перекладу

			Зліва = (TabPage_Текст.Width - Button_Поміняти_Напрямок_Перекладу.Width) / 2;

			Зверху = Відступ;

			Положення = new Point(x: Зліва, y: Зверху);

			Button_Поміняти_Напрямок_Перекладу.Location = Положення;




			// Положення Button_Вставити

			Зліва = Відступ - 1; // Щоб малювалося на одному рівні з текстовим полем

			Зверху = Button_Поміняти_Напрямок_Перекладу.Bottom + Відступ;

			Положення = new Point(x: Зліва, y: Зверху);

			Button_Вставити.Location = Положення;




			// Положення Button_Відкрити

			Зліва = Button_Вставити.Right + 2 * Відступ /* Зручніше попадати по кнопкам */ ;

			Зверху = Button_Вставити.Top;

			Положення = new Point(x: Зліва, y: Зверху);

			Button_Відкрити.Location = Положення;




			// Положення TextBox_Текст_Ліворуч

			Зліва = Відступ;

			Зверху = Button_Вставити.Bottom + Відступ;

			Положення = new Point(x: Зліва, y: Зверху);

			TextBox_Текст_Ліворуч.Location = Положення;




			// Розмір TextBox_Текст_Ліворуч, TextBox_Текст_Праворуч - однаковий

			int Ширина = (TabPage_Текст.Width - Button_Перекласти.Width - 4 * Відступ) / 2;

			int Висота = CheckBox_Перекладати_Автоматично.Top - TextBox_Текст_Ліворуч.Top - Відступ;

			var Розмір = new Size(width: Ширина, height: Висота);

			TextBox_Текст_Ліворуч.Size = Розмір;

			TextBox_Текст_Праворуч.Size = Розмір;




			// Положення Button_Перекласти

			Зліва = TextBox_Текст_Ліворуч.Right + Відступ;

			Зверху = TextBox_Текст_Ліворуч.Top + (TextBox_Текст_Ліворуч.Height - Button_Перекласти.Height) / 2;

			Положення = new Point(x: Зліва, y: Зверху);

			Button_Перекласти.Location = Положення;




			// Положення TextBox_Текст_Праворуч

			Зліва = Button_Перекласти.Right + Відступ;

			Зверху = TextBox_Текст_Ліворуч.Top;

			Положення = new Point(x: Зліва, y: Зверху);

			TextBox_Текст_Праворуч.Location = Положення;




			// Положення Button_Зберегти

			Зліва = TextBox_Текст_Праворуч.Right - Button_Зберегти.Width + 1; // Щоб малювалося на одному рівні з текстовим полем

			Зверху = Button_Вставити.Top;

			Положення = new Point(x: Зліва, y: Зверху);

			Button_Зберегти.Location = Положення;




			// Положення Button_Копіювати

			Зліва = Button_Зберегти.Left - 2 * Відступ /* Зручніше попадати по кнопкам */ - Button_Копіювати.Width;

			Зверху = Button_Вставити.Top;

			Положення = new Point(x: Зліва, y: Зверху);

			Button_Копіювати.Location = Положення;




			// Положення Label_Абетка_Ліворуч

			Зліва = TextBox_Текст_Ліворуч.Left + (TextBox_Текст_Ліворуч.Width - Label_Абетка_Ліворуч.Width) / 2;

			Зверху = Button_Поміняти_Напрямок_Перекладу.Top + (Button_Поміняти_Напрямок_Перекладу.Height - Label_Абетка_Ліворуч.Height) / 2;

			Положення = new Point(x: Зліва, y: Зверху);

			Label_Абетка_Ліворуч.Location = Положення;




			// Положення Label_Абетка_Праворуч

			Зліва = TextBox_Текст_Праворуч.Left + (TextBox_Текст_Праворуч.Width - Label_Абетка_Праворуч.Width) / 2;

			Зверху = Button_Поміняти_Напрямок_Перекладу.Top + (Button_Поміняти_Напрямок_Перекладу.Height - Label_Абетка_Праворуч.Height) / 2;

			Положення = new Point(x: Зліва, y: Зверху);

			Label_Абетка_Праворуч.Location = Положення;
		}
	}
}
