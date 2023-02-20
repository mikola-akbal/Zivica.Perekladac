namespace Живиця_Перекладач
{
	partial class Головна_Форма
	{
		/// <summary>
		/// Обязательная переменная конструктора.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Освободить все используемые ресурсы.
		/// </summary>
		/// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Код, автоматически созданный конструктором форм Windows

		/// <summary>
		/// Требуемый метод для поддержки конструктора — не изменяйте 
		/// содержимое этого метода с помощью редактора кода.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Головна_Форма));
			this.SplitContainer_Головний = new System.Windows.Forms.SplitContainer();
			this.TabControl_Основний = new System.Windows.Forms.TabControl();
			this.TabPage_Текст = new System.Windows.Forms.TabPage();
			this.Button_Зберегти = new System.Windows.Forms.Button();
			this.Button_Вставити = new System.Windows.Forms.Button();
			this.Button_Відкрити = new System.Windows.Forms.Button();
			this.Button_Копіювати = new System.Windows.Forms.Button();
			this.CheckBox_Перекладати_Автоматично = new System.Windows.Forms.CheckBox();
			this.TextBox_Текст_Праворуч = new System.Windows.Forms.TextBox();
			this.Button_Перекласти = new System.Windows.Forms.Button();
			this.TextBox_Текст_Ліворуч = new System.Windows.Forms.TextBox();
			this.Label_Абетка_Праворуч = new System.Windows.Forms.Label();
			this.Button_Поміняти_Напрямок_Перекладу = new System.Windows.Forms.Button();
			this.Label_Абетка_Ліворуч = new System.Windows.Forms.Label();
			this.TabPage_Про_Застосунок = new System.Windows.Forms.TabPage();
			this.TextBox_Про_Застосунок = new System.Windows.Forms.TextBox();
			this.Button_Закрити = new System.Windows.Forms.Button();
			this.OpenFileDialog_Відкрити = new System.Windows.Forms.OpenFileDialog();
			this.SaveFileDialog_Зберегти = new System.Windows.Forms.SaveFileDialog();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Головний)).BeginInit();
			this.SplitContainer_Головний.Panel1.SuspendLayout();
			this.SplitContainer_Головний.Panel2.SuspendLayout();
			this.SplitContainer_Головний.SuspendLayout();
			this.TabControl_Основний.SuspendLayout();
			this.TabPage_Текст.SuspendLayout();
			this.TabPage_Про_Застосунок.SuspendLayout();
			this.SuspendLayout();
			// 
			// SplitContainer_Головний
			// 
			this.SplitContainer_Головний.Dock = System.Windows.Forms.DockStyle.Fill;
			this.SplitContainer_Головний.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
			this.SplitContainer_Головний.IsSplitterFixed = true;
			this.SplitContainer_Головний.Location = new System.Drawing.Point(0, 0);
			this.SplitContainer_Головний.Name = "SplitContainer_Головний";
			this.SplitContainer_Головний.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// SplitContainer_Головний.Panel1
			// 
			this.SplitContainer_Головний.Panel1.Controls.Add(this.TabControl_Основний);
			// 
			// SplitContainer_Головний.Panel2
			// 
			this.SplitContainer_Головний.Panel2.Controls.Add(this.Button_Закрити);
			this.SplitContainer_Головний.Panel2.SizeChanged += new System.EventHandler(this.SplitContainer_Головний_Panel2_SizeChanged);
			this.SplitContainer_Головний.Size = new System.Drawing.Size(602, 443);
			this.SplitContainer_Головний.SplitterDistance = 385;
			this.SplitContainer_Головний.TabIndex = 0;
			// 
			// TabControl_Основний
			// 
			this.TabControl_Основний.Controls.Add(this.TabPage_Текст);
			this.TabControl_Основний.Controls.Add(this.TabPage_Про_Застосунок);
			this.TabControl_Основний.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TabControl_Основний.Location = new System.Drawing.Point(0, 0);
			this.TabControl_Основний.Name = "TabControl_Основний";
			this.TabControl_Основний.SelectedIndex = 0;
			this.TabControl_Основний.Size = new System.Drawing.Size(602, 385);
			this.TabControl_Основний.TabIndex = 0;
			// 
			// TabPage_Текст
			// 
			this.TabPage_Текст.BackColor = System.Drawing.SystemColors.Control;
			this.TabPage_Текст.Controls.Add(this.Button_Зберегти);
			this.TabPage_Текст.Controls.Add(this.Button_Вставити);
			this.TabPage_Текст.Controls.Add(this.Button_Відкрити);
			this.TabPage_Текст.Controls.Add(this.Button_Копіювати);
			this.TabPage_Текст.Controls.Add(this.CheckBox_Перекладати_Автоматично);
			this.TabPage_Текст.Controls.Add(this.TextBox_Текст_Праворуч);
			this.TabPage_Текст.Controls.Add(this.Button_Перекласти);
			this.TabPage_Текст.Controls.Add(this.TextBox_Текст_Ліворуч);
			this.TabPage_Текст.Controls.Add(this.Label_Абетка_Праворуч);
			this.TabPage_Текст.Controls.Add(this.Button_Поміняти_Напрямок_Перекладу);
			this.TabPage_Текст.Controls.Add(this.Label_Абетка_Ліворуч);
			this.TabPage_Текст.Location = new System.Drawing.Point(4, 26);
			this.TabPage_Текст.Name = "TabPage_Текст";
			this.TabPage_Текст.Padding = new System.Windows.Forms.Padding(3);
			this.TabPage_Текст.Size = new System.Drawing.Size(594, 355);
			this.TabPage_Текст.TabIndex = 0;
			this.TabPage_Текст.Text = "Текст";
			this.TabPage_Текст.SizeChanged += new System.EventHandler(this.TabPage_Текст_SizeChanged);
			// 
			// Button_Зберегти
			// 
			this.Button_Зберегти.Image = global::Живиця_Перекладач.Properties.Resources.Зберегти;
			this.Button_Зберегти.Location = new System.Drawing.Point(550, 62);
			this.Button_Зберегти.Name = "Button_Зберегти";
			this.Button_Зберегти.Size = new System.Drawing.Size(36, 36);
			this.Button_Зберегти.TabIndex = 18;
			this.Button_Зберегти.UseVisualStyleBackColor = true;
			this.Button_Зберегти.Click += new System.EventHandler(this.Button_Зберегти_Click);
			// 
			// Button_Вставити
			// 
			this.Button_Вставити.Image = global::Живиця_Перекладач.Properties.Resources.Вставити;
			this.Button_Вставити.Location = new System.Drawing.Point(8, 64);
			this.Button_Вставити.Name = "Button_Вставити";
			this.Button_Вставити.Size = new System.Drawing.Size(36, 36);
			this.Button_Вставити.TabIndex = 17;
			this.Button_Вставити.UseVisualStyleBackColor = true;
			this.Button_Вставити.Click += new System.EventHandler(this.Button_Вставити_Click);
			// 
			// Button_Відкрити
			// 
			this.Button_Відкрити.Image = global::Живиця_Перекладач.Properties.Resources.Відкрити;
			this.Button_Відкрити.Location = new System.Drawing.Point(59, 64);
			this.Button_Відкрити.Name = "Button_Відкрити";
			this.Button_Відкрити.Size = new System.Drawing.Size(36, 36);
			this.Button_Відкрити.TabIndex = 16;
			this.Button_Відкрити.UseVisualStyleBackColor = true;
			this.Button_Відкрити.Click += new System.EventHandler(this.Button_Відкрити_Click);
			// 
			// Button_Копіювати
			// 
			this.Button_Копіювати.Image = global::Живиця_Перекладач.Properties.Resources.Копіювати;
			this.Button_Копіювати.Location = new System.Drawing.Point(498, 62);
			this.Button_Копіювати.Name = "Button_Копіювати";
			this.Button_Копіювати.Size = new System.Drawing.Size(36, 36);
			this.Button_Копіювати.TabIndex = 15;
			this.Button_Копіювати.UseVisualStyleBackColor = true;
			this.Button_Копіювати.Click += new System.EventHandler(this.Button_Копіювати_Click);
			// 
			// CheckBox_Перекладати_Автоматично
			// 
			this.CheckBox_Перекладати_Автоматично.AutoSize = true;
			this.CheckBox_Перекладати_Автоматично.Checked = true;
			this.CheckBox_Перекладати_Автоматично.CheckState = System.Windows.Forms.CheckState.Checked;
			this.CheckBox_Перекладати_Автоматично.Location = new System.Drawing.Point(8, 328);
			this.CheckBox_Перекладати_Автоматично.Name = "CheckBox_Перекладати_Автоматично";
			this.CheckBox_Перекладати_Автоматично.Size = new System.Drawing.Size(234, 21);
			this.CheckBox_Перекладати_Автоматично.TabIndex = 0;
			this.CheckBox_Перекладати_Автоматично.Text = "Перекладати автоматично";
			this.CheckBox_Перекладати_Автоматично.UseVisualStyleBackColor = true;
			// 
			// TextBox_Текст_Праворуч
			// 
			this.TextBox_Текст_Праворуч.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.TextBox_Текст_Праворуч.Location = new System.Drawing.Point(328, 106);
			this.TextBox_Текст_Праворуч.Multiline = true;
			this.TextBox_Текст_Праворуч.Name = "TextBox_Текст_Праворуч";
			this.TextBox_Текст_Праворуч.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.TextBox_Текст_Праворуч.Size = new System.Drawing.Size(258, 216);
			this.TextBox_Текст_Праворуч.TabIndex = 1;
			// 
			// Button_Перекласти
			// 
			this.Button_Перекласти.Image = ((System.Drawing.Image)(resources.GetObject("Button_Перекласти.Image")));
			this.Button_Перекласти.Location = new System.Drawing.Point(272, 159);
			this.Button_Перекласти.Name = "Button_Перекласти";
			this.Button_Перекласти.Size = new System.Drawing.Size(50, 50);
			this.Button_Перекласти.TabIndex = 2;
			this.Button_Перекласти.UseVisualStyleBackColor = true;
			this.Button_Перекласти.Click += new System.EventHandler(this.Button_Перекласти_Click);
			// 
			// TextBox_Текст_Ліворуч
			// 
			this.TextBox_Текст_Ліворуч.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.TextBox_Текст_Ліворуч.Location = new System.Drawing.Point(8, 106);
			this.TextBox_Текст_Ліворуч.Multiline = true;
			this.TextBox_Текст_Ліворуч.Name = "TextBox_Текст_Ліворуч";
			this.TextBox_Текст_Ліворуч.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.TextBox_Текст_Ліворуч.Size = new System.Drawing.Size(258, 216);
			this.TextBox_Текст_Ліворуч.TabIndex = 0;
			this.TextBox_Текст_Ліворуч.TextChanged += new System.EventHandler(this.TextBox_Текст_Ліворуч_TextChanged);
			// 
			// Label_Абетка_Праворуч
			// 
			this.Label_Абетка_Праворуч.AutoSize = true;
			this.Label_Абетка_Праворуч.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.Label_Абетка_Праворуч.Location = new System.Drawing.Point(424, 23);
			this.Label_Абетка_Праворуч.Name = "Label_Абетка_Праворуч";
			this.Label_Абетка_Праворуч.Size = new System.Drawing.Size(82, 24);
			this.Label_Абетка_Праворуч.TabIndex = 5;
			this.Label_Абетка_Праворуч.Text = "Z̈ȋvȋcă";
			// 
			// Button_Поміняти_Напрямок_Перекладу
			// 
			this.Button_Поміняти_Напрямок_Перекладу.Image = ((System.Drawing.Image)(resources.GetObject("Button_Поміняти_Напрямок_Перекладу.Image")));
			this.Button_Поміняти_Напрямок_Перекладу.Location = new System.Drawing.Point(272, 6);
			this.Button_Поміняти_Напрямок_Перекладу.Name = "Button_Поміняти_Напрямок_Перекладу";
			this.Button_Поміняти_Напрямок_Перекладу.Size = new System.Drawing.Size(50, 50);
			this.Button_Поміняти_Напрямок_Перекладу.TabIndex = 3;
			this.Button_Поміняти_Напрямок_Перекладу.UseVisualStyleBackColor = true;
			this.Button_Поміняти_Напрямок_Перекладу.Click += new System.EventHandler(this.Button_Поміняти_Напрямок_Перекладу_Click);
			// 
			// Label_Абетка_Ліворуч
			// 
			this.Label_Абетка_Ліворуч.AutoSize = true;
			this.Label_Абетка_Ліворуч.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.Label_Абетка_Ліворуч.Location = new System.Drawing.Point(96, 23);
			this.Label_Абетка_Ліворуч.Name = "Label_Абетка_Ліворуч";
			this.Label_Абетка_Ліворуч.Size = new System.Drawing.Size(106, 24);
			this.Label_Абетка_Ліворуч.TabIndex = 4;
			this.Label_Абетка_Ліворуч.Text = "Кирилиця";
			// 
			// TabPage_Про_Застосунок
			// 
			this.TabPage_Про_Застосунок.BackColor = System.Drawing.SystemColors.Control;
			this.TabPage_Про_Застосунок.Controls.Add(this.TextBox_Про_Застосунок);
			this.TabPage_Про_Застосунок.Location = new System.Drawing.Point(4, 22);
			this.TabPage_Про_Застосунок.Name = "TabPage_Про_Застосунок";
			this.TabPage_Про_Застосунок.Padding = new System.Windows.Forms.Padding(3);
			this.TabPage_Про_Застосунок.Size = new System.Drawing.Size(594, 359);
			this.TabPage_Про_Застосунок.TabIndex = 1;
			this.TabPage_Про_Застосунок.Text = "Про застосунок";
			// 
			// TextBox_Про_Застосунок
			// 
			this.TextBox_Про_Застосунок.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TextBox_Про_Застосунок.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.TextBox_Про_Застосунок.Location = new System.Drawing.Point(3, 3);
			this.TextBox_Про_Застосунок.Multiline = true;
			this.TextBox_Про_Застосунок.Name = "TextBox_Про_Застосунок";
			this.TextBox_Про_Застосунок.ReadOnly = true;
			this.TextBox_Про_Застосунок.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.TextBox_Про_Застосунок.Size = new System.Drawing.Size(588, 353);
			this.TextBox_Про_Застосунок.TabIndex = 0;
			// 
			// Button_Закрити
			// 
			this.Button_Закрити.Location = new System.Drawing.Point(210, 8);
			this.Button_Закрити.Name = "Button_Закрити";
			this.Button_Закрити.Size = new System.Drawing.Size(185, 33);
			this.Button_Закрити.TabIndex = 0;
			this.Button_Закрити.Text = "Закрити";
			this.Button_Закрити.UseVisualStyleBackColor = true;
			this.Button_Закрити.Click += new System.EventHandler(this.Button_Закрити_Click);
			// 
			// OpenFileDialog_Відкрити
			// 
			this.OpenFileDialog_Відкрити.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";
			this.OpenFileDialog_Відкрити.Title = "Відкрити текстовий файл";
			// 
			// SaveFileDialog_Зберегти
			// 
			this.SaveFileDialog_Зберегти.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";
			this.SaveFileDialog_Зберегти.Title = "Зберегти як текстовий файл";
			// 
			// Головна_Форма
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(602, 443);
			this.Controls.Add(this.SplitContainer_Головний);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MinimumSize = new System.Drawing.Size(400, 322);
			this.Name = "Головна_Форма";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Живиця.Перекладач";
			this.SplitContainer_Головний.Panel1.ResumeLayout(false);
			this.SplitContainer_Головний.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Головний)).EndInit();
			this.SplitContainer_Головний.ResumeLayout(false);
			this.TabControl_Основний.ResumeLayout(false);
			this.TabPage_Текст.ResumeLayout(false);
			this.TabPage_Текст.PerformLayout();
			this.TabPage_Про_Застосунок.ResumeLayout(false);
			this.TabPage_Про_Застосунок.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.SplitContainer SplitContainer_Головний;
		private System.Windows.Forms.TabControl TabControl_Основний;
		private System.Windows.Forms.TabPage TabPage_Текст;
		private System.Windows.Forms.TabPage TabPage_Про_Застосунок;
		private System.Windows.Forms.Button Button_Закрити;
		private System.Windows.Forms.TextBox TextBox_Текст_Ліворуч;
		private System.Windows.Forms.Label Label_Абетка_Праворуч;
		private System.Windows.Forms.Label Label_Абетка_Ліворуч;
		private System.Windows.Forms.Button Button_Поміняти_Напрямок_Перекладу;
		private System.Windows.Forms.Button Button_Перекласти;
		private System.Windows.Forms.TextBox TextBox_Текст_Праворуч;
		private System.Windows.Forms.CheckBox CheckBox_Перекладати_Автоматично;
		private System.Windows.Forms.TextBox TextBox_Про_Застосунок;
		private System.Windows.Forms.Button Button_Копіювати;
		private System.Windows.Forms.Button Button_Відкрити;
		private System.Windows.Forms.Button Button_Вставити;
		private System.Windows.Forms.Button Button_Зберегти;
		private System.Windows.Forms.OpenFileDialog OpenFileDialog_Відкрити;
		private System.Windows.Forms.SaveFileDialog SaveFileDialog_Зберегти;
	}
}

