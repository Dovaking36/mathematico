using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mathematico
{
    internal class Setka
    {
        // === Публичные статические члены (для совместимости с исходным кодом) ===
        public static int Cell_size { get; set; } = 100;
        public int[,] Grid => grid;

        // === Приватные поля ===
        private readonly PictureBox field;
        private readonly int rows = 5;
        private readonly int cols = 5;

        // Основные данные игры
        private readonly int[,] grid;           // [col, row] значения чисел (0 = пусто)
        private readonly int[] rowScores;       // очки для каждой строки (5 элементов)
        private readonly int[] colScores;       // очки для каждого столбца (5 элементов)
        private int diagScore;                  // очки для главной диагонали

        // === Конструктор ===
        public Setka(PictureBox field)
        {
            this.field = field;
            grid = new int[cols, rows];
            rowScores = new int[rows];
            colScores = new int[cols];
            diagScore = 0;

            // Подписка на события рисования
            field.Paint += DrawGrid;
            field.Paint += DrawNumbers;
        }

        // === Публичные методы (интерфейс для внешнего кода) ===
        public void PlaceNumber(int number, Point cell)
        {
            // Размещать числа можно только внутри основной сетки (0..4)
            if (cell.X < 0 || cell.X >= cols || cell.Y < 0 || cell.Y >= rows)
                return;

            grid[cell.X, cell.Y] = number;
            UpdateScores();   // пересчёт очков и перерисовка
        }
        public bool TryPlaceNumber(int number, Point cell)
        {
            if (cell.X < 0 || cell.X >= cols || cell.Y < 0 || cell.Y >= rows)
                return false;

            if (grid[cell.X, cell.Y] != 0)
                return false;

            grid[cell.X, cell.Y] = number;
            UpdateScores();
            return true;
        }
        public int GetTotalScore()
        {
            int total = 0;
            for (int i = 0; i < rows; i++) total += rowScores[i];
            for (int i = 0; i < cols; i++) total += colScores[i];
            total += diagScore;
            return total;
        }

        public int[] GetRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= rows)
                return new int[0];

            int[] result = new int[cols];
            for (int col = 0; col < cols; col++)
                result[col] = grid[col, rowIndex];
            return result;
        }

        public int[] GetCol(int colIndex)
        {
            if (colIndex < 0 || colIndex >= cols)
                return new int[0];

            int[] result = new int[rows];
            for (int row = 0; row < rows; row++)
                result[row] = grid[colIndex, row];
            return result;
        }

        public int[] GetMainDiagonal()
        {
            int size = Math.Min(rows, cols);
            int[] result = new int[size];
            for (int i = 0; i < size; i++)
                result[i] = grid[i, i];
            return result;
        }

        public static Point GetPoint(int x, int y)
        {
            int col = x / Cell_size;
            int row = y / Cell_size;
            return new Point(col, row);
        }

        // === Приватные методы рисования и подсчёта ===
        private void UpdateScores()
        {
            // Подсчёт очков для строк
            for (int row = 0; row < rows; row++)
            {
                var rowData = GetRow(row);
                rowScores[row] = ScoreCalculator.Calculate(rowData, false);
            }

            // Подсчёт очков для столбцов
            for (int col = 0; col < cols; col++)
            {
                var colData = GetCol(col);
                colScores[col] = ScoreCalculator.Calculate(colData, false);
            }

            // Подсчёт очков для главной диагонали
            var diagData = GetMainDiagonal();
            diagScore = ScoreCalculator.Calculate(diagData, true);

            // Запрос перерисовки
            field.Invalidate();
        }

        private void DrawGrid(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Pen pen = new Pen(Color.Black))
            {
                // Рисуем ячейки для основной сетки + дополнительный ряд/столбец для очков
                for (int col = 0; col <= cols; col++)      // cols+1 столбцов
                {
                    for (int row = 0; row <= rows; row++)  // rows+1 строк
                    {
                        int x = col * Cell_size;
                        int y = row * Cell_size;
                        Rectangle rect = new Rectangle(x, y, Cell_size, Cell_size);

                        // Определяем цвет фона: зелёный – основные ячейки, синий – для очков
                        bool isScoreCell = (col == cols || row == rows);
                        Brush brush = isScoreCell ? Brushes.Blue : Brushes.Green;
                        g.FillRectangle(brush, rect);
                        g.DrawRectangle(pen, rect);
                    }
                }
            }
        }

        private void DrawNumbers(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Font mainFont = new Font("Arial", 36, FontStyle.Bold))
            using (Font scoreFont = new Font("Arial", 20, FontStyle.Bold))
            {
                Brush textBrush = Brushes.White;

                // 1) Рисуем числа в основных ячейках сетки
                for (int col = 0; col < cols; col++)
                {
                    for (int row = 0; row < rows; row++)
                    {
                        int value = grid[col, row];
                        if (value != 0)
                        {
                            float x = col * Cell_size + Cell_size / 2f;
                            float y = row * Cell_size + Cell_size / 2f;
                            DrawCenteredString(g, value.ToString(), mainFont, textBrush, x, y);
                        }
                    }
                }

                // 2) Рисуем очки строк (последний столбец)
                for (int row = 0; row < rows; row++)
                {
                    int score = rowScores[row];
                    float x = cols * Cell_size + Cell_size / 2f;
                    float y = row * Cell_size + Cell_size / 2f;
                    DrawCenteredString(g, score.ToString(), scoreFont, textBrush, x, y);
                }

                // 3) Рисуем очки столбцов (последняя строка)
                for (int col = 0; col < cols; col++)
                {
                    int score = colScores[col];
                    float x = col * Cell_size + Cell_size / 2f;
                    float y = rows * Cell_size + Cell_size / 2f;
                    DrawCenteredString(g, score.ToString(), scoreFont, textBrush, x, y);
                }

                // 4) Рисуем очки диагонали (правый нижний угол)
                float diagX = cols * Cell_size + Cell_size / 2f;
                float diagY = rows * Cell_size + Cell_size / 2f;
                DrawCenteredString(g, diagScore.ToString(), scoreFont, textBrush, diagX, diagY);
            }
        }

        /// <summary>
        /// Вспомогательный метод для центрирования текста в ячейке
        /// </summary>
        private void DrawCenteredString(Graphics g, string text, Font font, Brush brush, float centerX, float centerY)
        {
            SizeF textSize = g.MeasureString(text, font);
            float drawX = centerX - textSize.Width / 2;
            float drawY = centerY - textSize.Height / 2;
            g.DrawString(text, font, brush, drawX, drawY);
        }

        public void Clear()
        {
            // Очищаем основную сетку
            for (int col = 0; col < cols; col++)
                for (int row = 0; row < rows; row++)
                    grid[col, row] = 0;

            // Пересчитываем очки (обнуляются)
            UpdateScores();
        }
    }
}

