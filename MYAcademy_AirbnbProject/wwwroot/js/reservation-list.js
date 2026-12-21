
    document.addEventListener("DOMContentLoaded", function () {
    // ==========================================
    // REZERVASYON LİSTESİ VE FİLTRELEME
    // ==========================================

        const searchInput = document.getElementById("reservationSearch");
    const statusSelect = document.getElementById("reservationStatus");
    const paymentSelect = document.getElementById("paymentStatus");
    const citySelect = document.getElementById("cityFilter");
    const districtSelect = document.getElementById("districtFilter");
    const checkInInput = document.getElementById("filterCheckIn");
    const checkOutInput = document.getElementById("filterCheckOut");
    const clearButton = document.getElementById("clearReservationFilters");
    const tableBody = document.getElementById("reservationTableBody");
    const modal = document.getElementById("reservationDetailModal");
    const paginationInfo = document.getElementById("paginationInfo");
    const paginationButtons = document.getElementById("paginationButtons");
    const countLabel = document.getElementById("reservationCount");

    const pageSize = 8;
    let currentPage = 1;


    function normalize(value) {
            return String(value || "")
    .toLocaleLowerCase("tr-TR")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/ı/g, "i");
        }

    function getFilteredRows() {


            if (fromDate && toDate && fromDate > toDate) {
        [fromDate, toDate] = [toDate, fromDate];
            }

            return rows.filter(row => {
                const rowText = normalize(row.innerText);
    const searchMatch = !searchValue || rowText.includes(searchValue);
    const statusMatch = !statusValue || row.dataset.status === statusValue;
    const paymentMatch = !paymentValue || row.dataset.payment === paymentValue;
    const cityMatch = !cityValue || row.dataset.city === cityValue;
    const districtMatch = !districtValue || row.dataset.district === districtValue;
                const dateFromMatch = !fromDate || row.dataset.checkout > fromDate;
    const dateToMatch = !toDate || row.dataset.checkin <= toDate;

            });
        }

    function renderPagination(filteredRows) {


    const startIndex = (currentPage - 1) * pageSize;

            rows.forEach(row => {
        row.style.display = "none";
            });

        row.style.display = "";
            });

    paginationInfo.textContent = filteredRows.length
    ? `${startIndex + 1}-${endIndex} / ${filteredRows.length} rezervasyon gösteriliyor`
    : "Gösterilecek rezervasyon bulunamadı";

    countLabel.textContent = filteredRows.length;

    paginationButtons.innerHTML = "";

                const button = document.createElement("button");
    button.type = "button";

        button.classList.add("active");
                }

        currentPage = page;
    renderPagination(filteredRows);
                });

    paginationButtons.appendChild(button);
            }

        }

    function applyFilters() {
        currentPage = 1;
    renderPagination(getFilteredRows());
        }

            const selectedCity = citySelect.value;
    const options = Array.from(districtSelect.options);

                if (index === 0) return;
            });

    if (districtSelect.selectedOptions[0]?.hidden) {
        districtSelect.value = "";
            }

    applyFilters();
        });

    districtSelect.value = "";
            Array.from(districtSelect.options).forEach((option, index) => {
                if (index > 0) option.hidden = false;
            });
    applyFilters();
        });

        }

        Pending: "Bekliyor",
    Approved: "Onaylandı",
    Completed: "Tamamlandı",
    Paid: "Ödendi",
    Failed: "Başarısız",
        CreditCard: "Kredi Kartı",
    Cash: "Nakit",
    BankTransfer: "Banka Transferi"
            };

        }

    function closeDetailModal() {
        }



        });
        });


            }
        });

    document.addEventListener("keydown", function (event) {
            if (event.key === "Escape") {
        closeDetailModal();
            }
        });

    });
