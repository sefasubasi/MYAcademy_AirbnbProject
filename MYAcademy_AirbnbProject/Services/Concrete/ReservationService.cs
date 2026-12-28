using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using MYAcademy_AirbnbProject.Entities;
using Microsoft.Extensions.Options;
using AutoMapper;
using MongoDB.Bson;
using System.Text.RegularExpressions;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<City> _cityCollection;
        private readonly IMapper _mapper;

        public ReservationService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);

            _mapper = mapper;
        }


        private static string GetCancellationPaymentStatus(string currentPaymentStatus)
        {
            return currentPaymentStatus switch
            {
                "Paid" => "Refunded",
                "Pending" => "Failed",
                "Failed" => "Failed",
                "Refunded" => "Refunded",
                _ => "Failed"
            };
        }

        public async Task CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var house = await ValidateReservationAsync(createReservationDto);
            var nightCount = (createReservationDto.CheckOutDate.Date - createReservationDto.CheckInDate.Date).Days;
            var reservation = _mapper.Map<Reservation>(createReservationDto);

            reservation.PricePerNight = house.PricePerNight;
            reservation.TotalPrice = house.PricePerNight * nightCount;
            reservation.ReservationStatus = "Pending";
            reservation.PaymentStatus = "Pending";
            reservation.CreatedDate = DateTime.UtcNow;

            await _reservationCollection.InsertOneAsync(reservation);
        }

        public async Task DeleteReservationAsync(string id)
        {
            var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            if (reservation == null)
                throw new Exception("Rezervasyon bulunamadı.");

            if (reservation.ReservationStatus == "Completed")
                throw new Exception("Tamamlanmış rezervasyon iptal edilemez.");

            if (reservation.ReservationStatus == "Cancelled")
                throw new Exception("Rezervasyon zaten iptal edilmiş.");

            reservation.ReservationStatus = "Cancelled";
            reservation.CancelledDate = DateTime.UtcNow;
            reservation.PaymentStatus = GetCancellationPaymentStatus(reservation.PaymentStatus);

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == id, reservation);
        }


        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var users = await _appUserCollection.Find(x => true).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var districts = await _districtCollection.Find(x => true).ToListAsync();
            var cities = await _cityCollection.Find(x => true).ToListAsync();

            var cityDictionary = cities.ToDictionary(x => x.CityId);
            var result = _mapper.Map<List<ResultReservationDto>>(reservations);

            foreach (var reservation in result)
            {
                var user = users.FirstOrDefault(x => string.Equals(x.AppUserId?.Trim(), reservation.AppUserId?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (user != null)
                {
                    reservation.GuestName = $"{user.FirstName} {user.LastName}".Trim();
                    reservation.GuestEmail = user.Email;
                }
                else
                {
                    reservation.GuestName = "Misafir bulunamadı";
                    reservation.GuestEmail = reservation.AppUserId;
                }

                var house = houses.FirstOrDefault(x =>
                    string.Equals(x.HouseId?.Trim(), reservation.HouseId?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (house != null)
                {
                    reservation.HouseTitle = house.Title;
                    var district = districts.FirstOrDefault(x => string.Equals(x.DistrictId?.Trim(), house.DistrictId?.Trim(), StringComparison.OrdinalIgnoreCase));
                    reservation.DistrictName = district?.DistrictName ?? "İlçe bilgisi bulunamadı";
                }
                if (cityDictionary.TryGetValue(house.CityId, out var city))
                {
                    reservation.CityName = city.CityName;
                }
                else
                {
                    reservation.HouseTitle = "Konaklama bulunamadı";
                    reservation.DistrictName = "-";
                }

                reservation.NightCount = (reservation.CheckOutDate.Date - reservation.CheckInDate.Date).Days;
            }

            return result;
        }


        public async Task<GetByIdReservationDto> GetByIdReservationAsync(string id)
        {
            var value = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            return _mapper.Map<GetByIdReservationDto>(value);
        }

        public async Task UpdateReservationAsync(UpdateReservationDto updateReservationDto)
        {
            var existingReservation = await _reservationCollection.Find(x => x.ReservationId == updateReservationDto.ReservationId).FirstOrDefaultAsync();

            if (existingReservation == null)
                throw new Exception("Güncellenecek rezervasyon bulunamadı.");

            var createDto = _mapper.Map<CreateReservationDto>(updateReservationDto);
            var house = await ValidateReservationAsync(createDto, updateReservationDto.ReservationId);
            var nightCount = (createDto.CheckOutDate.Date - createDto.CheckInDate.Date).Days;

            existingReservation.HouseId = createDto.HouseId;
            existingReservation.AppUserId = createDto.AppUserId;
            existingReservation.CheckInDate = createDto.CheckInDate;
            existingReservation.CheckOutDate = createDto.CheckOutDate;
            existingReservation.GuestCount = createDto.GuestCount;
            existingReservation.PricePerNight = house.PricePerNight;
            existingReservation.TotalPrice = house.PricePerNight * nightCount;
            existingReservation.PaymentMethod = createDto.PaymentMethod;

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == updateReservationDto.ReservationId, existingReservation);
        }

        public async Task UpdateReservationStatusAsync(string id, string status)
        {
            var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            if (reservation == null)
                throw new Exception("Rezervasyon bulunamadı.");

            var validStatuses = new[] { "Pending", "Approved", "Completed", "Cancelled" };

            if (!validStatuses.Contains(status))
                throw new Exception("Geçersiz rezervasyon durumu.");

            reservation.ReservationStatus = status;

            if (status == "Cancelled")
            {
                reservation.CancelledDate = DateTime.UtcNow;
                reservation.PaymentStatus = GetCancellationPaymentStatus(reservation.PaymentStatus);
            }

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == id,reservation);
        }

        public async Task UpdateReservationDetailsAsync(string id, string status, string paymentStatus)
        {
            var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            if (reservation == null)
                throw new Exception("Rezervasyon bulunamadı.");

            var validStatuses = new[] { "Pending", "Approved", "Completed", "Cancelled" };
            var validPaymentStatuses = new[] { "Pending", "Paid", "Failed", "Refunded" };

            if (!validStatuses.Contains(status))
                throw new Exception("Geçersiz rezervasyon durumu.");

            if (!validPaymentStatuses.Contains(paymentStatus))
                throw new Exception("Geçersiz ödeme durumu.");

            reservation.ReservationStatus = status;

            if (status == "Cancelled")
            {
                reservation.CancelledDate = DateTime.UtcNow;
                reservation.PaymentStatus = GetCancellationPaymentStatus(reservation.PaymentStatus);
            }
            else
            {
                reservation.PaymentStatus = paymentStatus;
            }

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == id,reservation);
        }

        private async Task<House> ValidateReservationAsync(CreateReservationDto dto, string reservationId = null)
        {
            if (dto.CheckInDate.Date < DateTime.Today)
                throw new Exception("Geçmiş tarih için rezervasyon yapılamaz.");

            if (dto.CheckOutDate.Date <= dto.CheckInDate.Date)
                throw new Exception("Çıkış tarihi, giriş tarihinden sonra olmalıdır.");

            if (dto.GuestCount <= 0)
                throw new Exception("Misafir sayısı en az 1 olmalıdır.");

            var house = await _houseCollection.Find(x => x.HouseId == dto.HouseId).FirstOrDefaultAsync();

            if (house == null)
                throw new Exception("Rezervasyon yapılacak ev bulunamadı.");

            if (dto.GuestCount > house.GuestCapacity)
                throw new Exception("Misafir sayısı evin kapasitesini aşamaz.");

            var overlappingReservation = await _reservationCollection.Find(x => x.HouseId == dto.HouseId && x.ReservationStatus != "Cancelled" && x.CheckInDate < dto.CheckOutDate && x.CheckOutDate > dto.CheckInDate && x.ReservationId != reservationId).FirstOrDefaultAsync();

            if (overlappingReservation != null)
                throw new Exception("Seçilen tarihlerde ev başka bir rezervasyona sahip.");

            return house;
        }

        public async Task<ReservationCreateOptionsDto> GetReservationCreateOptionsAsync()
        {
            var houses = await _houseCollection.Find(x => x.IsActive && x.IsPublished).ToListAsync();
            var users = await _appUserCollection.Find(x => x.IsActive).ToListAsync();

            return new ReservationCreateOptionsDto
            {
                Houses = houses.Select(x => new ReservationOptionDto
                {
                    Id = x.HouseId,
                    Name = x.Title,
                    PricePerNight = x.PricePerNight
                }).ToList(),

                Users = users.Select(x => new ReservationOptionDto
                {
                    Id = x.AppUserId,
                    Name = $"{x.FirstName} {x.LastName} - {x.Email}"
                }).ToList()
            };
        }

        public async Task UpdatePaymentStatusAsync(string id, string paymentStatus)
        {
            var filter = Builders<Reservation>.Filter.Eq(x => x.ReservationId, id);
            var update = Builders<Reservation>.Update.Set(x => x.PaymentStatus, paymentStatus);

            await _reservationCollection.UpdateOneAsync(filter, update);
        }

        public async Task<List<ResultReservationDto>> GetCancellationRequestsAsync()
        {
            var reservations = await GetAllReservationsAsync();
            return reservations.Where(x => x.CancellationStatus == "Pending").OrderByDescending(x => x.CancellationRequestedDate).ToList();
        }

        public async Task ApproveCancellationRequestAsync(string id)
        {
            var filter = Builders<Reservation>.Filter.And(
                Builders<Reservation>.Filter.Eq(x => x.ReservationId, id),
                Builders<Reservation>.Filter.Eq(x => x.CancellationStatus, "Pending"),
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, "Completed"),
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, "Cancelled")
            );

            var reservation = await _reservationCollection.Find(filter).FirstOrDefaultAsync();

            if (reservation == null)
                throw new Exception("İptal talebi bulunamadı veya işlem yapılamıyor.");

            var update = Builders<Reservation>.Update
                .Set(x => x.CancellationStatus, "Approved")
                .Set(x => x.ReservationStatus, "Cancelled")
                .Set(x => x.PaymentStatus, GetCancellationPaymentStatus(reservation.PaymentStatus))
                .Set(x => x.CancellationReviewedDate, DateTime.UtcNow)
                .Set(x => x.CancelledDate, DateTime.UtcNow);

            var result = await _reservationCollection.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
                throw new Exception("İptal talebi bulunamadı veya işlem yapılamıyor.");
        }

        public async Task RejectCancellationRequestAsync(string id)
        {
            var filter = Builders<Reservation>.Filter.And(
                Builders<Reservation>.Filter.Eq(x => x.ReservationId, id),
                Builders<Reservation>.Filter.Eq(x => x.CancellationStatus, "Pending"),
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, "Completed"),
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, "Cancelled")
            );

            var update = Builders<Reservation>.Update.Set(x => x.CancellationStatus, "Rejected").Set(x => x.CancellationReviewedDate, DateTime.UtcNow);

            var result = await _reservationCollection.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
                throw new Exception("İptal talebi bulunamadı veya işlem yapılamıyor.");
        }

        public async Task<List<ResultReservationDto>> GetCancelledReservationsAsync()
        {
            var reservations = await GetAllReservationsAsync();

            return reservations.Where(x => x.ReservationStatus == "Cancelled").OrderByDescending(x => x.CancelledDate).ToList();
        }

        public async Task PermanentlyDeleteCancelledReservationAsync(string id)
        {
            var filter = Builders<Reservation>.Filter.And(
                Builders<Reservation>.Filter.Eq(x => x.ReservationId, id),
                Builders<Reservation>.Filter.Eq(x => x.ReservationStatus, "Cancelled")
            );

            var result = await _reservationCollection.DeleteOneAsync(filter);

            if (result.DeletedCount == 0)
                throw new Exception("İptal edilmiş rezervasyon bulunamadı.");
        }

        public async Task RestoreCancelledReservationAsync(string id)
        {
            var reservation = await _reservationCollection
                .Find(x => x.ReservationId == id)
                .FirstOrDefaultAsync();

            if (reservation == null)
                throw new Exception("Rezervasyon bulunamadı.");

            if (reservation.ReservationStatus != "Cancelled")
                throw new Exception("Bu rezervasyon iptal edilmiş durumda değil.");

            if (reservation.CheckInDate.Date < DateTime.Today)
                throw new Exception("Geçmiş tarihli rezervasyon yeniden aktifleştirilemez.");

            if (reservation.CheckOutDate.Date <= DateTime.Today)
                throw new Exception("Konaklama tarihi sona ermiş rezervasyon aktifleştirilemez.");

            var house = await _houseCollection
                .Find(x => x.HouseId == reservation.HouseId)
                .FirstOrDefaultAsync();

            if (house == null || !house.IsActive || !house.IsPublished)
                throw new Exception("Konaklama artık aktif veya yayında değil.");

            if (reservation.GuestCount > house.GuestCapacity)
                throw new Exception("Misafir sayısı konaklama kapasitesini aşıyor.");

            var overlappingReservation = await _reservationCollection.Find(x =>
                x.HouseId == reservation.HouseId &&
                x.ReservationId != reservation.ReservationId &&
                x.ReservationStatus != "Cancelled" &&
                x.CheckInDate < reservation.CheckOutDate &&
                x.CheckOutDate > reservation.CheckInDate
            ).FirstOrDefaultAsync();

            if (overlappingReservation != null)
                throw new Exception("Bu tarihlerde konaklama başka bir rezervasyona ayrılmış.");

            reservation.ReservationStatus = "Pending";
            reservation.CancelledDate = null;

            await _reservationCollection.ReplaceOneAsync( x => x.ReservationId == id,reservation);
        }

        public async Task CreateGuestReservationAsync(CreateGuestReservationDto dto)
        {
            // E-posta kontrolü
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("E-posta adresi zorunludur.");

            // Rezervasyon bilgilerini mevcut doğrulama metoduna gönderiyoruz.
            var validationDto = new CreateReservationDto
            {
                HouseId = dto.HouseId,
                AppUserId = string.Empty,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                GuestCount = dto.GuestCount,
                PaymentMethod = dto.PaymentMethod
            };

            // Ev ve rezervasyon uygunluğunu kontrol et.
            var house = await ValidateReservationAsync(validationDto);

            if (!house.IsActive || !house.IsPublished)
                throw new Exception("Bu konaklama şu anda rezervasyona açık değil.");

            // E-posta adresini normalize et.
            var email = dto.Email.Trim();

            var emailFilter = Builders<AppUser>.Filter.Regex(
                x => x.Email,
                new BsonRegularExpression(
                    $"^{Regex.Escape(email)}$",
                    "i"
                )
            );

            // Mevcut müşteriyi bul.
            var existingUser = await _appUserCollection
                .Find(emailFilter)
                .FirstOrDefaultAsync();

            AppUser appUser;
            bool isNewUser = false;

            if (existingUser != null)
            {
                if (!existingUser.IsActive)
                    throw new Exception("Bu e-posta adresine ait müşteri pasif durumda.");

                // Mevcut müşteriyi kullan.
                appUser = existingUser;
            }
            else
            {
                // Yeni müşteri oluştur.
                appUser = new AppUser
                {
                    AppUserId = ObjectId.GenerateNewId().ToString(),
                    FirstName = dto.FirstName.Trim(),
                    LastName = dto.LastName.Trim(),
                    Email = email,
                    PhoneNumber = dto.PhoneNumber.Trim(),
                    Country = dto.Country,
                    PasswordHash = string.Empty,
                    ProfileImageUrl = string.Empty,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };

                await _appUserCollection.InsertOneAsync(appUser);
                isNewUser = true;
            }

            // Rezervasyon oluştur.
            var nightCount = (dto.CheckOutDate.Date - dto.CheckInDate.Date).Days;

            var reservation = new Reservation
            {
                ReservationId = ObjectId.GenerateNewId().ToString(),
                HouseId = dto.HouseId,
                AppUserId = appUser.AppUserId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                GuestCount = dto.GuestCount,
                PricePerNight = house.PricePerNight,
                TotalPrice = house.PricePerNight * nightCount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = "Pending",
                ReservationStatus = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            try
            {
                await _reservationCollection.InsertOneAsync(reservation);
            }
            catch
            {
                // Rezervasyon oluşturulamazsa yeni oluşturulan müşteriyi temizle.
                if (isNewUser)
                {
                    await _appUserCollection.DeleteOneAsync(
                        x => x.AppUserId == appUser.AppUserId
                    );
                }

                throw;
            }
        }
    }
}