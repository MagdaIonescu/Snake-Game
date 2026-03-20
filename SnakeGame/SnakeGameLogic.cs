using System;

namespace SnakeGame
{
    internal class SnakeGameLogic
    {
        public enum GameBoardFields
        {
            Free,
            Snake,
            Bonus
        }

        public enum Directions
        {
            Up,
            Down,
            Left,
            Right
        }

        public struct SnakeCoord
        {
            public int x;
            public int y;
        }

        private Random rand;

        public GameBoardFields[,] GameBoardField { get; private set; }
        public SnakeCoord[] SnakeXY { get; private set; }
        public int SnakeLength { get; private set; }
        public Directions Direction { get; private set; }

        public bool AteBonus { get; private set; }
        public bool HitWall { get; private set; }
        public bool HitSelf { get; private set; }

        public SnakeGameLogic()
        {
            rand = new Random();
            GameBoardField = new GameBoardFields[11, 11];
            SnakeXY = new SnakeCoord[100];
        }

        public void StartGame()
        {
            GameBoardField = new GameBoardFields[11, 11];
            SnakeXY = new SnakeCoord[100];

            SnakeXY[0].x = 5;
            SnakeXY[0].y = 5;
            SnakeXY[1].x = 5;
            SnakeXY[1].y = 6;
            SnakeXY[2].x = 5;
            SnakeXY[2].y = 7;

            GameBoardField[5, 5] = GameBoardFields.Snake;
            GameBoardField[5, 6] = GameBoardFields.Snake;
            GameBoardField[5, 7] = GameBoardFields.Snake;

            Direction = Directions.Up;
            SnakeLength = 3;

            AteBonus = false;
            HitWall = false;
            HitSelf = false;
        }

        public void ChangeDirection(Directions newDirection)
        {
            if (newDirection == Directions.Up && Direction != Directions.Down)
                Direction = newDirection;
            else if (newDirection == Directions.Down && Direction != Directions.Up)
                Direction = newDirection;
            else if (newDirection == Directions.Left && Direction != Directions.Right)
                Direction = newDirection;
            else if (newDirection == Directions.Right && Direction != Directions.Left)
                Direction = newDirection;
        }

        public void AddInitialBonuses(int count)
        {
            for (int i = 0; i < count; i++)
            {
                AddBonus();
            }
        }

        public SnakeCoord AddBonus()
        {
            int x, y;

            do
            {
                x = rand.Next(1, 10);
                y = rand.Next(1, 10);
            }
            while (GameBoardField[x, y] != GameBoardFields.Free);

            GameBoardField[x, y] = GameBoardFields.Bonus;

            SnakeCoord bonusCoord;
            bonusCoord.x = x;
            bonusCoord.y = y;

            return bonusCoord;
        }

        public SnakeCoord Move()
        {
            AteBonus = false;
            HitWall = false;
            HitSelf = false;

            SnakeCoord oldTail = SnakeXY[SnakeLength - 1];

            GameBoardField[oldTail.x, oldTail.y] = GameBoardFields.Free;

            for (int i = SnakeLength; i >= 1; i--)
            {
                SnakeXY[i].x = SnakeXY[i - 1].x;
                SnakeXY[i].y = SnakeXY[i - 1].y;
            }

            switch (Direction)
            {
                case Directions.Up:
                    SnakeXY[0].y--;
                    break;

                case Directions.Down:
                    SnakeXY[0].y++;
                    break;

                case Directions.Left:
                    SnakeXY[0].x--;
                    break;

                case Directions.Right:
                    SnakeXY[0].x++;
                    break;
            }

            if (SnakeXY[0].x < 1 || SnakeXY[0].x > 10 || SnakeXY[0].y < 1 || SnakeXY[0].y > 10)
            {
                HitWall = true;
                return oldTail;
            }

            if (GameBoardField[SnakeXY[0].x, SnakeXY[0].y] == GameBoardFields.Snake)
            {
                HitSelf = true;
                return oldTail;
            }

            if (GameBoardField[SnakeXY[0].x, SnakeXY[0].y] == GameBoardFields.Bonus)
            {
                GameBoardField[oldTail.x, oldTail.y] = GameBoardFields.Snake;
                SnakeLength++;
                AteBonus = true;
            }

            for (int i = 0; i < SnakeLength; i++)
            {
                GameBoardField[SnakeXY[i].x, SnakeXY[i].y] = GameBoardFields.Snake;
            }

            return oldTail;
        }
    }
}