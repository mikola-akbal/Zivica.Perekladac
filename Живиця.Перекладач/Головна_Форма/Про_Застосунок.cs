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
		private void Відобразити_Текст_Про_Застосунок()
		{
			var Версія = typeof(Програма).Assembly.GetName().Version;

			var Будівельник_Строки = new StringBuilder();

			Будівельник_Строки.Append($"Живиця.Перекладач {Версія.Major}.{Версія.Revision}\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Ви можете вільно використовувати та розповсюджувати цей застосунок.\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Не використовує трансформацію \"ЙО, ЬО\" -> \"O{Переклад.Бревіс}\".\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Не використовує трансформацію \"КС\" -> \"X\".\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"-------------------------------------------------\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Зв'язок з автором:\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"Мікола Акбаль - Mikola Akbal̆\r\n");

			Будівельник_Строки.Append($"\r\n");

			Будівельник_Строки.Append($"E-mail: mikola.akbal@gmail.com\r\n");

			Будівельник_Строки.Append($"Facebook: fb.com/acbaile\r\n");

			Будівельник_Строки.Append($"Телефон: Запитайте по електронній пошті ;)\r\n");

			Будівельник_Строки.Append($"\r\n");

			TextBox_Про_Застосунок.Text = Будівельник_Строки.ToString();
		}
	}
}
