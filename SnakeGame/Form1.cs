using System;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class Snake : Form
    {
        Graphics g;

        int highScore = 0;
        HighScoreManager highScoreManager;
        SnakeGameLogic gameLogic;
        Random rand;
        int[,] bonusImageIndexes;

        public Snake()
        {
            InitializeComponent();

            this.KeyPreview = true;

            highScoreManager = new HighScoreManager("highscore.txt");
            gameLogic = new SnakeGameLogic();

            rand = new Random();
            bonusImageIndexes = new int[11, 11];
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadHighScore();
            StartGame();
        }

        private void StartGame()
        {
            gameLogic.StartGame();
            bonusImageIndexes = new int[11, 11];

            picGameBoard.Image = new Bitmap(420, 420);
            g = Graphics.FromImage(picGameBoard.Image);
            g.Clear(Color.White);

            DrawBoard();
            AddInitialBonusesWithRandomImages(4);
            DrawSnake();

            UpdateTitle();

            timer.Enabled = true;
            picGameBoard.Refresh();
            this.Focus();
        }

        private void DrawBoard()
        {
            for (int i = 0; i <= 11; i++)
            {
                g.DrawImage(imgList.Images[5], i * 35, 0);
                g.DrawImage(imgList.Images[5], i * 35, 385);
            }

            for (int i = 0; i <= 11; i++)
            {
                g.DrawImage(imgList.Images[5], 0, i * 35);
                g.DrawImage(imgList.Images[5], 385, (i - 1) * 35);
            }
        }

        private void DrawSnake()
        {
            g.DrawImage(imgList.Images[4],
                gameLogic.SnakeXY[0].x * 35,
                gameLogic.SnakeXY[0].y * 35);

            for (int i = 1; i < gameLogic.SnakeLength; i++)
            {
                g.DrawImage(imgList.Images[0],
                    gameLogic.SnakeXY[i].x * 35,
                    gameLogic.SnakeXY[i].y * 35);
            }
        }
        private void DrawBonuses()
        {
            for (int x = 1; x <= 10; x++)
            {
                for (int y = 1; y <= 10; y++)
                {
                    if (gameLogic.GameBoardField[x, y] == SnakeGameLogic.GameBoardFields.Bonus)
                    {
                        int imageIndex = bonusImageIndexes[x, y];

                        if (imageIndex == 0)
                        {
                            imageIndex = 1;
                        }

                        g.DrawImage(imgList.Images[imageIndex], x * 35, y * 35);
                    }
                }
            }
        }
        private void AddInitialBonusesWithRandomImages(int count)
        {
            for (int i = 0; i < count; i++)
            {
                AddOneBonusWithRandomImage();
            }
        }
        private void AddOneBonusWithRandomImage()
        {
            SnakeGameLogic.SnakeCoord bonusCoord = gameLogic.AddBonus();

            int imageIndex = rand.Next(1, 4);
            bonusImageIndexes[bonusCoord.x, bonusCoord.y] = imageIndex;

            g.DrawImage(imgList.Images[imageIndex], bonusCoord.x * 35, bonusCoord.y * 35);
        }
        private void frmSnake_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    gameLogic.ChangeDirection(SnakeGameLogic.Directions.Up);
                    break;

                case Keys.Down:
                    gameLogic.ChangeDirection(SnakeGameLogic.Directions.Down);
                    break;

                case Keys.Left:
                    gameLogic.ChangeDirection(SnakeGameLogic.Directions.Left);
                    break;

                case Keys.Right:
                    gameLogic.ChangeDirection(SnakeGameLogic.Directions.Right);
                    break;
            }
        }

        private void GameOver()
        {
            timer.Enabled = false;

            string message;

            if (gameLogic.SnakeLength > highScore)
            {
                highScore = gameLogic.SnakeLength;
                SaveHighScore();
                message = "GAME OVER\n\nScore: " + gameLogic.SnakeLength +
                          "\nNew High Score: " + highScore;
            }
            else
            {
                message = "GAME OVER\n\nScore: " + gameLogic.SnakeLength +
                          "\nHigh Score: " + highScore;
            }

            UpdateTitle();

            DialogResult result = MessageBox.Show(
                message + "\n\nDo you want to start a new game?",
                "Game Over",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            if (result == DialogResult.Yes)
            {
                RestartGame();
            }
            else
            {
                this.Close();
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            SnakeGameLogic.SnakeCoord oldTail = gameLogic.Move();

            if (gameLogic.HitWall || gameLogic.HitSelf)
            {
                GameOver();
                picGameBoard.Refresh();
                return;
            }

            g.Clear(Color.White);
            DrawBoard();
            DrawBonuses();

            if (gameLogic.AteBonus)
            {
                ClearOldBonusImages();

                if (gameLogic.SnakeLength < 96)
                {
                    AddOneBonusWithRandomImage();
                }

                UpdateTitle();
            }

            DrawSnake();
            picGameBoard.Refresh();
        }
        private void ClearOldBonusImages()
        {
            for (int x = 1; x <= 10; x++)
            {
                for (int y = 1; y <= 10; y++)
                {
                    if (gameLogic.GameBoardField[x, y] != SnakeGameLogic.GameBoardFields.Bonus)
                    {
                        bonusImageIndexes[x, y] = 0;
                    }
                }
            }
        }
        private void LoadHighScore()
        {
            highScore = highScoreManager.Load();
        }

        private void SaveHighScore()
        {
            highScoreManager.Save(highScore);
        }

        private void UpdateTitle()
        {
            this.Text = "Snake - Score: " + gameLogic.SnakeLength +
                        " | High Score: " + highScore;
        }

        private void RestartGame()
        {
            timer.Enabled = false;
            StartGame();
        }

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer.Enabled = !timer.Enabled;
        }
    }
}