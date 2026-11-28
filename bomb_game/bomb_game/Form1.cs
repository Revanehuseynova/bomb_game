namespace bomb_game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int addim = 0;
        int suret = 20;
        int bombaSuret = 12;
        int aktivBomba;
        int b1X, b1Y, b2X, b2Y;
        int adamX, adamY;
        Random r = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = new Size(450, 720);
            this.KeyPreview = true;

            b1X = pictureBox1.Left;
            b1Y = pictureBox1.Top;
            b2X = pictureBox2.Left;
            b2Y = pictureBox2.Top;

            adamX = pictureBox3.Left;
            adamY = pictureBox3.Top;

            pictureBox3.Visible = false;
            pictureBox4.Visible = false;

            aktivBomba = r.Next(1, 3);
            timer1.Start();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                pictureBox3.Visible = true;
                pictureBox4.Visible = false;

                if (pictureBox3.Left - suret >= 0)
                {
                    pictureBox3.Left -= suret;
                    pictureBox4.Left = pictureBox3.Left;
                }
                else
                {
                    pictureBox3.Left = 0;
                    pictureBox4.Left = 0;
                }
            }
            else if (e.KeyCode == Keys.Right)
            {
                pictureBox4.Visible = true;
                pictureBox3.Visible = false;

                if (pictureBox4.Left + pictureBox4.Width + suret <= this.ClientSize.Width)
                {
                    pictureBox4.Left += suret;
                    pictureBox3.Left = pictureBox4.Left;
                }
                else
                {
                    pictureBox4.Left = this.ClientSize.Width - pictureBox4.Width;
                    pictureBox3.Left = pictureBox4.Left;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (aktivBomba == 1)
            {
                pictureBox1.Top += bombaSuret;
            }
            else if (aktivBomba == 2)
            {
                pictureBox2.Top += bombaSuret;
            }

            if ((pictureBox3.Visible && (pictureBox1.Bounds.IntersectsWith(pictureBox3.Bounds) || pictureBox2.Bounds.IntersectsWith(pictureBox3.Bounds))) ||
                (pictureBox4.Visible && (pictureBox1.Bounds.IntersectsWith(pictureBox4.Bounds) || pictureBox2.Bounds.IntersectsWith(pictureBox4.Bounds))))
            {
                timer1.Stop();
                MessageBox.Show("Oyun bitdi! Sizin nəticə: " + addim, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult d = MessageBox.Show("Yeni oyun başlasınmı?", "Məlumat", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (d == DialogResult.Yes)
                {
                    addim = 0;
                    pictureBox1.Location = new Point(b1X, b1Y);
                    pictureBox2.Location = new Point(b2X, b2Y);
                    pictureBox3.Location = new Point(adamX, adamY);
                    pictureBox4.Location = new Point(adamX, adamY);
                    pictureBox3.Visible = false;
                    pictureBox4.Visible = false;
                    aktivBomba = r.Next(1, 3);
                    timer1.Start();
                }
                else
                {
                    Close();
                }
            }
            else if (pictureBox1.Top >= this.ClientSize.Height || pictureBox2.Top >= this.ClientSize.Height)
            {
                addim++;
                pictureBox1.Location = new Point(b1X, b1Y);
                pictureBox2.Location = new Point(b2X, b2Y);
                aktivBomba = r.Next(1, 3);
            }
        }
    }
}