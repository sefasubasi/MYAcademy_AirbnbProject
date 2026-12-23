document.addEventListener("DOMContentLoaded", () => {
    "use strict";

    const byId = (id) => document.getElementById(id);

    const formModal = byId("districtFormModal");
    const deleteModal = byId("districtDeleteModal");
    const detailModal = byId("districtDetailModal");
    const districtForm = byId("districtForm");

    let selectedDistrictId = null;
    let mapData = [];

    // -----------------------------------------
    // GENEL YARDIMCI FONKSİYONLAR
    // -----------------------------------------

    const setValue = (id, value) => {
        const element = byId(id);
        if (element) element.value = value ?? "";
    };

    const setText = (id, value) => {
        const element = byId(id);
        if (element) element.textContent = value ?? "-";
    };

    const setChecked = (id, value) => {
        const element = byId(id);
        if (element) element.checked = Boolean(value);
    };

    const formatMoney = (value) => {
        return `${Number(value ?? 0).toLocaleString("tr-TR", {
            maximumFractionDigits: 0
        })} ₺`;
    };

    // -----------------------------------------
    // YENİ BÖLGE MODALI
    // -----------------------------------------

    const openCreateModal = () => {
        if (!districtForm || !formModal) return;

        districtForm.reset();
        districtForm.action = "/District/Create";

        setValue("DistrictId", "");
        setValue("CardColor", "#C68A2D");
        setValue("FeaturedOrder", "0");
        setValue("DistrictHighlights", "");

        setChecked("IsActive", true);
        setChecked("IsFeatured", false);

        setText("districtModalTitle", "Yeni Bölge");
        setText("districtSubmitButton", "Bölgeyi Oluştur");

        formModal.classList.add("show");
    };

    const closeDistrictModal = () => {
        formModal?.classList.remove("show");
    };

    const closeDeleteModal = () => {
        deleteModal?.classList.remove("show");
    };

    const closeDetailModal = () => {
        detailModal?.classList.remove("show");
    };

    // -----------------------------------------
    // KART RESİMLERİ
    // -----------------------------------------

    document.querySelectorAll(".district-card-photo").forEach(image => {
        image.addEventListener("error", () => {
            image.style.display = "none";

            const placeholder = document.createElement("div");
            placeholder.className = "district-image-placeholder";

            placeholder.innerHTML = `
                <i class="fas fa-map-marked-alt"></i>
                <span>Görsel yüklenemedi</span>
            `;

            image.parentElement.appendChild(placeholder);
        });
    });

    // -----------------------------------------
    // BÖLGE DETAY MODALI
    // -----------------------------------------

    const showDistrictDetail = (district) => {
        if (!district || !detailModal) return;

        selectedDistrictId = district.id;

        setText(
            "detailDistrictSubtitle",
            `${district.city || ""} · ${district.name || ""}`
        );

        setText("detailDistrictName", district.name);

        setText(
            "detailDistrictStatus",
            district.active ? "● Aktif" : "● Pasif"
        );

        setText(
            "detailDistrictShortDescription",
            district.shortDescription || ""
        );

        setText("detailHouseCount", district.houses ?? 0);
        setText("detailReservationCount", district.reservations ?? 0);
        setText("detailRevenue", formatMoney(district.revenue));

        setText(
            "detailRating",
            `${Number(district.rating ?? 0).toLocaleString("tr-TR", {
                minimumFractionDigits: 1,
                maximumFractionDigits: 1
            })} (${district.reviewCount ?? 0})`
        );

        setText(
            "detailDistrictDescription",
            district.description || "Bu bölge için açıklama girilmemiş."
        );

        setText("detailTransportInfo", district.transportInfo || "-");

        setText(
            "detailDistance",
            district.distanceToCenter
                ? `${district.distanceToCenter} km`
                : "-"
        );

        setText(
            "detailAveragePrice",
            formatMoney(district.averagePrice)
        );

        setText("detailReviewCount", district.reviewCount ?? 0);

        const hero = byId("detailDistrictHero");

        if (hero) {
            hero.style.background = district.cardColor
                ? `linear-gradient(115deg, ${district.cardColor}, #26384B)`
                : "linear-gradient(115deg, #527965, #344B60)";
        }

        const highlights = byId("detailHighlights");

        if (highlights) {
            highlights.replaceChildren();

            const items = Array.isArray(district.highlights)
                ? district.highlights
                : [];

            items.forEach(item => {
                const tag = document.createElement("span");

                tag.className = "district-detail-tag";
                tag.textContent = item;

                highlights.appendChild(tag);
            });
        }

        detailModal.classList.add("show");
    };

    // -----------------------------------------
    // BÖLGE DÜZENLEME
    // -----------------------------------------

    const editDistrict = async (id) => {
        if (!districtForm || !formModal) return;

        try {
            const response = await fetch(
                `/District/GetDistrict?id=${encodeURIComponent(id)}`
            );

            if (!response.ok) {
                throw new Error("Bölge bilgileri alınamadı.");
            }

            const d = await response.json();

            districtForm.action = "/District/Update";

            const fields = {
                DistrictId: d.districtId,
                DistrictName: d.districtName,
                CityId: d.cityId,
                ShortDescription: d.shortDescription,
                ImageUrl: d.imageUrl,
                Description: d.description,
                TransportInfo: d.transportInfo,
                DistanceToCenter: d.distanceToCenter,
                Latitude: d.latitude,
                Longitude: d.longitude,
                CardColor: d.cardColor || "#C68A2D",
                FeaturedOrder: d.featuredOrder ?? 0,
                DistrictHighlights: Array.isArray(d.highlights)
                    ? d.highlights.join(", ")
                    : ""
            };

            Object.entries(fields).forEach(([fieldId, value]) => {
                setValue(fieldId, value);
            });

            setChecked("IsActive", d.isActive);
            setChecked("IsFeatured", d.isFeatured);

            setText("districtModalTitle", "Bölgeyi Düzenle");
            setText("districtSubmitButton", "Değişiklikleri Kaydet");

            formModal.classList.add("show");

        } catch (error) {
            alert(
                error instanceof Error
                    ? error.message
                    : "Beklenmeyen bir hata oluştu."
            );
        }
    };

    // -----------------------------------------
    // SİLME MODALI
    // -----------------------------------------

    const openDeleteModal = (id, name) => {
        setValue("deleteDistrictId", id);
        setText("deleteDistrictName", name);

        deleteModal?.classList.add("show");
    };

    // -----------------------------------------
    // VİTRİN DURUMU
    // -----------------------------------------

    const toggleFeatured = (id) => {
        const token =
            document.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value || "";

        const postForm = document.createElement("form");

        postForm.method = "post";
        postForm.action = "/District/ToggleFeatured";

        const idInput = document.createElement("input");

        idInput.type = "hidden";
        idInput.name = "id";
        idInput.value = id;

        const tokenInput = document.createElement("input");

        tokenInput.type = "hidden";
        tokenInput.name = "__RequestVerificationToken";
        tokenInput.value = token;

        postForm.append(idInput, tokenInput);

        document.body.appendChild(postForm);
        postForm.submit();
    };

    // -----------------------------------------
    // BUTON OLAYLARI
    // -----------------------------------------

    document.addEventListener("click", (event) => {
        const target = event.target instanceof Element
            ? event.target.closest("[data-action]")
            : null;

        if (!target) return;

        const action = target.getAttribute("data-action");
        const id = target.getAttribute("data-id");

        switch (action) {
            case "open-create":
                openCreateModal();
                break;

            case "close-district":
                closeDistrictModal();
                break;

            case "close-delete":
                closeDeleteModal();
                break;

            case "close-detail":
                closeDetailModal();
                break;

            case "show-detail": {
                const district = mapData.find(
                    item => String(item.id) === String(id)
                );

                if (district) {
                    showDistrictDetail(district);
                }

                break;
            }

            case "edit-from-detail":
                if (selectedDistrictId) {
                    closeDetailModal();
                    editDistrict(selectedDistrictId);
                }
                break;

            case "edit":
                if (id) editDistrict(id);
                break;

            case "toggle-featured":
                if (id) toggleFeatured(id);
                break;

            case "delete":
                if (id) {
                    openDeleteModal(
                        id,
                        target.getAttribute("data-name")
                    );
                }
                break;
        }
    });

    // -----------------------------------------
    // MODAL DIŞINA TIKLAYINCA KAPAT
    // -----------------------------------------

    [formModal, deleteModal, detailModal].forEach(modal => {
        modal?.addEventListener("click", (event) => {
            if (event.target !== modal) return;

            modal.classList.remove("show");
        });
    });

    // -----------------------------------------
    // ESC TUŞU İLE MODAL KAPAT
    // -----------------------------------------

    document.addEventListener("keydown", (event) => {
        if (event.key !== "Escape") return;

        closeDistrictModal();
        closeDeleteModal();
        closeDetailModal();
    });

    // -----------------------------------------
    // HIGHLIGHTS MODEL BINDING
    // -----------------------------------------

    districtForm?.addEventListener("submit", () => {
        districtForm
            .querySelectorAll(".highlight-input")
            .forEach(input => input.remove());

        const raw = byId("DistrictHighlights")?.value ?? "";

        raw.split(",")
            .map(item => item.trim())
            .filter(Boolean)
            .slice(0, 4)
            .forEach(value => {
                const input = document.createElement("input");

                input.type = "hidden";
                input.name = "Highlights";
                input.value = value;
                input.className = "highlight-input";

                districtForm.appendChild(input);
            });
    });

    // -----------------------------------------
    // KART / TABLO GÖRÜNÜMÜ
    // -----------------------------------------

    document.querySelectorAll("[data-view]").forEach(button => {
        button.addEventListener("click", () => {
            document.querySelectorAll("[data-view]").forEach(item => {
                item.classList.remove("active");
            });

            button.classList.add("active");

            const showCards =
                button.getAttribute("data-view") === "card";

            const cards = byId("districtCardGrid");
            const table = byId("districtTableWrapper");

            if (cards) {
                cards.style.display = showCards ? "grid" : "none";
            }

            if (table) {
                table.style.display = showCards ? "none" : "block";
            }
        });
    });

    // -----------------------------------------
    // ARAMA, FİLTRELEME VE SIRALAMA
    // -----------------------------------------

    const getCards = () => {
        const grid = byId("districtCardGrid");

        return grid
            ? Array.from(grid.querySelectorAll(".district-card"))
            : [];
    };

    // -----------------------------------------
    // FİLTRELEME
    // -----------------------------------------

    const filterDistricts = () => {
        const search = (byId("districtSearch")?.value ?? "")
            .trim()
            .toLocaleLowerCase("tr-TR");

        const status = byId("districtStatus")?.value ?? "";
        const featured = byId("districtFeatured")?.value ?? "";

        let visibleCount = 0;

        getCards().forEach(card => {
            const name = (card.dataset.name ?? "")
                .toLocaleLowerCase("tr-TR");

            const city = (card.dataset.city ?? "")
                .toLocaleLowerCase("tr-TR");

            const matchesSearch =
                !search || name.includes(search) || city.includes(search);

            const matchesStatus =
                !status || card.dataset.active === status;

            const matchesFeatured =
                !featured || card.dataset.featured === featured;

            const visible =
                matchesSearch && matchesStatus && matchesFeatured;

            card.style.display = visible ? "" : "none";

            if (visible) visibleCount++;
        });

        const empty = byId("districtNoResults");

        if (empty) {
            empty.style.display = visibleCount === 0 ? "block" : "none";
        }
    };

    // -----------------------------------------
    // SIRALAMA
    // -----------------------------------------

    const sortDistricts = () => {
        const grid = byId("districtCardGrid");
        const sortBy = byId("districtSort")?.value ?? "featured";

        if (!grid) return;

        const cards = getCards();

        const number = (card, key) => {
            const value = Number(card.dataset[key]);

            return Number.isFinite(value) ? value : 0;
        };

        const compareName = (a, b) =>
            (a.dataset.name ?? "").localeCompare(
                b.dataset.name ?? "",
                "tr-TR"
            );

        cards.sort((a, b) => {
            switch (sortBy) {
                case "revenue-desc":
                    return (
                        number(b, "revenue") - number(a, "revenue") ||
                        compareName(a, b)
                    );

                case "revenue-asc":
                    return (
                        number(a, "revenue") - number(b, "revenue") ||
                        compareName(a, b)
                    );

                case "houses-desc":
                    return (
                        number(b, "houses") - number(a, "houses") ||
                        compareName(a, b)
                    );

                case "rating-desc":
                    return (
                        number(b, "rating") - number(a, "rating") ||
                        compareName(a, b)
                    );

                case "name-asc":
                    return compareName(a, b);

                case "featured":
                default: {
                    const featuredA =
                        a.dataset.featured === "true" ? 0 : 1;

                    const featuredB =
                        b.dataset.featured === "true" ? 0 : 1;

                    return (
                        featuredA - featuredB ||
                        number(a, "order") - number(b, "order") ||
                        compareName(a, b)
                    );
                }
            }
        });

        cards.forEach(card => grid.appendChild(card));

        filterDistricts();
    };

    // Arama ve filtreleme olayları
    ["districtSearch", "districtStatus", "districtFeatured"].forEach(id => {
        const element = byId(id);

        element?.addEventListener("input", filterDistricts);
        element?.addEventListener("change", filterDistricts);
    });

    // Sıralama yalnızca bir kez dinlenir.
    byId("districtSort")?.addEventListener("change", sortDistricts);

    // Sayfa ilk açıldığında sıralamayı uygula.
    sortDistricts();

    // -----------------------------------------
    // LEAFLET HARİTA
    // -----------------------------------------

    const mapElement = byId("districtLeafletMap");
    const mapDataElement = byId("districtMapData");

    try {
        mapData = mapDataElement
            ? JSON.parse(mapDataElement.textContent || "[]")
            : [];
    } catch (error) {
        console.error("Bölge harita verisi okunamadı:", error);
        mapData = [];
    }

    if (mapElement && window.L) {
        const map = window.L.map(mapElement).setView(
            [40.92, 29.55],
            9
        );

        window.L.tileLayer(
            "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
            {
                maxZoom: 18,
                attribution:
                    '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
            }
        ).addTo(map);

        // Koordinat girilmemişse örnek konumlar
        const fallbackCoordinates = {
            "kadıköy": [40.990, 29.028],
            "beşiktaş": [41.043, 29.009],
            "üsküdar": [41.025, 29.015],
            "şişli": [41.060, 28.987],
            "izmit": [40.765, 29.940],
            "gebze": [40.802, 29.430],
            "kartepe": [40.704, 30.052],
            "başiskele": [40.713, 29.928]
        };

        const palette = [
            "#344B60",
            "#B36D54",
            "#D19432",
            "#477DAA",
            "#648B83",
            "#8068A8",
            "#C16C86",
            "#59866C"
        ];

        const bounds = [];

        mapData.forEach((district, index) => {
            const key = String(
                district.name ?? ""
            ).toLocaleLowerCase("tr-TR");

            let latitude = Number(district.latitude);
            let longitude = Number(district.longitude);

            if (
                !latitude ||
                !longitude ||
                Math.abs(latitude) > 90 ||
                Math.abs(longitude) > 180
            ) {
                const fallback = fallbackCoordinates[key];

                if (!fallback) return;

                [latitude, longitude] = fallback;
            }

            const color = district.active
                ? palette[index % palette.length]
                : "#A3AAB4";

            const marker = window.L.circleMarker(
                [latitude, longitude],
                {
                    radius: Math.max(
                        9,
                        Math.min(
                            18,
                            8 + Number(district.houses ?? 0)
                        )
                    ),
                    color: "#FFFFFF",
                    weight: 3,
                    fillColor: color,
                    fillOpacity: 1
                }
            ).addTo(map);

            // Yuvarlağın ortasında konaklama sayısını göster
            marker.bindTooltip(
                String(district.houses ?? 0),
                {
                    permanent: true,
                    direction: "center",
                    className: "district-marker-count",
                    opacity: 1
                }
            );

            // Haritadaki işaretçiye tıklanınca detay modalı açılır.
            marker.on("click", () => {
                showDistrictDetail(district);
            });

            bounds.push([latitude, longitude]);
        });

        if (bounds.length > 1) {
            map.fitBounds(bounds, {
                padding: [25, 25]
            });
        } else if (bounds.length === 1) {
            map.setView(bounds[0], 12);
        }

        window.setTimeout(() => {
            map.invalidateSize();
        }, 250);

    } else if (mapElement) {
        mapElement.innerHTML =
            "<div class='district-map-fallback'>Harita yüklenemedi. İnternet bağlantısını kontrol edin.</div>";
    }

});