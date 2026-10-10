const dataElement = document.getElementById('customer-chart-data');

if (dataElement) {
    const data = JSON.parse(dataElement.textContent);

    function createBarChart(canvasId, label, values, color) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;

        new Chart(canvas, {
            type: 'bar',
            data: {
                labels: data.labels,
                datasets: [{
                    label: label,
                    data: values,
                    backgroundColor: color,
                    borderColor: color
                }]
            },
            options: {
                onClick: function (event) {
                const bars = this.getElementAtEvent(event);
                if (!bars.length) return;

                const country = this.data.labels[bars[0]._index];

                window.location.href =
                    '/Customers/TopByCountry?country=' +
                    encodeURIComponent(country);
},
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    xAxes: [{
                        gridLines: { display: false }
                    }],
                    yAxes: [{
                        ticks: {
                            beginAtZero: true,
                            maxTicksLimit: 5
                        }
                    }]
                },
                legend: { display: false }
            }
        });
    }

    createBarChart(
        'customersChart', 'Customers', data.customers, '#0275d8');

    createBarChart(
        'accountsChart', 'Accounts', data.accounts, '#198754');

    createBarChart(
        'balancesChart', 'Total balance', data.balances, '#ffc107');
}