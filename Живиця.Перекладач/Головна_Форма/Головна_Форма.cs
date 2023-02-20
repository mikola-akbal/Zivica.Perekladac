using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Живиця_Перекладач
{
	public partial class Головна_Форма : Form
	{
		public Головна_Форма()
		{
			InitializeComponent();




			Icon = Properties.Resources.Іконка_Застосунку;




			var Версія = typeof(Програма).Assembly.GetName().Version;

			Text = $"Живиця.Перекладач {Версія.Major}.{Версія.Revision}\r\n";




			Встановити_Положення_Button_Закрити();

			Встановити_Положення_Та_Розмір_Елементів_TabPage_Текст();

			Відобразити_Напрямок_Перекладу();

			Відобразити_Текст_Про_Застосунок();
		}




		private void Button_Закрити_Click(object sender, EventArgs e)
		{
			Close();
		}




		private void SplitContainer_Головний_Panel2_SizeChanged(object sender, EventArgs e)
		{
			Встановити_Положення_Button_Закрити();
		}




		private void Button_Поміняти_Напрямок_Перекладу_Click(object sender, EventArgs e)
		{
			Поміняти_Напрямок_Перекладу();
		}




		private void TabPage_Текст_SizeChanged(object sender, EventArgs e)
		{
			Встановити_Положення_Та_Розмір_Елементів_TabPage_Текст();
		}




		private void Button_Перекласти_Click(object sender, EventArgs e)
		{
			Перекласти();
		}




		private void TextBox_Текст_Ліворуч_TextChanged(object sender, EventArgs e)
		{
			if (CheckBox_Перекладати_Автоматично.Checked)
			{
				Перекласти();
			}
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




		private void Button_Копіювати_Click(object sender, EventArgs e)
		{
			string Текст = TextBox_Текст_Праворуч.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(text: Текст,
							  format: TextDataFormat.UnicodeText);
		}




		private void Button_Зберегти_Click(object sender, EventArgs e)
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




			File.WriteAllText(path: SaveFileDialog_Зберегти.FileName,
							  contents: Текст,
							  encoding: Encoding.Unicode);
		}
	}
}
