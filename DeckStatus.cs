using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace mathematico
{
    public partial class DeckStatus : Form
    {
        private Dictionary<int, int> cards;
        private bool docReady = false;

        public DeckStatus(Dictionary<int, int> cards)
        {
            InitializeComponent();
            this.cards = cards;
            LoadInitialHtml();
            webBrowser1.DocumentCompleted += (s, e) =>
            {
                docReady = true;
                UpdateDisplay(); // первичное отображение
            };
        }

        public void UpdateCard(Dictionary<int, int> newCards)
        {
            cards = newCards;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (!docReady || webBrowser1.Document == null)
                return;

            string json = "[" + string.Join(",",
                cards.Select(kvp =>
                {
                    string color = kvp.Value == 0 ? "red" : (kvp.Value <= 2 ? "orange" : "green");
                    return "{" +
                           $"\"number\":{kvp.Key}," +
                           $"\"count\":{kvp.Value}," +
                           $"\"color\":\"{color}\"" +
                           "}";
                })
            ) + "]";

            webBrowser1.Document.InvokeScript("updateDeck", new object[] { json });
        }

        private void LoadInitialHtml()
        {
            string html = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta http-equiv='X-UA-Compatible' content='IE=edge'>  <!-- ← включает современный режим IE11 -->
    <style>
        body { font-family: 'Segoe UI', Arial, sans-serif; padding: 10px; background: #f8f9fa; margin:0; }
        .container { background: white; padding: 15px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        h2 { text-align: center; color: #2c3e50; }
        .total { background: #3498db; color: white; padding: 8px; text-align: center; border-radius: 4px; font-weight: bold; margin-bottom: 15px; }
        table { width: 100%; border-collapse: collapse; }
        th, td { border: 1px solid #ddd; padding: 6px; text-align: center; }
        th { background: #3498db; color: white; }
        tr:nth-child(even) { background: #f2f2f2; }
        .legend { margin-top: 10px; font-size: 11px; color: #666; text-align: center; }
    </style>
    <script type='text/javascript'>
        function updateDeck(jsonStr) {
            try {
                var data = JSON.parse(jsonStr);
                var tbody = document.getElementById('deckBody');
                tbody.innerHTML = '';
                var total = 0;
                data.forEach(function(item) {
                    total += item.count;
                    var row = '<tr>' +
                        '<td>' + item.number + '</td>' +
                        '<td style=""color:' + item.color + '; font-weight:bold;"">' + item.count + '</td>' +
                        '<td>' + (item.count === 0 ? '❌' : (item.count <= 2 ? '⚠️' : '✅')) + '</td>' +
                        '</tr>';
                    tbody.innerHTML += row;
                });
                document.getElementById('totalCards').innerText = total;
            } catch (e) {
                document.getElementById('totalCards').innerText = 'Ошибка: ' + e.message;
            }
        }
    </script>
</head>
<body>
    <div class='container'>
        <h2>🃏 Остаток колоды</h2>
        <div class='total'>Осталось карт: <strong id='totalCards'>0</strong> из 52</div>
        <table>
            <thead><tr><th>Число</th><th>Количество</th><th>Статус</th></tr></thead>
            <tbody id='deckBody'></tbody>
        </table>
        <div class='legend'>✅ 3-4 шт. | ⚠️ 1-2 шт. | ❌ 0 шт.</div>
    </div>
</body>
</html>";

            webBrowser1.DocumentText = html;
        }
    }
}