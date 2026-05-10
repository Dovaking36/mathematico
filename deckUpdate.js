function updateDeck(jsonStr) {
    var data = JSON.parse(jsonStr);
    var tbody = document.getElementById('deckBody');
    tbody.innerHTML = '';
    var total = 0;
    data.forEach(function(item) {
        total += item.count;
        var row = '<tr>' +
            '<td>' + item.number + '</td>' +
            '<td style="color:' + item.color + '; font-weight:bold;">' + item.count + '</td>' +
            '<td>' + (item.count === 0 ? '❌' : (item.count <= 2 ? '⚠️' : '✅')) + '</td>' +
            '</tr>';
        tbody.innerHTML += row;
    });
    document.getElementById('totalCards').innerText = total;
}