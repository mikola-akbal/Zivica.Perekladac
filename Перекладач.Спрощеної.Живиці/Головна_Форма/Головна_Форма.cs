using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Перекладач_Спрощеної_Живиці
{
	public partial class Головна_Форма : Form
	{
		public Головна_Форма()
		{
			InitializeComponent();




			Icon = Properties.Resources.Іконка_Застосунку;




			var Версія = typeof(Програма).Assembly.GetName().Version;

			Text = $"Перекладач Спрощеної Живиці {Версія.Major}.{Версія.Revision}\r\n";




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
	}
}
