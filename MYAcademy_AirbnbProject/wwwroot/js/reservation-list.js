
    document.addEventListener("DOMContentLoaded", function () {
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

    const rows = Array.from(tableBody.querySelectorAll("tr[data-checkin]"));

    function normalize(value) {
            return String(value || "")
    .toLocaleLowerCase("tr-TR")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/ı/g, "i");
        }

    function getFilteredRows() {
            const searchValue = normalize(searchInput.value.trim());
    const statusValue = statusSelect.value;
    const paymentValue = paymentSelect.value;
    const cityValue = citySelect.value;
    const districtValue = districtSelect.value;

    let fromDate = checkInInput.value;
    let toDate = checkOutInput.value;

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

    return searchMatch && statusMatch && paymentMatch && cityMatch && districtMatch && dateFromMatch && dateToMatch;
            });
        }

    function renderPagination(filteredRows) {
            const totalPages = Math.max(1, Math.ceil(filteredRows.length / pageSize));

            if (currentPage > totalPages) {
        currentPage = totalPages;
            }

    const startIndex = (currentPage - 1) * pageSize;
    const endIndex = Math.min(startIndex + pageSize, filteredRows.length);

            rows.forEach(row => {
        row.style.display = "none";
            });

            filteredRows.slice(startIndex, endIndex).forEach(row => {
        row.style.display = "";
            });

    paginationInfo.textContent = filteredRows.length
    ? `${startIndex + 1}-${endIndex} / ${filteredRows.length} rezervasyon gösteriliyor`
    : "Gösterilecek rezervasyon bulunamadı";

    countLabel.textContent = filteredRows.length;

    paginationButtons.innerHTML = "";

    const previousButton = document.createElement("button");
    previousButton.type = "button";
    previousButton.textContent = "‹";
    previousButton.disabled = currentPage === 1;
            previousButton.addEventListener("click", () => {currentPage--; renderPagination(filteredRows);
            });
    paginationButtons.appendChild(previousButton);

    for (let page = 1; page <= totalPages; page++) {
                const button = document.createElement("button");
    button.type = "button";
    button.textContent = page;

    if (page === currentPage) {
        button.classList.add("active");
                }

                button.addEventListener("click", () => {
        currentPage = page;
    renderPagination(filteredRows);
                });

    paginationButtons.appendChild(button);
            }

    const nextButton = document.createElement("button");
    nextButton.type = "button";
    nextButton.textContent = "›";
    nextButton.disabled = currentPage === totalPages;
            nextButton.addEventListener("click", () => {currentPage++; renderPagination(filteredRows);
            });
    paginationButtons.appendChild(nextButton);
        }

    function applyFilters() {
        currentPage = 1;
    renderPagination(getFilteredRows());
        }

    searchInput.addEventListener("input", applyFilters);
    statusSelect.addEventListener("change", applyFilters);
    paymentSelect.addEventListener("change", applyFilters);
    citySelect.addEventListener("change", function () {
            const selectedCity = citySelect.value;
    const options = Array.from(districtSelect.options);

            options.forEach((option, index) => {
                if (index === 0) return;
    option.hidden = !!selectedCity && option.dataset.city !== selectedCity;
            });

    if (districtSelect.selectedOptions[0]?.hidden) {
        districtSelect.value = "";
            }

    applyFilters();
        });
    districtSelect.addEventListener("change", applyFilters);
    checkInInput.addEventListener("change", applyFilters);
    checkOutInput.addEventListener("change", applyFilters);

    clearButton.addEventListener("click", function () {
        searchInput.value = "";
    statusSelect.value = "";
    paymentSelect.value = "";
    citySelect.value = "";
    districtSelect.value = "";
            Array.from(districtSelect.options).forEach((option, index) => {
                if (index > 0) option.hidden = false;
            });
    checkInInput.value = "";
    checkOutInput.value = "";
    applyFilters();
        });

    function setDetail(id, value) {
        document.getElementById(id).textContent = value || "Belirtilmemiş";
        }

    function translateReservationStatus(status) {
            const statuses = {
        Pending: "Bekliyor",
    Approved: "Onaylandı",
    Completed: "Tamamlandı",
    Cancelled: "İptal Edildi"
            };

    return statuses[status] || status;
        }

    function translatePaymentStatus(status) {
            const statuses = {
        Pending: "Bekliyor",
    Paid: "Ödendi",
    Failed: "Başarısız",
    Refunded: "İade Edildi"
            };

    return statuses[status] || status;
        }

    function translatePaymentMethod(method) {
            const methods = {
        CreditCard: "Kredi Kartı",
    Cash: "Nakit",
    BankTransfer: "Banka Transferi"
            };

    return methods[method] || method;
        }

    function closeDetailModal() {
        modal.classList.remove("is-open");
    modal.setAttribute("aria-hidden", "true");
        }

        document.querySelectorAll(".reservation-detail-btn").forEach(button => {
        button.addEventListener("click", function () {
            const data = this.dataset;

            setDetail("detailReservationId", "#" + data.id);
            setDetail("detailGuest", data.guest);
            setDetail("detailEmail", data.email);
            setDetail("detailHouse", data.houseTitle);
            setDetail("detailDistrict", data.district);
            setDetail("detailDates", data.checkin + " - " + data.checkout);
            setDetail("detailNights", data.nights + " gece");
            setDetail("detailGuests", data.guests + " kişi");
            setDetail("detailNightlyPrice", data.price + " ₺");
            setDetail("detailReservationStatus", translateReservationStatus(data.status));
            setDetail("detailPaymentStatus", translatePaymentStatus(data.payment));
            setDetail("detailPaymentMethod", translatePaymentMethod(data.method));
            setDetail("detailCreatedDate", data.created);
            setDetail("detailTotalPrice", data.total + " ₺");

            modal.classList.add("is-open");
            modal.setAttribute("aria-hidden", "false");
        });
        });

    document.getElementById("closeReservationDetail").addEventListener("click", closeDetailModal);
    document.getElementById("closeReservationDetailFooter").addEventListener("click", closeDetailModal);

    modal.addEventListener("click", function (event) {
            if (event.target === modal) {
        closeDetailModal();
            }
        });

    document.addEventListener("keydown", function (event) {
            if (event.key === "Escape") {
        closeDetailModal();
            }
        });

    applyFilters();
    });
