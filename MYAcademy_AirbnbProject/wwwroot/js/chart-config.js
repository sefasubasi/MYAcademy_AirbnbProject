
document.addEventListener('DOMContentLoaded', function () {
    const revenueCanvas = document.getElementById('revenueChart');
    const reservationCanvas = document.getElementById('reservationChart');

    if (!revenueCanvas || !reservationCanvas) {
        return;
    }

    if (typeof Chart === 'undefined') {
        console.error('Chart.js yüklenemedi.');
        return;
    }

    const getJsonData = function (elementId) {
        const element = document.getElementById(elementId);

        if (!element) {
            return [];
        }

        try {
            return JSON.parse(element.textContent);
        } catch (error) {
            console.error(elementId + ' verisi okunamadı:', error);
            return [];
        }
    };

    const monthLabels = getJsonData('monthLabelsData');
    const monthlyRevenue = getJsonData('monthlyRevenueData');
    const statusLabels = getJsonData('statusLabelsData');
    const statusCounts = getJsonData('statusCountsData');

    new Chart(revenueCanvas, {
        type: 'line',
        data: {
            labels: monthLabels,
            datasets: [{
                label: 'Gelir (₺)',
                data: monthlyRevenue,
                borderColor: '#5479F7',
                backgroundColor: 'rgba(84, 121, 247, 0.12)',
                fill: true,
                tension: 0.35,
                borderWidth: 2,
                pointRadius: 4,
                pointHoverRadius: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: false
                }
            },
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });

    new Chart(reservationCanvas, {
        type: 'doughnut',
        data: {
            labels: statusLabels,
            datasets: [{
                data: statusCounts,
                backgroundColor: [
                    '#F5B544',
                    '#5479F7',
                    '#28A879',
                    '#E76B6B'
                ],
                borderWidth: 0,
                hoverOffset: 8
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: '65%',
            plugins: {
                legend: {
                    position: 'bottom'
                }
            }
        }
    });
});
