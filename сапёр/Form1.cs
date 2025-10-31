using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace сапёр
{
    public partial class Form1 : Form
    {

        private const int Width = 10;
        private const int Height = 10;
        private const int NumOfBombs = 10;
        private int open = 0;

        private Values[,] field = new Values[Width + 2, Height + 2];
        Graphics g;

        public enum Values
        {
            opened = -1,
            empty = 0,
            oneBomb = 1,
            twoBomb = 2,
            threeBombs = 3,
            fourBomb = 4,
            fiveBomb = 5,
            sixBomb = 6,
            sevenBomb = 7,
            eightBombs = 8,
            bomb = 9
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Height = 30 * Height + Height;
            pictureBox1.Width = 30 * Width + Width;
            pictureBox1.Image = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(pictureBox1.Image);
            label1.Visible = false;
            button1.Visible = false;

            NewGame();
        }

        private void NewGame()
        {
            for (int row = 0; row < Width + 1; row++)
            {
                for (int col = 0; col < Height + 1; col++)
                {
                    field[row, col] = Values.empty;
                }
            }

            Random rnd = new Random();

            int bombRow, bombCol;
            int unusedBombs = NumOfBombs;

            while (unusedBombs > 0)
            {
                bombCol = rnd.Next(Width) + 1;
                bombRow = rnd.Next(Height) + 1;

                if (field[bombRow, bombCol] == Values.bomb)
                {
                    continue;
                }

                for (int row = bombRow - 1; row <= bombRow + 1; row++)
                {
                    for (int col = bombCol - 1; col <= bombCol + 1; col++)
                    {
                        if (field[row, col] != Values.bomb)
                        {
                            field[row, col]++;
                        }
                    }
                }
                field[bombRow, bombCol] = Values.bomb;
                unusedBombs--;

            }
            DrawField();
        }
        private void DrawField()
        {
            for (int row = 0; row < Width + 1; row++)
            {
                for (int col = 0; col < Height + 1; col++)
                {
                    DrawClosedCell(row, col);
                }
            }
        }

        private void DrawClosedCell(int row, int col)
        {
            var x = (col - 1) * 30 + 1;
            var y = (row - 1) * 30 + 1;
            g.DrawImage(Саперн.Properties.Resources.closed, new Point(x, y));
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            var row = (Cursor.Position.Y - this.Location.Y) / 30;
            var col = (Cursor.Position.X - this.Location.X) / 30 + 1;
            if ((row > 0) && (row <= Width) && (col > 0) && (col <= Height))
            {
                DrawFlag(row, col);
            }
            this.Refresh();
        }

        private void DrawEmpty(int row, int col)
        {
            var x = (col - 1) * 30;
            var y = (row - 1) * 30;
            g.DrawImage(Саперн.Properties.Resources.empty, new Point(x, y));
        }

        private void DrawBomb(int row, int col)
        {
            var x = (col - 1) * 30;
            var y = (row - 1) * 30;
            g.DrawImage(Саперн.Properties.Resources.bomb, new Point(x, y));
            pictureBox1.Visible = false;
            label1.Visible = true;
            button1.Visible = true;
            label1.Text = "Проигрвщш";
        }

        private void DrawNumCell(int row, int col)
        {
            var x = (col - 1) * 30;
            var y = (row - 1) * 30;
            switch (field[row, col])
            {
                case Values.oneBomb:
                    g.DrawImage(Саперн.Properties.Resources._1, new Point(x, y));
                    break;
                case Values.twoBomb:
                    g.DrawImage(Саперн.Properties.Resources._2, new Point(x, y));
                    break;
                case Values.threeBombs:
                    g.DrawImage(Саперн.Properties.Resources._3, new Point(x, y));
                    break;
                case Values.fourBomb:
                    g.DrawImage(Саперн.Properties.Resources._4, new Point(x, y));
                    break;
                case Values.fiveBomb:
                    g.DrawImage(Саперн.Properties.Resources._5, new Point(x, y));
                    break;
                case Values.sixBomb:
                    g.DrawImage(Саперн.Properties.Resources._6, new Point(x, y));
                    break;
                case Values.sevenBomb:
                    g.DrawImage(Саперн.Properties.Resources._7, new Point(x, y));
                    break;
                case Values.eightBombs:
                    g.DrawImage(Саперн.Properties.Resources._8, new Point(x, y));
                    break;
            }
        }

        private void DrawFlag(int row, int col)
        {
            var x = (col - 1) * 30 + 1;
            var y = (row - 1) * 30 + 1;

            if (field[row, col] == Values.opened)
            {
                return;
            }

            g.DrawImage(Саперн.Properties.Resources.flag, new Point(x, y));
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            var row = (Cursor.Position.Y - this.Location.Y) / 30;
            var col = (Cursor.Position.X - this.Location.X) / 30 + 1;
            if ((row > 0) && (row <= Width) && (col > 0) && (col <= Height))
            {
                OpenCell(row, col);
            }
            this.Refresh();
        }
        
        private void OpenCell(int row, int col)
        {
            if (field[row, col] == Values.opened || row == 0 || row == 11 || col == 0 || col == 11)
            {
                return;
            }

            if (field[row, col] == Values.bomb)
            {
                DrawBomb(row, col);
            }
            else if (field[row, col] == Values.empty)
            {
                field[row, col] = Values.opened;
                DrawEmpty(row,col);
                OpenCell(row + 1, col + 1);
                OpenCell(row - 1, col - 1);
                OpenCell(row + 1, col);
                OpenCell(row - 1, col);
                OpenCell(row, col + 1);
                OpenCell(row, col - 1);
                OpenCell(row - 1, col + 1);
                OpenCell(row + 1, col - 1);
            }
            else
            {
                DrawNumCell(row, col);
                field[row,col] = Values.opened; 
            }
            open++;
            if (open == (Width * Height - NumOfBombs))
            {
                pictureBox1.Visible = false;
                label1.Visible = true;
                label1.Text = "Ты победитл";
                button1.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            label1.Visible = false;
            button1.Visible = false;
            NewGame();
            this.Refresh();
            open = 0;
        }
    }
}
