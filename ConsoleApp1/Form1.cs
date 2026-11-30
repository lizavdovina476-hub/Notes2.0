using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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

        private void button1_Click(object sender, EventArgs e)
        {
            
            MainForm main = new MainForm();
            main.Show();
            
            this.Hide();

          
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            System.Drawing.Drawing2D.GraphicsPath panelPath = new System.Drawing.Drawing2D.GraphicsPath();
            int panelRadius = 30; 

            panelPath.AddArc(0, 0, panelRadius, panelRadius, 180, 90);
            panelPath.AddArc(panel1.Width - panelRadius, 0, panelRadius, panelRadius, 270, 90);
            panelPath.AddArc(panel1.Width - panelRadius, panel1.Height - panelRadius, panelRadius, panelRadius, 0, 90);
            panelPath.AddArc(0, panel1.Height - panelRadius, panelRadius, panelRadius, 90, 90);

            
            panel1.Region = new System.Drawing.Region(panelPath);

            
            System.Drawing.Drawing2D.GraphicsPath btnPath = new System.Drawing.Drawing2D.GraphicsPath();
            int btnRadius = 20; 

            btnPath.AddArc(0, 0, btnRadius, btnRadius, 180, 90);
            btnPath.AddArc(button1.Width - btnRadius, 0, btnRadius, btnRadius, 270, 90);
            btnPath.AddArc(button1.Width - btnRadius, button1.Height - btnRadius, btnRadius, btnRadius, 0, 90);
            btnPath.AddArc(0, button1.Height - btnRadius, btnRadius, btnRadius, 90, 90);

            button1.Region = new System.Drawing.Region(btnPath);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
