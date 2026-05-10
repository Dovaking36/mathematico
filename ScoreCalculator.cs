using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathematico
{
    /// <summary>
    /// Вычисляет очки для комбинаций чисел (правила игры Yahtzee / покер на костях)
    /// </summary>
    internal static class ScoreCalculator
    {
        /// <summary>
        /// Рассчитывает очки для массива чисел
        /// </summary>
        /// <param name="numbers">Массив чисел (0 означает пустую ячейку)</param>
        /// <param name="isDiagonal">Если true, используются повышенные очки для диагонали</param>
        /// <returns>Количество очков</returns>
        public static int Calculate(int[] numbers, bool isDiagonal = false)
        {
            var nonZero = numbers.Where(n => n != 0).ToArray();
            int count = nonZero.Length;

            if (count == 0) return 0;

            // Группировка чисел
            var groups = nonZero
                .GroupBy(n => n)
                .Select(g => new { Value = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();

            // ---- Специальные комбинации, возможные только при заполненных 5 ячейках ----
            if (count == 5)
            {
                var sorted = nonZero.OrderBy(n => n).ToArray();

                // 1) Четыре единицы (1,1,1,1,любое число)
                if (groups.Count == 2 && groups[0].Value == 1 && groups[0].Count == 4)
                    return isDiagonal ? 210 : 200;

                // 2) Каре (4 одинаковых) – если не сработала предыдущая проверка
                if (groups[0].Count >= 4)
                    return isDiagonal ? 170 : 160;

                // 3) Фулл-хаус (3+2)
                if (groups.Count == 2 && groups[0].Count == 3 && groups[1].Count == 2)
                {
                    int triple = groups[0].Value;
                    int pair = groups[1].Value;
                    // Особый фулл-хаус с 1 и 13
                    if ((triple == 1 && pair == 13) || (triple == 13 && pair == 1))
                        return isDiagonal ? 110 : 100;
                    return isDiagonal ? 90 : 80;
                }

                // 4) Специальный набор {1,10,11,12,13}
                var specialSet = new HashSet<int> { 1, 10, 11, 12, 13 };
                if (new HashSet<int>(nonZero).SetEquals(specialSet))
                    return isDiagonal ? 160 : 150;

                // 5) Стрит (5 последовательных чисел)
                bool isStraight = true;
                for (int i = 0; i < 4; i++)
                    if (sorted[i + 1] != sorted[i] + 1) { isStraight = false; break; }
                if (isStraight)
                    return isDiagonal ? 60 : 50;
            }

            // ---- Общие комбинации для любого количества ячеек (2-5) ----
            // Каре (4 одинаковых) – если ещё не обработано
            if (groups[0].Count == 4)
                return isDiagonal ? 170 : 160;

            // Тройка (3 одинаковых)
            if (groups[0].Count == 3)
                return isDiagonal ? 50 : 40;

            // Две пары (2+2)
            if (groups.Count >= 2 && groups[0].Count == 2 && groups[1].Count == 2)
                return isDiagonal ? 30 : 20;

            // Одна пара
            if (groups[0].Count == 2)
                return isDiagonal ? 20 : 10;

            return 0;
        }
    }
}
