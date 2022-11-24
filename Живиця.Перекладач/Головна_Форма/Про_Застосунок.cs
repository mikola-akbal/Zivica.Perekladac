using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Живиця.Перекладач
{
	public partial class Головна_Форма
	{
		private void Відобразити_Текст_Про_Застосунок()
		{
			var Версія = typeof(Програма).Assembly.GetName().Version;

			var Будівельник_Строки = new StringBuilder();

			Будівельник_Строки.Append($"Перекладач Живиці {Версія.Major}.{Версія.Minor}.{Версія.Revision}\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Використовує тимчасові замінники нових діакритичних знаків:\r\n");
			Будівельник_Строки.Append($"1) Замість прямої риски знизу - седиль;\r\n");
			Будівельник_Строки.Append($"2) Замість кута зверху - гачек.\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Ви можете вільно використовувати та розповсюджувати цей застосунок.\r\n");

			Будівельник_Строки.Append($"\r\n");

			TextBox_Про_Застосунок.Text = Будівельник_Строки.ToString();
		}
	}
}
