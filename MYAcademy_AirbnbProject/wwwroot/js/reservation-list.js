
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
    const paginationInfo = document.getElementById("paginationInfo");
    const paginationButtons = document.getElementById("paginationButtons");
    const countLabel = document.getElementById("reservationCount");

    const pageSize = 8;
    let currentPage = 1;

    if (tableBody) {
        const rows = Array.from(
            tableBody.querySelectorAll("tr[data-checkin]")
        );

        function normalize(value) {
            return String(value || "")
                .toLocaleLowerCase("tr-TR")
                .normalize("NFD")
                .replace(/[\u0300-\u036f]/g, "")
                .replace(/ı/g, "i");
        }

        function getFilteredRows() {
            const searchValue = normalize(searchInput?.value.trim());
            const statusValue = statusSelect?.value || "";
            const paymentValue = paymentSelect?.value || "";
            const cityValue = citySelect?.value || "";
            const districtValue = districtSelect?.value || "";

            let fromDate = checkInInput?.value || "";
            let toDate = checkOutInput?.value || "";

            if (fromDate && toDate && fromDate > toDate) {
                [fromDate, toDate] = [toDate, fromDate];
            }

            return rows.filter(row => {
                const rowText = normalize(row.innerText);

                const searchMatch =
                    !searchValue || rowText.includes(searchValue);

                const statusMatch =
                    !statusValue || row.dataset.status === statusValue;

                const paymentMatch =
                    !paymentValue || row.dataset.payment === paymentValue;

                const cityMatch =
                    !cityValue || row.dataset.city === cityValue;

                const districtMatch =
                    !districtValue || row.dataset.district === districtValue;

                const dateFromMatch =
                    !fromDate || row.dataset.checkout > fromDate;

                const dateToMatch =
                    !toDate || row.dataset.checkin <= toDate;

                return searchMatch &&
                    statusMatch &&
                    paymentMatch &&
                    cityMatch &&
                    districtMatch &&
                    dateFromMatch &&
                    dateToMatch;
            });
        }

        function renderPagination(filteredRows) {
            const totalPages = Math.max(
                1,
                Math.ceil(filteredRows.length / pageSize)
            );

            currentPage = Math.min(currentPage, totalPages);

            const startIndex = (currentPage - 1) * pageSize;
            const endIndex = Math.min(
                startIndex + pageSize,
                filteredRows.length
            );

            rows.forEach(row => {
                row.style.display = "none";
            });

            filteredRows
                .slice(startIndex, endIndex)
                .forEach(row => {
                    row.style.display = "";
                });

            if (paginationInfo) {
                paginationInfo.textContent = filteredRows.length
                    ? `${startIndex + 1}-${endIndex} / ${filteredRows.length} rezervasyon gösteriliyor`
                    : "Gösterilecek rezervasyon bulunamadı";
            }

            if (countLabel) {
                countLabel.textContent = filteredRows.length;
            }

            if (!paginationButtons) return;

            paginationButtons.innerHTML = "";

            function addPageButton(label, page, disabled, active = false) {
                const button = document.createElement("button");

                button.type = "button";
                button.textContent = label;
                button.disabled = disabled;

                if (active) {
                    button.classList.add("active");
                }

                button.addEventListener("click", function () {
                    currentPage = page;
                    renderPagination(filteredRows);
                });

                paginationButtons.appendChild(button);
            }

            addPageButton("‹", currentPage - 1, currentPage === 1);

            for (let page = 1; page <= totalPages; page++) {
                addPageButton(
                    String(page),
                    page,
                    false,
                    page === currentPage
                );
            }

            addPageButton(
                "›",
                currentPage + 1,
                currentPage === totalPages
            );
        }

        function applyFilters() {
            currentPage = 1;
            renderPagination(getFilteredRows());
        }

        searchInput?.addEventListener("input", applyFilters);
        statusSelect?.addEventListener("change", applyFilters);
        paymentSelect?.addEventListener("change", applyFilters);

        citySelect?.addEventListener("change", function () {
            const selectedCity = citySelect.value;

            if (districtSelect) {
                Array.from(districtSelect.options).forEach((option, index) => {
                    if (index === 0) return;

                    option.hidden =
                        !!selectedCity &&
                        option.dataset.city !== selectedCity;
                });

                if (districtSelect.selectedOptions[0]?.hidden) {
                    districtSelect.value = "";
                }
            }

            applyFilters();
        });

        districtSelect?.addEventListener("change", applyFilters);
        checkInInput?.addEventListener("change", applyFilters);
        checkOutInput?.addEventListener("change", applyFilters);

        clearButton?.addEventListener("click", function () {
            if (searchInput) searchInput.value = "";
            if (statusSelect) statusSelect.value = "";
            if (paymentSelect) paymentSelect.value = "";
            if (citySelect) citySelect.value = "";

            if (districtSelect) {
                districtSelect.value = "";

                Array.from(districtSelect.options).forEach((option, index) => {
                    if (index > 0) option.hidden = false;
                });
            }

            if (checkInInput) checkInInput.value = "";
            if (checkOutInput) checkOutInput.value = "";

            applyFilters();
        });

        applyFilters();
    }

    // ==========================================
    // REZERVASYON DETAY MODALI
    // ==========================================

    function translateStatus(value) {
        const values = {
            Pending: "Bekliyor",
            Approved: "Onaylandı",
            Completed: "Tamamlandı",
            Cancelled: "İptal Edildi",
            Paid: "Ödendi",
            Failed: "Başarısız",
            Refunded: "İade Edildi",
            CreditCard: "Kredi Kartı",
            Cash: "Nakit",
            BankTransfer: "Banka Transferi"
        };

        return values[value] || value || "Belirtilmemiş";
    }

    let detailModal = null;

    function closeDetailModal() {
        detailModal?.remove();
        detailModal = null;
        document.body.style.overflow = "";
    }

    document.addEventListener("click", function (event) {
        const button = event.target.closest(".reservation-detail-btn");

        if (!button) return;

        const data = button.dataset;

        closeDetailModal();

        const fields = [
            ["Rezervasyon No", data.id ? `#${data.id}` : ""],
            ["Misafir", data.guest],
            ["E-posta", data.email],
            ["Konaklama", data.houseTitle],
            [
                "Şehir / İlçe",
                [data.city, data.district].filter(Boolean).join(" / ")
            ],
            [
                "Giriş - Çıkış",
                [data.checkin, data.checkout].filter(Boolean).join(" - ")
            ],
            [
                "Gece / Misafir",
                `${data.nights || "-"} gece / ${data.guests || "-"} kişi`
            ],
            ["Gecelik Ücret", data.price ? `${data.price} ₺` : ""],
            ["Toplam Ücret", data.total ? `${data.total} ₺` : ""],
            ["Rezervasyon Durumu", translateStatus(data.status)],
            ["Ödeme Durumu", translateStatus(data.payment)],
            ["Ödeme Yöntemi", translateStatus(data.method)],
            ["Oluşturulma Tarihi", data.created]
        ];

        detailModal = document.createElement("div");
        detailModal.className = "reservation-modal-backdrop is-open";
        detailModal.setAttribute("role", "dialog");
        detailModal.setAttribute("aria-modal", "true");

        const content = document.createElement("div");
        content.className = "reservation-modal";
        content.style.maxWidth = "620px";

        const header = document.createElement("div");
        header.className = "reservation-modal-head";

        const title = document.createElement("h2");
        title.textContent = "Rezervasyon Detayı";

        const closeButton = document.createElement("button");
        closeButton.type = "button";
        closeButton.className = "reservation-modal-close";
        closeButton.textContent = "×";
        closeButton.setAttribute("aria-label", "Kapat");
        closeButton.addEventListener("click", closeDetailModal);

        header.append(title, closeButton);

        const body = document.createElement("div");
        body.className = "reservation-modal-body";

        const grid = document.createElement("div");
        grid.className = "create-form-grid";

        fields.forEach(([label, value]) => {
            const item = document.createElement("div");
            item.className = "create-form-field";

            const labelElement = document.createElement("label");
            labelElement.textContent = label;

            const valueElement = document.createElement("div");
            valueElement.textContent = value || "Belirtilmemiş";
            valueElement.style.color = "#354456";
            valueElement.style.fontSize = "13px";
            valueElement.style.fontWeight = "600";

            item.append(labelElement, valueElement);
            grid.appendChild(item);
        });

        body.appendChild(grid);
        content.append(header, body);
        detailModal.appendChild(content);

        document.body.appendChild(detailModal);
        document.body.style.overflow = "hidden";

        detailModal.addEventListener("click", function (e) {
            if (e.target === detailModal) {
                closeDetailModal();
            }
        });
    });

    // ==========================================
    // YENİ REZERVASYON MODALI
    // ==========================================

    const createModal = document.getElementById("createReservationModal");
    const openCreateButton = document.getElementById("openCreateReservation");
    const closeCreateButton = document.getElementById("closeCreateReservation");
    const cancelCreateButton = document.getElementById("cancelCreateReservation");
    const createForm = document.getElementById("createReservationForm");

    const houseSelect = document.getElementById("createHouseId");
    const createCheckIn = document.getElementById("createCheckIn");
    const createCheckOut = document.getElementById("createCheckOut");
    const totalPriceElement = document.getElementById("createTotalPrice");
    const totalNightElement = document.getElementById("createTotalNight");

    if (createModal && openCreateButton && createForm) {
        const today = new Date();

        const todayString = [
            today.getFullYear(),
            String(today.getMonth() + 1).padStart(2, "0"),
            String(today.getDate()).padStart(2, "0")
        ].join("-");

        if (createCheckIn) {
            createCheckIn.min = todayString;
        }

        if (createCheckOut) {
            createCheckOut.min = todayString;
        }

        function calculateTotalPrice() {
            if (
                !houseSelect ||
                !createCheckIn ||
                !createCheckOut ||
                !totalPriceElement ||
                !totalNightElement
            ) {
                return;
            }

            const selectedOption =
                houseSelect.options[houseSelect.selectedIndex];

            const pricePerNight = parseFloat(
                selectedOption?.dataset.price || "0"
            );

            const checkIn = createCheckIn.value;
            const checkOut = createCheckOut.value;

            if (!houseSelect.value || !checkIn || !checkOut || pricePerNight <= 0) {
                totalPriceElement.textContent = "0 ₺";
                totalNightElement.textContent = "Konaklama ve tarihleri seçin";
                return;
            }

            const startDate = new Date(checkIn + "T00:00:00");
            const endDate = new Date(checkOut + "T00:00:00");

            const nightCount = Math.round(
                (endDate - startDate) / 86400000
            );

            if (nightCount <= 0) {
                totalPriceElement.textContent = "0 ₺";
                totalNightElement.textContent = "Çıkış tarihi girişten sonra olmalı";
                return;
            }

            const totalPrice = pricePerNight * nightCount;

            totalPriceElement.textContent =
                totalPrice.toLocaleString("tr-TR") + " ₺";

            totalNightElement.textContent =
                `${nightCount} gece × ${pricePerNight.toLocaleString("tr-TR")} ₺`;
        }

        houseSelect?.addEventListener("change", calculateTotalPrice);
        createCheckIn?.addEventListener("change", calculateTotalPrice);
        createCheckOut?.addEventListener("change", calculateTotalPrice);

        function openCreateModal() {
            createModal.classList.add("is-open");
            createModal.setAttribute("aria-hidden", "false");

            document.body.style.overflow = "hidden";

            calculateTotalPrice();
        }

        function closeCreateModal() {
            createModal.classList.remove("is-open");
            createModal.setAttribute("aria-hidden", "true");

            document.body.style.overflow = "";
        }

        openCreateButton.addEventListener("click", openCreateModal);

        closeCreateButton?.addEventListener(
            "click",
            closeCreateModal
        );

        cancelCreateButton?.addEventListener(
            "click",
            closeCreateModal
        );

        createModal.addEventListener("click", function (event) {
            if (event.target === createModal) {
                closeCreateModal();
            }
        });

        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape") {
                if (createModal.classList.contains("is-open")) {
                    closeCreateModal();
                }

                if (detailModal) {
                    closeDetailModal();
                }
            }
        });

        createCheckIn?.addEventListener("change", function () {
            if (!createCheckOut) return;

            createCheckOut.min =
                createCheckIn.value || todayString;

            if (
                createCheckOut.value &&
                createCheckOut.value <= createCheckIn.value
            ) {
                createCheckOut.value = "";
            }

            calculateTotalPrice();
        });

        createForm.addEventListener("submit", function (event) {
            if (!createForm.checkValidity()) {
                event.preventDefault();
                createForm.reportValidity();
                return;
            }

            if (
                createCheckIn &&
                createCheckOut &&
                createCheckOut.value <= createCheckIn.value
            ) {
                event.preventDefault();

                alert(
                    "Çıkış tarihi, giriş tarihinden sonra olmalıdır."
                );
            }
        });
    }
});
