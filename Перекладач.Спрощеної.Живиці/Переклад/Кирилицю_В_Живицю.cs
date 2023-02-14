using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Перекладач_Спрощеної_Живиці
{
	public static partial class Переклад
	{
		/// <summary>
		/// Перекладає кирилицю в Живицю
		/// </summary>
		public static string Кирилицю_В_Живицю(string Текст_Кирилицею)
		{
			var Будівельник_Строки = new StringBuilder(capacity: Текст_Кирилицею.Length * 110 / 100);




			foreach (Char Символ in Текст_Кирилицею)
			{
				string Переклад;




				switch (Символ)
				{
					case 'А': { Переклад = "A"; break; }
					case 'а': { Переклад = "a"; break; }

					case 'Б': { Переклад = "B"; break; }
					case 'б': { Переклад = "b"; break; }

					case 'В': { Переклад = "V"; break; }
					case 'в': { Переклад = "v"; break; }

					case 'Г': { Переклад = "G"; break; }
					case 'г': { Переклад = "g"; break; }

					case 'Ґ': { Переклад = $"G{Гачек}"; break; } // Тимчасово
					case 'ґ': { Переклад = $"g{Гачек}"; break; } // Тимчасово

					case 'Д': { Переклад = "D"; break; }
					case 'д': { Переклад = "d"; break; }

					case 'Е': { Переклад = $"E{Акут}"; break; }
					case 'е': { Переклад = $"e{Акут}"; break; }

					case 'Є': { Переклад = "E"; break; }
					case 'є': { Переклад = "e"; break; }

					case 'Ж': { Переклад = $"Z{Дві_Крапки}"; break; }
					case 'ж': { Переклад = $"z{Дві_Крапки}"; break; }

					case 'З': { Переклад = "Z"; break; }
					case 'з': { Переклад = "z"; break; }

					case 'И': { Переклад = $"I{Перегорнутий_Бревіс}"; break; }
					case 'и': { Переклад = $"i{Перегорнутий_Бревіс}"; break; }

					case 'І': { Переклад = "I"; break; }
					case 'і': { Переклад = "i"; break; }

					case 'Ї': { Переклад = $"I{Бревіс}"; break; }
					case 'ї': { Переклад = $"i{Бревіс}"; break; }

					case 'Й': { Переклад = "Y"; break; }
					case 'й': { Переклад = "y"; break; }

					case 'К': { Переклад = "K"; break; }
					case 'к': { Переклад = "k"; break; }

					case 'Л': { Переклад = "L"; break; }
					case 'л': { Переклад = "l"; break; }

					case 'М': { Переклад = "M"; break; }
					case 'м': { Переклад = "m"; break; }

					case 'Н': { Переклад = "N"; break; }
					case 'н': { Переклад = "n"; break; }

					case 'О': { Переклад = "O"; break; }
					case 'о': { Переклад = "o"; break; }

					case 'П': { Переклад = "P"; break; }
					case 'п': { Переклад = "p"; break; }

					case 'Р': { Переклад = "R"; break; }
					case 'р': { Переклад = "r"; break; }

					case 'С': { Переклад = "S"; break; }
					case 'с': { Переклад = "s"; break; }

					case 'Т': { Переклад = "T"; break; }
					case 'т': { Переклад = "t"; break; }

					case 'У': { Переклад = "U"; break; }
					case 'у': { Переклад = "u"; break; }

					case 'Ф': { Переклад = "F"; break; }
					case 'ф': { Переклад = "f"; break; }

					case 'Х': { Переклад = "H"; break; }
					case 'х': { Переклад = "h"; break; }

					case 'Ц': { Переклад = "C"; break; }
					case 'ц': { Переклад = "c"; break; }

					case 'Ч': { Переклад = $"C{Седиль}"; break; } // Тимчасово
					case 'ч': { Переклад = $"c{Седиль}"; break; } // Тимчасово

					case 'Ш': { Переклад = $"S{Крапка}"; break; }
					case 'ш': { Переклад = $"s{Крапка}"; break; }

					case 'Щ': { Переклад = $"S{Дві_Крапки}"; break; }
					case 'щ': { Переклад = $"s{Дві_Крапки}"; break; }

					case 'Ь': { Переклад = $"{Бревіс}"; break; }
					case 'ь': { Переклад = $"{Бревіс}"; break; }

					case 'Ю': { Переклад = $"U{Бревіс}"; break; }
					case 'ю': { Переклад = $"u{Бревіс}"; break; }

					case 'Я': { Переклад = $"A{Бревіс}"; break; }
					case 'я': { Переклад = $"a{Бревіс}"; break; }

					case '’': { Переклад = $"{Макрон}"; break; }
					case '\'': { Переклад = $"{Макрон}"; break; }

					default: { Переклад = Символ.ToString(); break; }
				}




				Будівельник_Строки.Append(Переклад);
			}




			return Будівельник_Строки.ToString();
		}
	}
}
