using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConsoleApp1
{
    public partial class MainForm : Form
    {
        private int? currentNoteId = null;
        private int currentUserId = 1;
        public MainForm(int userId =1)
        {

            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            currentUserId = userId;

            this.Text = "Мой Дневник";
            this.BackColor = System.Drawing.Color.Linen;
            this.Size = new System.Drawing.Size(800, 600);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.btnFavorite = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listBox1.BackColor = System.Drawing.Color.White;
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 25;
            this.listBox1.Items.AddRange(new object[] {
            "Моя первая запись",
            "Вторая запись"});
            this.listBox1.Location = new System.Drawing.Point(37, 147);
            this.listBox1.Margin = new System.Windows.Forms.Padding(20, 20, 2, 20);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(228, 477);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged_1);
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Georgia", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.ForeColor = System.Drawing.Color.DarkGray;
            this.textBox1.Location = new System.Drawing.Point(294, 147);
            this.textBox1.Margin = new System.Windows.Forms.Padding(20, 10, 20, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(773, 38);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "Заголовок";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBox1.BackColor = System.Drawing.Color.White;
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBox1.Font = new System.Drawing.Font("Georgia", 10.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.richTextBox1.ForeColor = System.Drawing.Color.Black;
            this.richTextBox1.Location = new System.Drawing.Point(294, 191);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(773, 441);
            this.richTextBox1.TabIndex = 2;
            this.richTextBox1.Text = "\n";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.button1.Location = new System.Drawing.Point(951, 32);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 20, 20, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(116, 30);
            this.button1.TabIndex = 3;
            this.button1.Text = "Удалить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.RosyBrown;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(809, 32);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 20, 130, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(116, 30);
            this.button2.TabIndex = 4;
            this.button2.Text = "Сохранить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.SandyBrown;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(671, 32);
            this.button3.Margin = new System.Windows.Forms.Padding(2, 20, 240, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(116, 30);
            this.button3.TabIndex = 5;
            this.button3.Text = "Новая запись";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(30, 41);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(303, 46);
            this.label1.TabIndex = 6;
            this.label1.Text = "Мой дневник";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.Silver;
            this.label2.Location = new System.Drawing.Point(-1, 124);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1098, 3);
            this.label2.TabIndex = 7;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(990, 82);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(77, 29);
            this.button4.TabIndex = 8;
            this.button4.Text = "Найти";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxSearch.Font = new System.Drawing.Font("Georgia", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxSearch.ForeColor = System.Drawing.Color.DarkGray;
            this.textBoxSearch.Location = new System.Drawing.Point(294, 86);
            this.textBoxSearch.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(692, 29);
            this.textBoxSearch.TabIndex = 9;
            this.textBoxSearch.Text = "Поиск";
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);
            // 
            // btnFavorite
            // 
            this.btnFavorite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFavorite.BackColor = System.Drawing.Color.Goldenrod;
            this.btnFavorite.FlatAppearance.BorderSize = 0;
            this.btnFavorite.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnFavorite.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorite.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFavorite.ForeColor = System.Drawing.Color.White;
            this.btnFavorite.Location = new System.Drawing.Point(536, 32);
            this.btnFavorite.Margin = new System.Windows.Forms.Padding(2, 20, 240, 2);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Size = new System.Drawing.Size(116, 30);
            this.btnFavorite.TabIndex = 10;
            this.btnFavorite.Text = "В избранное";
            this.btnFavorite.UseVisualStyleBackColor = false;
            this.btnFavorite.Click += new System.EventHandler(this.btnFavorite_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.IndianRed;
            this.buttonExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonExit.Location = new System.Drawing.Point(13, 13);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(75, 23);
            this.buttonExit.TabIndex = 11;
            this.buttonExit.Text = "Выйти";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(1085, 661);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.btnFavorite);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.listBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Личный дневник";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentNoteId = null;
            textBox1.Text = "Заголовок";
            textBox1.ForeColor = System.Drawing.Color.DarkGray;
            richTextBox1.Text = "";
            richTextBox1.ForeColor = System.Drawing.Color.Black; 
            listBox1.ClearSelected();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void button2_Click(object sender, EventArgs e)
        {
            string title = textBox1.Text;
            string content = richTextBox1.Text;

            if (title == "Заголовок" || string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите заголовок!");
                return;
            }

            if (currentNoteId == null)
            {
                DatabaseHelper.SaveNote(currentUserId, title, content);
                MessageBox.Show("Запись сохранена!");
            }
            else
            {
                DatabaseHelper.UpdateNote(currentNoteId.Value, title, content);
                MessageBox.Show("Запись обновлена!");
            }

            LoadNotes();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedIndex != -1)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Удаление", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    string selected = listBox1.SelectedItem.ToString();
                    string[] parts = selected.Split('|');

                    if (parts.Length >= 2)
                    {
                        int noteId = Convert.ToInt32(parts[1]);
                        DatabaseHelper.DeleteNote(noteId);
                        MessageBox.Show("Запись удалена!");

                        currentNoteId = null; // Сбрасываем ID, так как заметки больше нет
                        textBox1.Text = "Заголовок";
                        richTextBox1.Text = "";

                        LoadNotes();
                    }
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                string selected = listBox1.SelectedItem.ToString();
                string[] parts = selected.Split('|');

                if (parts.Length >= 2)
                {
                    currentNoteId = Convert.ToInt32(parts[1]);
                    textBox1.Text = parts[0];

                    var notes = DatabaseHelper.GetNotes(currentUserId);
                    foreach (var note in notes)
                    {
                        if (note[0] == currentNoteId.ToString())
                        {
                            richTextBox1.Text = note[2];
                            richTextBox1.ForeColor = System.Drawing.Color.Black;
                            break;
                        }
                    }
                }
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

            System.Drawing.Drawing2D.GraphicsPath path1 = new System.Drawing.Drawing2D.GraphicsPath();
            int radius1 = 15;
            path1.AddArc(0, 0, radius1, radius1, 180, 90);
            path1.AddArc(button1.Width - radius1, 0, radius1, radius1, 270, 90);
            path1.AddArc(button1.Width - radius1, button1.Height - radius1, radius1, radius1, 0, 90);
            path1.AddArc(0, button1.Height - radius1, radius1, radius1, 90, 90);
            button1.Region = new System.Drawing.Region(path1);


            System.Drawing.Drawing2D.GraphicsPath path2 = new System.Drawing.Drawing2D.GraphicsPath();
            int radius2 = 15;
            path2.AddArc(0, 0, radius2, radius2, 180, 90);
            path2.AddArc(button2.Width - radius2, 0, radius2, radius2, 270, 90);
            path2.AddArc(button2.Width - radius2, button2.Height - radius2, radius2, radius2, 0, 90);
            path2.AddArc(0, button2.Height - radius2, radius2, radius2, 90, 90);
            button2.Region = new System.Drawing.Region(path2);


            System.Drawing.Drawing2D.GraphicsPath path3 = new System.Drawing.Drawing2D.GraphicsPath();
            int radius3 = 15;
            path3.AddArc(0, 0, radius3, radius3, 180, 90);
            path3.AddArc(button3.Width - radius3, 0, radius3, radius3, 270, 90);
            path3.AddArc(button3.Width - radius3, button3.Height - radius3, radius3, radius3, 0, 90);
            path3.AddArc(0, button3.Height - radius3, radius3, radius3, 90, 90);
            button3.Region = new System.Drawing.Region(path3);

            System.Drawing.Drawing2D.GraphicsPath pathFav = new System.Drawing.Drawing2D.GraphicsPath(); ;
            int radiusFav = 15;
            pathFav.AddArc(0, 0, radiusFav, radiusFav, 180, 90);
            pathFav.AddArc(btnFavorite.Width - radiusFav, 0, radiusFav, radiusFav, 270, 90);
            pathFav.AddArc(btnFavorite.Width - radiusFav, btnFavorite.Height - radiusFav, radiusFav, radiusFav, 0, 90);
            pathFav.AddArc(0, btnFavorite.Height - radiusFav, radiusFav, radiusFav, 90, 90);
            btnFavorite.Region = new System.Drawing.Region(pathFav);

            System.Drawing.Drawing2D.GraphicsPath pathExit = new System.Drawing.Drawing2D.GraphicsPath();
            int radiusExit = 15;
            pathExit.AddArc(0, 0, radiusExit, radiusExit, 180, 90);
            pathExit.AddArc(buttonExit.Width - radiusExit, 0, radiusExit, radiusExit, 270, 90);
            pathExit.AddArc(buttonExit.Width - radiusExit, buttonExit.Height - radiusExit, radiusExit, radiusExit, 0, 90);
            pathExit.AddArc(0, buttonExit.Height - radiusExit, radiusExit, radiusExit, 90, 90);
            buttonExit.Region = new System.Drawing.Region(pathExit);

            textBoxSearch.Text = "Поиск";
            textBoxSearch.ForeColor = System.Drawing.Color.Gray;


            textBoxSearch.Enter += (s, ev) =>
            {
                if (textBoxSearch.Text == "Поиск")
                {
                    textBoxSearch.Text = "";
                    textBoxSearch.ForeColor = System.Drawing.Color.Black;
                }
            };


            textBoxSearch.Leave += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
                {
                    textBoxSearch.Text = "Поиск";
                    textBoxSearch.ForeColor = System.Drawing.Color.Gray;
                }
            };


            textBox1.Text = "Заголовок";
            textBox1.ForeColor = System.Drawing.Color.Gray;

            textBox1.Enter += (s, ev) =>
            {
                if (textBox1.Text == "Заголовок")
                {
                    textBox1.Text = "";
                    textBox1.ForeColor = System.Drawing.Color.Black;
                }
            };

            textBox1.Leave += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    textBox1.Text = "Заголовок";
                    textBox1.ForeColor = System.Drawing.Color.Gray;
                }
            };

            LoadNotes();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string search = textBoxSearch.Text.ToLower();

            
            if (search == "" || search == "поиск")
            {
                MessageBox.Show("Введите слово для поиска!");
                return;
            }

            
            for (int i = listBox1.Items.Count - 1; i >= 0; i--)
            {

                
                string itemText = listBox1.Items[i].ToString().ToLower();

                
                int pipeIndex = itemText.IndexOf('|');
                if (pipeIndex != -1)
                {
                    itemText = itemText.Substring(0, pipeIndex);
                }

                
                if (!itemText.Contains(search))
                {
                    listBox1.Items.RemoveAt(i);
                }
            }

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }


        private void LoadNotes()
        {
            listBox1.Items.Clear();
            var notes = DatabaseHelper.GetNotes(currentUserId); 

            foreach (var note in notes)
            {
               

                string displayText = note[1];

                
                if (note[3] == "1")
                {
                    displayText = "⭐ " + displayText;
                }

                
                listBox1.Items.Add(displayText + "|" + note[0]);
            }
        }


        private void btnFavorite_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                string selected = listBox1.SelectedItem.ToString();
                string[] parts = selected.Split('|');

                if (parts.Length >= 2)
                {
                    int noteId = Convert.ToInt32(parts[1]);
                    DatabaseHelper.ToggleFavorite(noteId);
                    LoadNotes();

                    // Восстанавливаем выделение на этой же заметке, чтобы не сбивалось
                    for (int i = 0; i < listBox1.Items.Count; i++)
                    {
                        if (listBox1.Items[i].ToString().Contains("|" + noteId))
                        {
                            listBox1.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
    }
}
