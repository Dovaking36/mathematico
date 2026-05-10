using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace mathematico
{
    /// <summary>
    /// Бот, играющий в Математико по стратегии Монте-Карло.
    /// Совместим с классами Setka и ScoreCalculator.
    /// </summary>
    public class MatematicoBot
    {
        private readonly int _simulations;
        private readonly Random _rnd;
        private const int Cols = 5;
        private const int Rows = 5;
        private const int MaxNumber = 13;

        /// <param name="simulations">Число симуляций Монте-Карло на каждую клетку (≥1).</param>
        /// <param name="random">Генератор случайных чисел.</param>
        public MatematicoBot(int simulations = 5000, Random random = null)
        {
            _simulations = Math.Max(1, simulations);
            _rnd = random ?? new Random();
        }

        /// <summary>
        /// Выдаёт оптимальную клетку для размещения текущего числа.
        /// </summary>
        /// <param name="currentNumber">Выпавшее число (1..13).</param>
        /// <param name="grid">Игровое поле 5x5, индексация [col, row], 0 – пусто.</param>
        /// <returns>Координаты клетки (col, row) для размещения числа.</returns>
        public Point GetPlacement(int currentNumber, int[,] grid)
        {


            // Собираем свободные клетки и уже выставленные числа
            var emptyCells = new List<Point>();               // клетки с нулём
            var placedNumbers = new List<int>();              // все числа на доске
            for (int col = 0; col < Cols; col++)
            {
                for (int row = 0; row < Rows; row++)
                {
                    if (grid[col, row] == 0)
                        emptyCells.Add(new Point(col, row));
                    else
                        placedNumbers.Add(grid[col, row]);
                }
            }

            if (emptyCells.Count == 0)
                throw new InvalidOperationException("Нет свободных клеток для размещения числа.");

            // Вычисляем состав оставшейся колоды (52 карты, по 4 каждого номинала 1..13)
            int[] fullDeckCounts = new int[MaxNumber + 1];
            for (int i = 1; i <= MaxNumber; i++) fullDeckCounts[i] = 4;
            foreach (int n in placedNumbers) fullDeckCounts[n]--;
            fullDeckCounts[currentNumber]--;   // текущее число тоже уже “ушло” из колоды

            // Список всех оставшихся карт (будем использовать для случайных доигрываний)
            var remainingCards = new List<int>(52 - placedNumbers.Count - 1);
            for (int i = 1; i <= MaxNumber; i++)
                for (int j = 0; j < fullDeckCounts[i]; j++)
                    remainingCards.Add(i);

            int cardsToDraw = emptyCells.Count - 1;   // сколько ещё чисел будет вытянуто после текущего

            // Монте-Карло: оцениваем каждую свободную клетку
            Point bestCell = emptyCells[0];
            double bestAvgScore = double.MinValue;

            foreach (var cell in emptyCells)
            {
                double totalScore = 0.0;

                for (int sim = 0; sim < _simulations; sim++)
                {
                    // Копируем доску и ставим текущее число в тестируемую клетку
                    int[,] simGrid = (int[,])grid.Clone();
                    simGrid[cell.X, cell.Y] = currentNumber;

                    if (cardsToDraw > 0)
                    {
                        // Случайная перестановка оставшихся карт
                        var deckCopy = new List<int>(remainingCards);
                        Shuffle(deckCopy);

                        // Заполняем оставшиеся пустые клетки
                        int idx = 0;
                        for (int c = 0; c < Cols; c++)
                            for (int r = 0; r < Rows; r++)
                                if (simGrid[c, r] == 0)
                                    simGrid[c, r] = deckCopy[idx++];
                    }

                    // Считаем итоговый счёт по правилам Setka (строки, столбцы, главная диагональ)
                    totalScore += EvaluateFullGrid(simGrid);
                }

                double avg = totalScore / _simulations;
                if (avg > bestAvgScore)
                {
                    bestAvgScore = avg;
                    bestCell = cell;
                }
            }

            return bestCell;
        }

        /// <summary>
        /// Подсчитывает сумму очков для полностью заполненной сетки 5x5,
        /// используя ScoreCalculator.Calculate (как в Setka.UpdateScores).
        /// </summary>
        private int EvaluateFullGrid(int[,] grid)
        {
            int total = 0;

            // Строки
            for (int row = 0; row < Rows; row++)
            {
                int[] line = new int[Cols];
                for (int col = 0; col < Cols; col++)
                    line[col] = grid[col, row];
                total += ScoreCalculator.Calculate(line, false);
            }

            // Столбцы
            for (int col = 0; col < Cols; col++)
            {
                int[] line = new int[Rows];
                for (int row = 0; row < Rows; row++)
                    line[row] = grid[col, row];
                total += ScoreCalculator.Calculate(line, false);
            }

            // Главная диагональ
            int[] diag = new int[Cols];
            for (int i = 0; i < Cols; i++)
                diag[i] = grid[i, i];
            total += ScoreCalculator.Calculate(diag, true);

            return total;
        }

        private void Shuffle<T>(IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = _rnd.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }
    }
}