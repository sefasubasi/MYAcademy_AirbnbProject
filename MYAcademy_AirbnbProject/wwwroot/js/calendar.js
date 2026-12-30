// @ts-nocheck
(() => {
    "use strict";

    const calendarElement = document.getElementById("calView");
    if (!calendarElement) return;

    const apiUrl = calendarElement.dataset.apiUrl || "/Calendar/GetCalendarData";

    const $ = (selector, root = document) => root.querySelector(selector);
    const $$ = (selector, root = document) => [...root.querySelectorAll(selector)];

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    let current = new Date(today.getFullYear(), today.getMonth(), 1);
    let currentView = "month";

    let calendarData = {
        stats: {},
        reservations: [],
        todayReservations: [],
        upcomingReservations: []
    };

    let isLoading = false;

    const weekdays = ["Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz"];

    const monthNames = [
        "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
        "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
    ];

    const pad = value => String(value).padStart(2, "0");

    const dateKey = date =>
        `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;

    function parseDate(value) {
        if (!value) return null;

        const raw = String(value).substring(0, 10);
        const parts = raw.split("-").map(Number);

        if (parts.length !== 3 || parts.some(Number.isNaN)) {
            return null;
        }

        return new Date(parts[0], parts[1] - 1, parts[2]);
    }

    function formatDate(value) {
        const date = value instanceof Date ? value : parseDate(value);

        if (!date) return "-";

        return new Intl.DateTimeFormat("tr-TR", {
            day: "numeric",
            month: "long",
            year: "numeric"
        }).format(date);
    }

    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, char => ({
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;"
        })[char]);
    }

    function statusText(status) {
        switch (status) {
            case "Approved": return "Onaylandı";
            case "Pending": return "Beklemede";
            case "Completed": return "Tamamlandı";
            case "Cancelled": return "İptal";
            default: return status || "Bilinmiyor";
        }
    }

    function statusClass(status) {
        switch (status) {
            case "Approved": return "st-ok";
            case "Pending": return "st-wait";
            case "Completed": return "st-done";
            case "Cancelled": return "st-cancel";
            default: return "st-wait";
        }
    }

    function badgeClass(status) {
        switch (status) {
            case "Approved": return "b-ok";
            case "Pending": return "b-wait";
            case "Completed": return "b-done";
            case "Cancelled": return "b-cancel";
            default: return "b-wait";
        }
    }

    function filteredReservations() {
        const query = ($("#fSearch")?.value || "")
            .trim()
            .toLocaleLowerCase("tr-TR");

        const district = $("#fDistrict")?.value || "";
        const property = $("#fProperty")?.value || "";
        const status = $("#fStatus")?.value || "";
        const showCancelled = $("#fCancelled")?.checked || false;

        return (calendarData.reservations || []).filter(item => {
            if (!showCancelled && item.reservationStatus === "Cancelled") {
                return false;
            }

            if (district && item.districtName !== district) return false;
            if (property && item.houseId !== property) return false;
            if (status && item.reservationStatus !== status) return false;

            if (query) {
                const searchable = [
                    item.customerName,
                    item.houseTitle,
                    item.reservationId,
                    item.districtName,
                    item.cityName
                ].join(" ").toLocaleLowerCase("tr-TR");

                if (!searchable.includes(query)) return false;
            }

            return true;
        });
    }

    function populateFilters() {
        const reservations = calendarData.reservations || [];

        const districtSelect = $("#fDistrict");
        const propertySelect = $("#fProperty");
        const statusSelect = $("#fStatus");

        if (!districtSelect || !propertySelect || !statusSelect) return;

        const selectedDistrict = districtSelect.value;
        const selectedProperty = propertySelect.value;
        const selectedStatus = statusSelect.value;

        const districts = [...new Set(
            reservations
                .map(x => x.districtName)
                .filter(x => x && x !== "-")
        )].sort((a, b) => a.localeCompare(b, "tr"));

        const properties = [...new Map(
            reservations
                .filter(x => x.houseId)
                .map(x => [x.houseId, x.houseTitle || "Konaklama"])
        ).entries()];

        districtSelect.innerHTML =
            '<option value="">Tüm bölgeler</option>' +
            districts.map(x =>
                `<option value="${escapeHtml(x)}">${escapeHtml(x)}</option>`
            ).join("");

        propertySelect.innerHTML =
            '<option value="">Tüm konaklamalar</option>' +
            properties.map(([id, title]) =>
                `<option value="${escapeHtml(id)}">${escapeHtml(title)}</option>`
            ).join("");

        statusSelect.innerHTML = `
            <option value="">Tümü</option>
            <option value="Approved">Onaylandı</option>
            <option value="Pending">Beklemede</option>
            <option value="Completed">Tamamlandı</option>
            <option value="Cancelled">İptal</option>`;

        districtSelect.value = selectedDistrict;
        propertySelect.value = selectedProperty;
        statusSelect.value = selectedStatus;
    }

    function renderStats() {
        const stats = calendarData.stats || {};

        $('[data-stat="in"]').textContent = stats.todayCheckIns ?? 0;
        $('[data-stat="out"]').textContent = stats.todayCheckOuts ?? 0;
        $('[data-stat="stay"]').textContent = stats.tonightStays ?? 0;
        $('[data-stat="occ"]').textContent = `${stats.occupancyRate ?? 0}%`;
        $('[data-stat="arrivals"]').textContent = stats.monthlyCheckIns ?? 0;

        const occupancyBar = $("[data-occ-bar]");

        if (occupancyBar) {
            occupancyBar.style.width =
                `${Math.min(100, Math.max(0, stats.occupancyRate || 0))}%`;
        }

        $('[data-stat-note="occ"]').textContent =
            `${stats.occupiedHouses ?? 0} / ${stats.totalHouses ?? 0} konaklama dolu`;

        $("#todayLabel").textContent = formatDate(today);
    }

    function openReservation(reservation) {
        $("#resTitle").textContent = reservation.houseTitle || "Rezervasyon";

        $("#resSub").textContent =
            `Rezervasyon No: ${reservation.reservationId || "-"}`;

        $("#resBody").innerHTML = `
            <div class="stay-line">
                <div>
                    <span>Giriş</span>
                    <b>${escapeHtml(formatDate(reservation.checkInDate))}</b>
                </div>

                <div class="sl-mid">
                    <span>${reservation.accommodationDays ?? 0} gece</span>
                    <i></i>
                </div>

                <div class="sl-end">
                    <span>Çıkış</span>
                    <b>${escapeHtml(formatDate(reservation.checkOutDate))}</b>
                </div>
            </div>

            <div class="detail-badges">
                <span class="badge ${badgeClass(reservation.reservationStatus)}">
                    ${escapeHtml(statusText(reservation.reservationStatus))}
                </span>

                <span class="pay">
                    ${escapeHtml(reservation.paymentStatus || "Ödeme bilgisi yok")}
                </span>
            </div>

            <dl class="dl">
                <div>
                    <dt>Misafir</dt>
                    <dd>${escapeHtml(reservation.customerName)}</dd>
                </div>

                <div>
                    <dt>Konaklama</dt>
                    <dd>${escapeHtml(reservation.houseTitle)}</dd>
                </div>

                <div>
                    <dt>Bölge</dt>
                    <dd>${escapeHtml(reservation.districtName)} / ${escapeHtml(reservation.cityName)}</dd>
                </div>

                <div>
                    <dt>Misafir sayısı</dt>
                    <dd>${reservation.guestCount ?? 0}</dd>
                </div>

                <div>
                    <dt>Toplam tutar</dt>
                    <dd>
                        ${new Intl.NumberFormat("tr-TR", {
            style: "currency",
            currency: "TRY",
            maximumFractionDigits: 2
        }).format(reservation.totalPrice || 0)}
                    </dd>
                </div>

                <div>
                    <dt>Rezervasyon durumu</dt>
                    <dd>${escapeHtml(statusText(reservation.reservationStatus))}</dd>
                </div>
            </dl>`;

        $("#resToList").href = "/Reservation/ReservationList";
        $("#resToCustomer").href = "#";
        $("#resToCustomer").style.display = "none";

        showModal($("#resModal"));
    }

    function showModal(modal) {
        if (!modal) return;

        modal.classList.add("is-open");
        modal.setAttribute("aria-hidden", "false");
        document.body.classList.add("no-scroll");
    }

    function closeModal(modal) {
        if (!modal) return;

        modal.classList.remove("is-open");
        modal.setAttribute("aria-hidden", "true");
        document.body.classList.remove("no-scroll");
    }

    function renderTodayPanel() {
        const items = calendarData.todayReservations || [];

        const checkIns = items.filter(x => {
            const date = parseDate(x.checkInDate);
            return date && dateKey(date) === dateKey(today);
        });

        const checkOuts = items.filter(x => {
            const date = parseDate(x.checkOutDate);
            return date && dateKey(date) === dateKey(today);
        });

        const staying = items.filter(x => {
            const start = parseDate(x.checkInDate);
            const end = parseDate(x.checkOutDate);

            return start && end && start <= today && end > today;
        });

        const section = (title, records, type) => `
            <div class="ev-group">${title}</div>

            ${records.length
                ? records.map(item => eventRow(item, type)).join("")
                : '<div class="ev-none">Kayıt bulunmuyor.</div>'
            }`;

        $("#todayList").innerHTML =
            section("Girişler", checkIns, "in") +
            section("Çıkışlar", checkOuts, "out") +
            section("Konaklayanlar", staying, "stay");

        const upcoming = calendarData.upcomingReservations || [];

        $("#upcomingList").innerHTML = upcoming.length
            ? upcoming.map(item => eventRow(item, "in", true)).join("")
            : '<div class="ev-none">Önümüzdeki 7 gün için rezervasyon bulunmuyor.</div>';

        bindEventRows();
    }

    function eventRow(item, type, showDate = false) {
        const icon = type === "in" ? "↘" : type === "out" ? "↗" : "⌂";

        const date = type === "out"
            ? item.checkOutDate
            : item.checkInDate;

        return `
            <button type="button"
                    class="ev"
                    data-reservation-id="${escapeHtml(item.reservationId)}">

                <span class="ev-ic ${type}">${icon}</span>

                <span class="two-line">
                    <b>${escapeHtml(item.customerName || "Misafir")}</b>
                    <small>${escapeHtml(item.houseTitle || "Konaklama")}</small>
                </span>

                <span class="ev-when">
                    ${showDate
                ? escapeHtml(formatDate(date))
                : escapeHtml(
                    type === "out"
                        ? "Çıkış"
                        : type === "in"
                            ? "Giriş"
                            : "Konaklıyor"
                )
            }
                </span>
            </button>`;
    }

    function bindEventRows() {
        $$("[data-reservation-id]").forEach(button => {
            button.addEventListener("click", () => {
                const reservation = (calendarData.reservations || [])
                    .find(x =>
                        x.reservationId === button.dataset.reservationId
                    );

                if (reservation) {
                    openReservation(reservation);
                }
            });
        });
    }

    function renderMonth() {
        const year = current.getFullYear();
        const month = current.getMonth();

        const first = new Date(year, month, 1);
        const offset = (first.getDay() + 6) % 7;

        const daysInMonth = new Date(year, month + 1, 0).getDate();
        const totalCells = Math.ceil((offset + daysInMonth) / 7) * 7;

        const reservations = filteredReservations();

        let html = `
            <div class="mgrid">
                <div class="mg-head">
                    ${weekdays.map(x => `<span>${x}</span>`).join("")}
                </div>`;

        for (let start = 0; start < totalCells; start += 7) {
            html += '<div class="week"><div class="days">';

            for (let i = 0; i < 7; i++) {
                const date = new Date(year, month, start + i - offset + 1);

                const inMonth = date.getMonth() === month;
                const weekend = i >= 5;

                const todayClass =
                    dateKey(date) === dateKey(today) ? "is-today" : "";

                const dateReservations = reservations.filter(x => {
                    const checkIn = parseDate(x.checkInDate);
                    const checkOut = parseDate(x.checkOutDate);

                    return checkIn && checkOut &&
                        checkIn <= date && checkOut >= date;
                });

                html += `
                    <button type="button"
                            class="day ${inMonth ? "" : "is-out"} ${weekend ? "is-weekend" : ""} ${todayClass}"
                            data-date="${dateKey(date)}"
                            aria-label="${dateKey(date)}">

                        <span class="day-top">
                            <span class="dnum">${date.getDate()}</span>

                            <span class="dflow">
                                <span class="in">
                                    ${dateReservations.filter(x => {
                    const d = parseDate(x.checkInDate);
                    return d && dateKey(d) === dateKey(date);
                }).length || ""}
                                </span>

                                <span class="out">
                                    ${dateReservations.filter(x => {
                    const d = parseDate(x.checkOutDate);
                    return d && dateKey(d) === dateKey(date);
                }).length || ""}
                                </span>
                            </span>
                        </span>

                        <span class="day-reservations">
                            ${dateReservations.slice(0, 2).map(item => `
                                <span class="badge ${badgeClass(item.reservationStatus)}"
                                      data-reservation-id="${escapeHtml(item.reservationId)}">
                                    ${escapeHtml(item.customerName || item.houseTitle)}
                                </span>
                            `).join("")}

                            ${dateReservations.length > 2
                        ? `<span class="dmore">+${dateReservations.length - 2} daha</span>`
                        : ""
                    }
                        </span>
                    </button>`;
            }

            html += "</div></div>";
        }

        return html + "</div>";
    }

    function renderTimeline() {
        const days = new Date(
            current.getFullYear(),
            current.getMonth() + 1,
            0
        ).getDate();

        const reservations = filteredReservations().filter(item => {
            const start = parseDate(item.checkInDate);
            const end = parseDate(item.checkOutDate);

            return start && end && start <= date && end >= date;
        });


        const houses = [
            ...new Map(
                reservations.map(x => [x.houseId, x.houseTitle])
            ).entries()
        ];

        let html = `
            <div class="tl-wrap">
                <div class="tl" style="--cw:40px">
                    <div class="tl-row tl-head">
                        <div class="tl-name">Konaklama</div>
                        <div class="tl-track">`;

        for (let i = 1; i <= days; i++) {
            const date = new Date(current.getFullYear(), current.getMonth(), i);

            const weekend =
                date.getDay() === 0 || date.getDay() === 6;

            html += `
                <span class="tl-cell ${weekend ? "is-weekend" : ""} ${dateKey(date) === dateKey(today) ? "is-today" : ""}">
                    <b>${i}</b>
                    ${weekdays[(date.getDay() + 6) % 7]}
                </span>`;
        }

        html += "</div></div>";

        if (!houses.length) {
            html += `
                <div class="cal-empty">
                    Bu ay için gösterilecek rezervasyon bulunmuyor.
                </div>`;
        } else {
            houses.forEach(([houseId, title]) => {
                html += `
                    <div class="tl-row">
                        <div class="tl-name">
                            <b>${escapeHtml(title)}</b>
                            <small>Konaklama</small>
                        </div>

                        <div class="tl-track">`;

                for (let i = 1; i <= days; i++) {
                    const date = new Date(
                        current.getFullYear(),
                        current.getMonth(),
                        i
                    );

                    const weekend =
                        date.getDay() === 0 || date.getDay() === 6;

                    html += `
                        <span class="tl-cell ${weekend ? "is-weekend" : ""} ${dateKey(date) === dateKey(today) ? "is-today" : ""}"></span>`;
                }

                reservations
                    .filter(x => x.houseId === houseId)
                    .forEach(item => {
                        const checkIn = parseDate(item.checkInDate);
                        const checkOut = parseDate(item.checkOutDate);

                        if (!checkIn || !checkOut) return;

                        const visibleStart = new Date(
                            current.getFullYear(),
                            current.getMonth(),
                            1
                        );

                        const visibleEnd = new Date(
                            current.getFullYear(),
                            current.getMonth(),
                            days + 1
                        );

                        const start =
                            checkIn < visibleStart ? visibleStart : checkIn;

                        const end =
                            checkOut > visibleEnd ? visibleEnd : checkOut;

                        if (end <= start) return;

                        const left = (start.getDate() - 1) * 40;

                        const width = Math.max(
                            24,
                            Math.ceil((end - start) / 86400000) * 40 - 4
                        );

                        html += `
                            <button type="button"
                                    class="tl-bar ${statusClass(item.reservationStatus)}"
                                    style="left:${left}px;width:${width}px"
                                    data-reservation-id="${escapeHtml(item.reservationId)}">
                                <span>${escapeHtml(item.customerName)}</span>
                            </button>`;
                    });

                html += "</div></div>";
            });
        }

        return html + "</div></div>";
    }

    function renderAgenda() {
        const reservations = filteredReservations().sort((a, b) => {
            const aDate = parseDate(a.checkInDate)?.getTime() ?? 0;
            const bDate = parseDate(b.checkInDate)?.getTime() ?? 0;

            return aDate - bDate;
        });

        if (!reservations.length) {
            return `
                <div class="agenda">
                    <div class="cal-empty">
                        Bu ay için gösterilecek rezervasyon bulunmuyor.
                    </div>
                </div>`;
        }

        const monthStart = new Date(
            current.getFullYear(),
            current.getMonth(),
            1
        );

        const monthEnd = new Date(
            current.getFullYear(),
            current.getMonth() + 1,
            0
        );

        const monthReservations = reservations.filter(x => {
            const start = parseDate(x.checkInDate);
            const end = parseDate(x.checkOutDate);

            return start && end &&
                start <= monthEnd && end >= monthStart;
        });

        return `
            <div class="agenda">
                ${monthReservations.map(item => {
            const checkIn = parseDate(item.checkInDate);

            if (!checkIn) return "";

            return `
                        <div class="ag-day">
                            <div class="ag-date">
                                <b>${checkIn.getDate()}</b>
                                <small>${monthNames[checkIn.getMonth()].slice(0, 3)}</small>
                            </div>

                            <div class="ag-list">
                                <button type="button"
                                        class="ag-item"
                                        data-reservation-id="${escapeHtml(item.reservationId)}">

                                    <span class="ev-ic in">↘</span>

                                    <span class="two-line">
                                        <b>${escapeHtml(item.customerName)}</b>

                                        <small>
                                            ${escapeHtml(item.houseTitle)}
                                            · ${escapeHtml(formatDate(item.checkInDate))}
                                            – ${escapeHtml(formatDate(item.checkOutDate))}
                                        </small>
                                    </span>

                                    <span class="badge ${badgeClass(item.reservationStatus)}">
                                        ${escapeHtml(statusText(item.reservationStatus))}
                                    </span>
                                </button>
                            </div>
                        </div>`;
        }).join("")}
            </div>`;
    }

    function renderCalendar() {
        $("#monthTitle").textContent =
            `${monthNames[current.getMonth()]} ${current.getFullYear()}`;

        $("#calView").innerHTML =
            currentView === "month"
                ? renderMonth()
                : currentView === "timeline"
                    ? renderTimeline()
                    : renderAgenda();

        $$("[data-view]").forEach(button => {
            button.setAttribute(
                "aria-pressed",
                String(button.dataset.view === currentView)
            );
        });

        bindEventRows();

        $$(".day[data-date]").forEach(button => {
            button.addEventListener("click", event => {
                if (event.target.closest("[data-reservation-id]")) return;

                openDay(button.dataset.date);
            });
        });
    }

    function openDay(key) {
        const date = parseDate(key);

        if (!date) return;

        const reservations = filteredReservations().filter(item => {
            const start = parseDate(item.checkInDate);
            const end = parseDate(item.checkOutDate);

            // Giriş ve çıkış günleri dahil.
            return start && end &&
                start <= date &&
                end >= date;
        });

        $("#dayTitle").textContent = formatDate(date);
        $("#daySub").textContent =
            `${reservations.length} rezervasyon kaydı`;

        $("#dayBody").innerHTML = reservations.length
            ? reservations.map(item => {
                const checkOut = parseDate(item.checkOutDate);

                const type = checkOut &&
                    dateKey(checkOut) === key
                    ? "out"
                    : "stay";

                return eventRow(item, type);
            }).join("")
            : '<div class="cal-empty">Bu tarihte rezervasyon bulunmuyor.</div>';

        showModal($("#dayModal"));
        bindEventRows();
    }

    async function loadCalendar() {
        if (isLoading) return;

        isLoading = true;

        const monthStart = new Date(
            current.getFullYear(),
            current.getMonth(),
            1
        );

        const monthEnd = new Date(
            current.getFullYear(),
            current.getMonth() + 1,
            0
        );

        const sevenDaysLater = new Date(
            today.getFullYear(),
            today.getMonth(),
            today.getDate() + 7
        );

        const endWithUpcoming = new Date(
            Math.max(monthEnd.getTime(), sevenDaysLater.getTime())
        );

        const params = new URLSearchParams({
            startDate: dateKey(monthStart),
            endDate: dateKey(endWithUpcoming)
        });

        $("#calView").innerHTML =
            '<div class="cal-empty">Takvim yükleniyor...</div>';

        try {
            const response = await fetch(
                `${apiUrl}?${params.toString()}`,
                {
                    headers: {
                        "X-Requested-With": "XMLHttpRequest"
                    }
                }
            );

            if (!response.ok) {
                throw new Error(`Sunucu hatası: ${response.status}`);
            }

            const result = await response.json();

            if (!result.success) {
                throw new Error(
                    result.message || "Takvim verileri alınamadı."
                );
            }

            calendarData = result.data || calendarData;

            populateFilters();
            renderStats();
            renderTodayPanel();
            renderCalendar();
        }
        catch (error) {
            const errorMessage = error instanceof Error
                ? error.message
                : "Bilinmeyen bir hata oluştu.";

            console.error("Takvim verisi yüklenemedi:", error);

            $("#calView").innerHTML = `
                <div class="cal-empty">
                    Takvim verileri yüklenemedi.
                    ${escapeHtml(errorMessage)}
                </div>`;

            showToast("Takvim verileri alınırken bir hata oluştu.");
        }
        finally {
            isLoading = false;
        }
    }

    function showToast(message) {
        const toast = $("#toast");

        if (!toast) return;

        $("#toastText").textContent = message;
        toast.classList.add("is-visible");

        window.setTimeout(() => {
            toast.classList.remove("is-visible");
        }, 3000);
    }

    $("#prevMonth")?.addEventListener("click", () => {
        current = new Date(
            current.getFullYear(),
            current.getMonth() - 1,
            1
        );

        loadCalendar();
    });

    $("#nextMonth")?.addEventListener("click", () => {
        current = new Date(
            current.getFullYear(),
            current.getMonth() + 1,
            1
        );

        loadCalendar();
    });

    $("#todayBtn")?.addEventListener("click", () => {
        current = new Date(
            today.getFullYear(),
            today.getMonth(),
            1
        );

        loadCalendar();
    });

    $$("[data-view]").forEach(button => {
        button.addEventListener("click", () => {
            currentView = button.dataset.view;
            renderCalendar();
        });
    });

    [
        "#fSearch",
        "#fDistrict",
        "#fProperty",
        "#fStatus",
        "#fCancelled"
    ].forEach(selector => {
        $(selector)?.addEventListener("input", renderCalendar);
        $(selector)?.addEventListener("change", renderCalendar);
    });

    $$(".modal").forEach(modal => {
        modal.addEventListener("click", event => {
            if (
                event.target === modal ||
                event.target.closest("[data-close]")
            ) {
                closeModal(modal);
            }
        });
    });

    document.addEventListener("keydown", event => {
        if (event.key === "Escape") {
            $$(".modal.is-open").forEach(closeModal);
        }

        const activeTag = document.activeElement?.tagName || "";

        if (
            event.key === "ArrowLeft" &&
            !["INPUT", "SELECT", "TEXTAREA"].includes(activeTag)
        ) {
            current = new Date(
                current.getFullYear(),
                current.getMonth() - 1,
                1
            );

            loadCalendar();
        }

        if (
            event.key === "ArrowRight" &&
            !["INPUT", "SELECT", "TEXTAREA"].includes(activeTag)
        ) {
            current = new Date(
                current.getFullYear(),
                current.getMonth() + 1,
                1
            );

            loadCalendar();
        }
    });

    loadCalendar();
})();