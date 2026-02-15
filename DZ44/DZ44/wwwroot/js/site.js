document.querySelectorAll('#nameSearch, #positionSearch, #sortSelect')
    .forEach(el => {
        el.addEventListener('change', loadData);
        el.addEventListener('keyup', loadData);
    });

function loadData() {
    const name = document.getElementById('nameSearch').value;
    const position = document.getElementById('positionSearch').value;
    const sort = document.getElementById('sortSelect').value;

    fetch(`/Users/Index?name=${name}&position=${position}&sort=${sort}`)
        .then(r => r.text())
        .then(html => {
            const parser = new DOMParser();
            const doc = parser.parseFromString(html, 'text/html');
            document.getElementById('usersTable').innerHTML =
                doc.getElementById('usersTable').innerHTML;
        });
}
