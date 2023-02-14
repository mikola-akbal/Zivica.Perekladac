using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Перекладач_Спрощеної_Живиці
{
	public static partial class Переклад
	{
		// Діакритичні знаки
		// 
		// Символи Unicode зі спеціальною поведінкою:
		// додаються до літери, після якої введені

		public const Char Бревіс = '\u0306';

		public const Char Макрон = '\u0304';

		public const Char Акут = '\u0301';

		public const Char Перегорнутий_Бревіс = '\u0311';

		public const Char Крапка = '\u0307';

		public const Char Дві_Крапки = '\u0308';

		public const Char Седиль = '\u0327'; // Тимчасово

		public const Char Гачек = '\u030C'; // Тимчасово
	}
}
