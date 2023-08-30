using System;
using System.IO;
using System.Text;
using System.Windows.Forms;




namespace
Живиця_Перекладач
{
	public
	partial
	class
	Головна_Форма
	{
		private
		void
		Button_Закрити_Click(object sender, EventArgs e)
		{
			Close();
		}




		private
		void
		Button_Поміняти_Напрямок_Перекладу_Click(object sender, EventArgs e)
		{
			Поміняти_Напрямок_Перекладу();
		}




		private
		void
		Button_Перекласти_Click(object sender, EventArgs e)
		{
			Перекласти();
		}




		private void Button_Вставити_Click(object sender, EventArgs e)
		{
			if (Clipboard.ContainsText())
			{
				var Текст = Clipboard.GetText(format: TextDataFormat.UnicodeText);

				TextBox_Текст_Ліворуч.Text = Текст;
			}
		}




		private void Button_Відкрити_Click(object sender, EventArgs e)
		{
			var Результат = OpenFileDialog_Відкрити.ShowDialog();

			if (Результат != DialogResult.OK)
			{
				return;
			}




			string Текст = File.ReadAllText(path: OpenFileDialog_Відкрити.FileName);

			TextBox_Текст_Ліворуч.Text = Текст;
		}




		private
		void
		Button_Копіювати_Click(object sender, EventArgs e)
		{
			string Текст = TextBox_Текст_Праворуч.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText
			(
				text:		Текст,
				format:		TextDataFormat.UnicodeText
			);
		}




		private
		void
		Button_Зберегти_Click(object sender, EventArgs e)
		{
			var Результат = SaveFileDialog_Зберегти.ShowDialog();

			if (Результат != DialogResult.OK)
			{
				return;
			}




			string Текст = TextBox_Текст_Праворуч.Text;

			if (Текст == null)
			{
				Текст = "";
			}




			File.WriteAllText
			(
				path:		SaveFileDialog_Зберегти.FileName,
				contents:	Текст,
				encoding:	Encoding.Unicode
			);
		}
	}
}
