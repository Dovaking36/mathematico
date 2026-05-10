using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mathematico
{
    public partial class Form1 : Form
    {
        private Setka field1;
        private Setka field2;
        private MatematicoBot bot;
        private DeckStatus statusForm;
        private int currentCard;
        private int placedCount = 0;
        private bool placedOnField1;
        private bool placedOnField2;
        private readonly Random random = new Random();
        private readonly Dictionary<int, int> cards = new Dictionary<int, int>();
        

        public Form1()
        {
            InitializeComponent();
            field1 = new Setka(pictureBox1);
            field2 = new Setka(pictureBox2);

            pictureBox1.Tag = field1;
            pictureBox2.Tag = field2;

            // Создаём бота с начальной сложностью, например, 3000 симуляций
            int sims =  3000;
            bot = new MatematicoBot(simulations: sims, random: new Random());

            wire();
            NewCards();
            GetNumber();

            int simulations = 3000;
            bot = new MatematicoBot(simulations: simulations, random: new Random());
            labelStatus.Text = $"Сложность бота: {simulations} симуляций";

        }

        private void NewCards()
        {
            cards.Clear();
            for (int key = 1; key <= 13; key++)
                cards[key] = 4;
        }

        private void wire()
        {
            pictureBox1.MouseDown += PlaceNumber;
            pictureBox2.MouseDown += PlaceNumber;

            rb_PVP.Click += ChangeMode;
            rb_PVE.Click += ChangeMode;

            foreach (var con in groupBox2.Controls)
            {
                if (con is RadioButton rb)
                {
                    rb.Click += ChangeBotDif;
                }
            }
        }

        private async void PlaceNumber(object sender, MouseEventArgs e)
        {
            if (currentCard == 0) return;

            var pb = sender as PictureBox;
            Setka field = pb.Tag as Setka;

            bool isField1 = (pb == pictureBox1);

            // Блокировка повторного хода на одном поле
            if (isField1 && placedOnField1)
            {
                labelStatus.Text = "Ход другого игрока";
                return;
            }
            if (!isField1 && placedOnField2)
            {
                labelStatus.Text = "Ход другого игрока";
                return;
            }

            // В режиме PvE блокируем ручной ввод на втором поле
            if (!isField1 && rb_PVE.Checked)
            {
                labelStatus.Text = "Сейчас ходит бот, ждите";
                return;
            }

            Point cell = Setka.GetPoint(e.X, e.Y);
            if (field.TryPlaceNumber(currentCard, cell))
            {
                placedCount++;

                if (isField1)
                    placedOnField1 = true;
                else
                    placedOnField2 = true;

                labelCurrentCard.Text = currentCard.ToString();
                labelPlacedCount.Text = $"{placedCount}/50";

                // Проверка окончания игры
                if (placedCount >= 50)
                {
                    EndGame();
                    return;
                }

                // Если игра PvE и игрок только что походил на первом поле,
                // запускаем ход бота
                if (rb_PVE.Checked && placedOnField1 && !placedOnField2)
                {
                    await BotMoveAsync();
                }
                // В PvP или когда оба уже походили – выдаём новое число
                else if (placedOnField1 && placedOnField2)
                {
                    GetNumber();
                }
            }
            else
            {
                labelStatus.Text = "Эта ячейка уже занята!";
            }
        }

        private async Task BotMoveAsync()
        {
            labelStatus.Text = "Бот думает...";
            // Даём интерфейсу обновиться
            await Task.Delay(50);

            // Выполняем расчёт в фоновом потоке
            Point chosenCell = Point.Empty;
            int currentNumber = currentCard;
            int[,] botGrid = field2.Grid;   // используем новое свойство

            await Task.Run(() =>
            {
                chosenCell = bot.GetPlacement(currentNumber, botGrid);
            });

            // Размещаем число на поле бота
            bool success = field2.TryPlaceNumber(currentNumber, chosenCell);
            if (success)
            {
                placedCount++;
                placedOnField2 = true;
                labelPlacedCount.Text = $"{placedCount}/50";
                labelStatus.Text = "Бот сделал ход";
            }
            else
            {
                // Теоретически невозможная ситуация, но обработаем
                labelStatus.Text = "Ошибка хода бота";
                return;
            }

            // Проверка окончания игры
            if (placedCount >= 50)
            {
                EndGame();
                return;
            }

            // Оба поля сходили – выдаём новое число
            if (placedOnField1 && placedOnField2)
            {
                GetNumber();
            }
        }

        private void GetNumber()
        {
            if (cards.Values.All(v => v == 0))
            {
                EndGame();
                return;
            }

            int selectedKey;
            do
            {
                selectedKey = random.Next(1, 14);
            }
            while (cards[selectedKey] == 0);

            cards[selectedKey]--;
            currentCard = selectedKey;
            labelCurrentCard.Text = currentCard.ToString();

            placedOnField1 = false;
            placedOnField2 = false;
            labelStatus.Text = "";
            UpdateDeckIfStatusOpen();
        }

        private void EndGame()
        {
            currentCard = 0;
            labelCurrentCard.Text = "Game Over";

            int score1 = field1.GetTotalScore();
            int score2 = field2.GetTotalScore();

            string winner;
            if (score1 > score2)
                winner = "Поле 1 победило!";
            else if (score2 > score1)
                winner = "Поле 2 победило!";
            else
                winner = "Ничья!";

            MessageBox.Show($"Счёт поля 1: {score1}\nСчёт поля 2: {score2}\n\n{winner}",
                            "Конец игры",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            ResetGame();
        }

        private void ResetGame()
        {
            field1.Clear();
            field2.Clear();

            cards.Clear();
            NewCards();
            UpdateDeckIfStatusOpen();
            placedCount = 0;
            placedOnField1 = false;
            placedOnField2 = false;

            labelPlacedCount.Text = "0/50";
            labelStatus.Text = "Игра перезапущена!";

            GetNumber();
        }

        private void ChangeMode(object sender, EventArgs e)
        {
            var rb = sender as RadioButton;

            if (rb == rb_PVP)
            {
                groupBox2.Hide();
                labelStatus.Text = "Режим PvP";
                ResetGame();
            }
            else
            {
                groupBox2.Show();
                labelStatus.Text = "Режим PvE (бот играет за поле 2)";
                ResetGame();
            }
        }

        private void ChangeBotDif(object sender, EventArgs e)
        {
            var rb = sender as RadioButton;
            if (rb == null || rb.Tag == null) return;

            // Преобразуем Tag в число (уровень сложности)
            if (!int.TryParse(rb.Tag.ToString(), out int level)) return;

            // Определяем количество симуляций по уровню
            int simulations;
            switch (level)
            {
                case 0: simulations = 500; break;    // Очень легко
                case 1: simulations = 1000; break;   // Легко
                case 2: simulations = 2000; break;   // Средне
                case 3: simulations = 3000; break;   // Нормально
                case 4: simulations = 5000; break;   // Сложно
                case 5: simulations = 7500; break;   // Очень сложно
                case 6: simulations = 10000; break;  // Эксперт
                case 7: simulations = 15000; break;  // Максимальная
                default: simulations = 3000; break;  // По умолчанию
            }

            // Создаём нового бота с выбранной сложностью
            bot = new MatematicoBot(simulations: simulations, random: new Random());

            // Обновляем статус
            string[] difficultyNames =
            {
            "Очень легко", "Легко", "Средне", "Нормально",
            "Сложно", "Очень сложно", "Эксперт", "Максимальная"
            };

            string diffName = level >= 0 && level < difficultyNames.Length
                ? difficultyNames[level]
                : "Пользовательская";

            ResetGame();
        }

        private void правилаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var rules = new FormRules();
            rules.Show();
        }

        private void колодаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (statusForm == null || statusForm.IsDisposed)
            {
                statusForm = new DeckStatus(cards);
                statusForm.FormClosed += (s, es) => statusForm = null;
                statusForm.Show(this);
            }
            else
            {
                statusForm.UpdateCard(cards);
                statusForm.Activate();
            }
        }

        void UpdateDeckIfStatusOpen()
        {
            if (statusForm != null && !statusForm.IsDisposed)
                statusForm.UpdateCard(cards);
        }
    }
}