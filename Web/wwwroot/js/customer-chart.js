const canvas = document.getElementById('customersChart');
const dataElement = document.getElementById('customer-chart-data');

if (canvas && dataElement) {
    const chartData = JSON.parse(dataElement.textContent);

    new Chart(canvas, {
        type: 'bar',
        data: {
            labels: chartData.labels,
            datasets: [{
                label: 'Customers',
                backgroundColor: 'rgba(2,117,216,1)',
                borderColor: 'rgba(2,117,216,1)',
                data: chartData.values
            }]
        },
        options: {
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
                    },
                    gridLines: { display: true }
                }]
            },
            legend: { display: false }
        }
    });
}
