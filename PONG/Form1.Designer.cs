namespace PONG
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.PaddleLeft = new System.Windows.Forms.PictureBox();
            this.PaddleRight = new System.Windows.Forms.PictureBox();
            this.ballPct = new System.Windows.Forms.PictureBox();
            this.ballMovementTimer = new System.Windows.Forms.Timer(this.components);
            this.ScoreLeft = new System.Windows.Forms.Label();
            this.ScoreRight = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.restartButton = new System.Windows.Forms.Button();
            this.pauseButton = new System.Windows.Forms.Button();
            this.scoreboardButton = new System.Windows.Forms.Button();
            this.playersMovementTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PaddleLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PaddleRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ballPct)).BeginInit();
            this.SuspendLayout();
            // 
            // PaddleLeft
            // 
            this.PaddleLeft.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.PaddleLeft.Location = new System.Drawing.Point(12, 140);
            this.PaddleLeft.Name = "PaddleLeft";
            this.PaddleLeft.Size = new System.Drawing.Size(30, 180);
            this.PaddleLeft.TabIndex = 0;
            this.PaddleLeft.TabStop = false;
            // 
            // PaddleRight
            // 
            this.PaddleRight.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.PaddleRight.Location = new System.Drawing.Point(790, 140);
            this.PaddleRight.Name = "PaddleRight";
            this.PaddleRight.Size = new System.Drawing.Size(30, 180);
            this.PaddleRight.TabIndex = 1;
            this.PaddleRight.TabStop = false;
            // 
            // ballPct
            // 
            this.ballPct.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ballPct.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ballPct.Location = new System.Drawing.Point(395, 220);
            this.ballPct.Name = "ballPct";
            this.ballPct.Size = new System.Drawing.Size(30, 30);
            this.ballPct.TabIndex = 2;
            this.ballPct.TabStop = false;
            // 
            // ballMovementTimer
            // 
            this.ballMovementTimer.Interval = 20;
            this.ballMovementTimer.Tick += new System.EventHandler(this.ballMovementTimer_Tick);
            // 
            // ScoreLeft
            // 
            this.ScoreLeft.AutoSize = true;
            this.ScoreLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F);
            this.ScoreLeft.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ScoreLeft.Location = new System.Drawing.Point(272, 32);
            this.ScoreLeft.Name = "ScoreLeft";
            this.ScoreLeft.Size = new System.Drawing.Size(69, 76);
            this.ScoreLeft.TabIndex = 3;
            this.ScoreLeft.Text = "0";
            // 
            // ScoreRight
            // 
            this.ScoreRight.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuBar;
            this.ScoreRight.AutoSize = true;
            this.ScoreRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F);
            this.ScoreRight.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ScoreRight.Location = new System.Drawing.Point(488, 32);
            this.ScoreRight.Name = "ScoreRight";
            this.ScoreRight.Size = new System.Drawing.Size(69, 76);
            this.ScoreRight.TabIndex = 4;
            this.ScoreRight.Text = "0";
            // 
            // startButton
            // 
            this.startButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.startButton.Location = new System.Drawing.Point(357, 375);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(92, 30);
            this.startButton.TabIndex = 5;
            this.startButton.Text = "Iniciar";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // restartButton
            // 
            this.restartButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.restartButton.Location = new System.Drawing.Point(285, 411);
            this.restartButton.Name = "restartButton";
            this.restartButton.Size = new System.Drawing.Size(107, 30);
            this.restartButton.TabIndex = 6;
            this.restartButton.Text = "Reiniciar";
            this.restartButton.UseVisualStyleBackColor = true;
            this.restartButton.Click += new System.EventHandler(this.restartButton_Click);
            // 
            // pauseButton
            // 
            this.pauseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.pauseButton.Location = new System.Drawing.Point(414, 411);
            this.pauseButton.Name = "pauseButton";
            this.pauseButton.Size = new System.Drawing.Size(107, 30);
            this.pauseButton.TabIndex = 7;
            this.pauseButton.Text = "Pausar";
            this.pauseButton.UseVisualStyleBackColor = true;
            this.pauseButton.Click += new System.EventHandler(this.pauseButton_Click);
            // 
            // scoreboardButton
            // 
            this.scoreboardButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.scoreboardButton.Location = new System.Drawing.Point(357, 32);
            this.scoreboardButton.Name = "scoreboardButton";
            this.scoreboardButton.Size = new System.Drawing.Size(107, 30);
            this.scoreboardButton.TabIndex = 9;
            this.scoreboardButton.Text = "Placar";
            this.scoreboardButton.UseVisualStyleBackColor = true;
            this.scoreboardButton.Click += new System.EventHandler(this.scoreboardButton_Click);
            // 
            // playersMovementTimer
            // 
            this.playersMovementTimer.Interval = 50;
            this.playersMovementTimer.Tick += new System.EventHandler(this.playersMovementTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(832, 453);
            this.Controls.Add(this.scoreboardButton);
            this.Controls.Add(this.pauseButton);
            this.Controls.Add(this.restartButton);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.ScoreRight);
            this.Controls.Add(this.ScoreLeft);
            this.Controls.Add(this.ballPct);
            this.Controls.Add(this.PaddleRight);
            this.Controls.Add(this.PaddleLeft);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PaddleLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PaddleRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ballPct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PaddleLeft;
        private System.Windows.Forms.PictureBox PaddleRight;
        private System.Windows.Forms.PictureBox ballPct;
        private System.Windows.Forms.Timer ballMovementTimer;
        private System.Windows.Forms.Label ScoreLeft;
        private System.Windows.Forms.Label ScoreRight;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button restartButton;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Button scoreboardButton;
        private System.Windows.Forms.Timer playersMovementTimer;
    }
}

