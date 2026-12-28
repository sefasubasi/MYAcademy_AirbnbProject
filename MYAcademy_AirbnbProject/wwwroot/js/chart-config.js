
document.addEventListener('DOMContentLoaded', function () {
    const revenueCanvas = document.getElementById('revenueChart');
    const reservationCanvas = document.getElementById('reservationChart');

    if (!revenueCanvas || !reservationCanvas) return;

    if (typeof Chart === 'undefined') {
        console.error('Chart.js yüklenemedi.');
        return;
    }

    const getJsonData = function (elementId) {
        const element = document.getElementById(elementId);

        if (!element) return [];

        try {
            const data = JSON.parse(element.textContent);
            return Array.isArray(data) ? data : [];
        } catch (error) {
            console.error(elementId + ' verisi okunamadı:', error);
            return [];
        }
    };

    const formatCurrency = value =>
        new Intl.NumberFormat('tr-TR', {
            style: 'currency',
            currency: 'TRY',
            maximumFractionDigits: 0
        }).format(value);

    const monthLabels = getJsonData('monthLabelsData');
    const monthlyRevenue = getJsonData('monthlyRevenueData');
    const statusLabels = getJsonData('statusLabelsData');
    const statusCounts = getJsonData('statusCountsData');

    // Aylık gelir grafiği
    new Chart(revenueCanvas, {
        type: 'line',
        data: {
            labels: monthLabels,
            datasets: [{
                label: 'Gelir',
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
                },
                tooltip: {
                    callbacks: {
                        label: context =>
                            formatCurrency(context.parsed.y)
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: value => formatCurrency(value)
                    }
                }
            }
        }
    });

    // Rezervasyon durum grafiği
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
