const dataElement = document.getElementById('customer-chart-data');

if (dataElement) {
    const data = JSON.parse(dataElement.textContent);

    function createBarChart(canvasId, label, values, color, formatValue) {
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
                ...(formatValue && {
                    tooltips: {
                        callbacks: {
                            label: item => `${label}: ${formatValue(item.yLabel)}`
                        }
                    }
                }),
                scales: {
                    xAxes: [{
                        gridLines: { display: false }
                    }],
                    yAxes: [{
                        ticks: {
                            beginAtZero: true,
                            maxTicksLimit: 5,
                            ...(formatValue && { callback: formatValue })
                        }
                    }]
                },
                legend: { display: false }
            }
        });
    }

    createBarChart(
        'customersChart', 'Customers', data.customers, '#0E7C7B');

    createBarChart(
        'accountsChart', 'Accounts', data.accounts, '#84A98C');

    createBarChart(
        'balancesChart', 'Total balance', data.balances, '#123B50', formatSek);
}
