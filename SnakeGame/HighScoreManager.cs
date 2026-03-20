using System.IO;

namespace SnakeGame
{
    internal class HighScoreManager
    {
        private string filePath;

        public HighScoreManager(string filePath)
        {
            this.filePath = filePath;
        }

        public int Load()
        {
            if (File.Exists(filePath))
            {
                string text = File.ReadAllText(filePath);
                int score;

                if (int.TryParse(text, out score))
                {
                    return score;
                }
            }

            return 0;
        }

        public void Save(int score)
        {
            File.WriteAllText(filePath, score.ToString());
        }
    }
}