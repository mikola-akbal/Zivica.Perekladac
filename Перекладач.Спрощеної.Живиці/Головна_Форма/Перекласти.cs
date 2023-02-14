using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Перекладач_Спрощеної_Живиці
{
	public partial class Головна_Форма
	{
		private void Перекласти()
		{
			string Текст = TextBox_Текст_Ліворуч.Text;




			string Результат;

			if (Абетка_Ліворуч == Абетка.Кирилиця)
			{
				Результат = Переклад.Кирилицю_В_Живицю(Текст_Кирилицею: Текст);
			}
			else if (Абетка_Ліворуч == Абетка.Живиця)
			{
				Результат = Переклад.Живицю_В_Кирилицю(Текст_Живицею: Текст);
			}
			else
			{
				throw new Exception($"Абетка може бути тільки Кирилицею або Живицею - виконання не має доходити до цієї точки");
			}



			TextBox_Текст_Праворуч.Text = Результат;
		}
	}
}
