using System;
using System.Drawing;
using System.Drawing.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
    
namespace PONG
{
    public partial class Form1 : Form
    {
        private int baseXVelocity = 13;
        private int baseYVelocity = 9;
        private int playerMovementSpeed = 10;

        public int BaseXVelocity
        {
            get { return baseXVelocity; }
            set { baseXVelocity = value; }
        }
        public int BaseYVelocity
        {
            get { return baseYVelocity; }
            set { baseYVelocity = value; }
        }

        bool paddleRightUp;
        bool paddleRightDown;
        bool paddleLeftUp;
        bool paddleLeftDown;

        private volatile bool ballingThreadActive = false;

        private Thread ballingThread;

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;

            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetGame();

            var fonts = new PrivateFontCollection();

            ScoreLeft.Visible = false;
            ScoreRight.Visible = false;

            ScoreLeft.Font = FontManager.Bit5x3(40);
            ScoreRight.Font = FontManager.Bit5x3(40);

        }

        private void InitializeBall()
        {
            Jogo.ballVelocities = new Point();

            Random rnd = new Random();

            if (rnd.Next(0, 2) == 0)
            {
                Jogo.ballVelocities.X = BaseXVelocity;
            }
            else
            {
                Jogo.ballVelocities.X = -BaseXVelocity;
            }

            if (rnd.Next(0, 2) == 0)
            {
                Jogo.ballVelocities.Y = BaseYVelocity;
            }
            else
            {
                Jogo.ballVelocities.Y = -BaseYVelocity;
            }


            ResetBall();

        }

        private void StartBalling()
        {
            ballingThreadActive = true;

            ballingThread = new Thread(() =>
            {
                while (ballingThreadActive)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        BallMovement();
                    });

                    Thread.Sleep(20);
                }
            });

            ballingThread.IsBackground = true;
            ballingThread.Start();
        }

        private void StopBalling()
        {
            ballingThreadActive = false;

            if (ballingThread != null && ballingThread.IsAlive)
            {
                ballingThread.Join();
            }
        }

        private void BallMovement()
        {
            

            int screenW = this.Size.Width;
            int screenH = this.Size.Height - 50;

            int ballW = ballPct.Width;
            int ballH = ballPct.Height;

            int x = ballPct.Location.X;
            int y = ballPct.Location.Y;

            x = x + Jogo.ballVelocities.X;
            y = y + Jogo.ballVelocities.Y;

            if (x < 0)
            {

                this.BeginInvoke(new Action(() => PlayerScored("Right")));
                return;
            }     
            else if (x > (screenW - ballW))
            {
                this.BeginInvoke(new Action(() => PlayerScored("Left")));
                return;
            }

            if ((x + ballW + Jogo.ballVelocities.X > PaddleRight.Location.X &&
                (y + ballH > PaddleRight.Location.Y &&
                y < PaddleRight.Location.Y + PaddleRight.Height)))
            {
                Jogo.ballVelocities.X = -Jogo.ballVelocities.X;
            }
            else if ((x + Jogo.ballVelocities.X < PaddleLeft.Location.X + PaddleLeft.Width &&
                (y + ballH > PaddleLeft.Location.Y &&
                y < PaddleLeft.Location.Y + PaddleLeft.Height)))
            {
                Jogo.ballVelocities.X = -Jogo.ballVelocities.X;

            }
            else
            {
                ballPct.Location = new Point(x, y);
            }
            if ((y < 0) || (y > (screenH - ballH)) ||
                ((y + ballH + Jogo.ballVelocities.Y > PaddleRight.Location.Y && //vindo de cima pra baixo
                y + Jogo.ballVelocities.Y < PaddleRight.Location.Y + PaddleRight.Height) && //vindo de baixo pra cima
                x + ballW + Jogo.ballVelocities.X > PaddleRight.Location.X)) 
            {
                Jogo.ballVelocities.Y = -Jogo.ballVelocities.Y;
            }
            else if (((y + ballH + Jogo.ballVelocities.Y > PaddleLeft.Location.Y && //vindo de cima pra baixo
                y + Jogo.ballVelocities.Y < PaddleLeft.Location.Y + PaddleLeft.Height) && //vindo de baixo pra cima
                x + Jogo.ballVelocities.X < PaddleLeft.Location.X + PaddleLeft.Width))
            {
                Jogo.ballVelocities.Y = -Jogo.ballVelocities.Y;
            }
            else
            {
                ballPct.Location = new Point(x, y);
            }


        }

        private void PlayerScored(string player)
        {
            System.Windows.Forms.Label tempLabel;
            if (player == "Right")
            {
                tempLabel = ScoreRight;
            } else
            {
                tempLabel = ScoreLeft;
            }

            int updatedScore = Convert.ToInt32(tempLabel.Text) + 1;
            if (updatedScore > 4)
            {
                if (tempLabel == ScoreRight)
                {
                    Victory("O jogador da direita");
                } else
                {
                    Victory("O jogador da esquerda");
                }
            } else
            {
                tempLabel.Text = updatedScore.ToString();
                InitializeBall();
                StartBall();
            }
        }

        private void ResetBall()
        {
            StopBalling();
            ballPct.Location = new Point(395, 220);
        }

        private async void StartBall()
        {
            await Task.Delay(1000);
            StartBalling();
        }

        private void Victory(string winningSide)
        {
            ResetGame();
            paddleLeftUp = false;
            paddleLeftDown = false;
            paddleRightUp = false;
            paddleRightDown = false;
            MessageBox.Show(winningSide + " venceu!");
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            StartBall();
            playersMovementTimer.Start();
            Jogo.hasGameStarted = true;
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void pauseButton_Click(object sender, EventArgs e)
        {
            if (!Jogo.isPaused)
            {
                playersMovementTimer.Stop();
                StopBalling();
                pauseButton.Text = "Despausar";
                Jogo.isPaused = true;
            } else
            {
                if (Jogo.hasGameStarted)
                {
                    playersMovementTimer.Start();
                    StartBalling();
                }
                pauseButton.Text = "Pausar";
                Jogo.isPaused = false;
            }
        }

        private void scoreboardButton_Click(object sender, EventArgs e)
        {
            ShowScore();
        }

        private async void ShowScore()
        {
            ScoreLeft.Visible = true;
            ScoreRight.Visible = true;

            await Task.Delay(2000);
            ScoreLeft.Visible = false;
            ScoreRight.Visible = false;
        }

        private void ResetGame()
        {
            ScoreLeft.Text = "0";
            ScoreRight.Text = "0";

            PaddleLeft.Location = new Point(12, 140);
            PaddleRight.Location =   new Point(790, 140);

            InitializeBall();
            StopBalling();
            Jogo.hasGameStarted = false;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
                paddleLeftUp = true;

            if (e.KeyCode == Keys.S)
                paddleLeftDown = true;

            if (e.KeyCode == Keys.I)
            {
                paddleRightUp = true;
            }


            if (e.KeyCode == Keys.K)
                paddleRightDown = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
                paddleLeftUp = false;

            if (e.KeyCode == Keys.S)
                paddleLeftDown = false;

            if (e.KeyCode == Keys.I)
                paddleRightUp = false;

            if (e.KeyCode == Keys.K)
                paddleRightDown = false;
        }

        private void playersMovementTimer_Tick(object sender, EventArgs e)
        {

            if (paddleLeftUp && !(PaddleLeft.Location.Y - playerMovementSpeed < 0))
            {
                PaddleLeft.Location = new Point(PaddleLeft.Location.X, PaddleLeft.Location.Y - playerMovementSpeed);
            }
            if (paddleLeftDown && !(PaddleLeft.Location.Y + PaddleLeft.Height + playerMovementSpeed > this.Height - 50))
            {
                PaddleLeft.Location = new Point(PaddleLeft.Location.X, PaddleLeft.Location.Y + playerMovementSpeed);
            }

            if (paddleRightUp && !(PaddleRight.Location.Y - playerMovementSpeed < 0))
            {
                PaddleRight.Location = new Point(PaddleRight.Location.X, PaddleRight.Location.Y - playerMovementSpeed);
            }
            if (paddleRightDown && !(PaddleRight.Location.Y + PaddleRight.Height + playerMovementSpeed > this.Height - 50))
            {
                PaddleRight.Location = new Point(PaddleRight.Location.X, PaddleRight.Location.Y + playerMovementSpeed);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            ballingThreadActive = false;

            if (ballingThread != null)
            {
                ballingThread.Join();
            }
        }
    }
}
