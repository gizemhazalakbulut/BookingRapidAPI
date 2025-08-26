using BookingRapidAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Web;

namespace BookingRapidAPI.Controllers
{
    public class BookingController : Controller
    {
        // Not: Key/Host’u appsettings.json’a taşıman önerilir.
        private readonly string _apiKey;
        private readonly string _apiHost;

        public BookingController(IConfiguration configuration)
        {
            _apiKey = configuration["RapidApi:Key"];
            _apiHost = configuration["RapidApi:Host"];
        }

        // FORM SAYFASI
        [HttpGet]
        public IActionResult Index()
        {
            return View(); // sadece form
        }

        // FORM SUBMIT → GETALLHOTELS VIEW’INI DÖNDÜR
        [HttpPost]
        public async Task<IActionResult> Index(
            string cityName,
            DateTime checkinDate,
            DateTime checkoutDate,
            int adults_number,
            int children_number,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                ModelState.AddModelError(nameof(cityName), "Şehir adı zorunludur.");
                return View();
            }
            if (checkoutDate <= checkinDate)
            {
                ModelState.AddModelError(nameof(checkoutDate), "Çıkış tarihi, giriş tarihinden sonra olmalıdır.");
                return View();
            }
            if (adults_number <= 0) adults_number = 1;
            if (children_number < 0) children_number = 0;

            try
            {
                var destId = await GetDestId(cityName, ct);
                if (string.IsNullOrEmpty(destId))
                {
                    ModelState.AddModelError("", "Bu şehir için destinasyon bulunamadı.");
                    return View();
                }

                var hotels = await SearchHotels(
                    destId: destId,
                    checkinDate: checkinDate,
                    checkoutDate: checkoutDate,
                    adults_number: adults_number,
                    children_number: children_number,
                    currency: "AED",
    children_ages: null, // veya "5,0" gibi formdan geldiyse onu ver
    categories_filter_ids: "class::2,class::4,free_cancellation::1",
    ct: ct
                );

                // GetAllHotels.cshtml bu değerleri kullanıyor
                ViewBag.CheckinDate = checkinDate.ToString("yyyy-MM-dd");
                ViewBag.CheckoutDate = checkoutDate.ToString("yyyy-MM-dd");

                // >>> Burada farklı view döndürüyoruz
                return View("GetAllHotels", hotels);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Ağ hatası: {ex.Message}");
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Beklenmeyen hata: {ex.Message}");
                return View();
            }
        }

        // (OPSİYONEL) URL PARAMETRESİ İLE DOĞRUDAN LİSTE SAYFASI
        // /Booking/GetAllHotels?cityName=Berlin&checkinDate=2025-10-14&checkoutDate=2025-10-15&adults_number=2&children_number=0
        [HttpGet]
        public async Task<IActionResult> GetAllHotels(
            string cityName,
            DateTime checkinDate,
            DateTime checkoutDate,
            int adults_number = 2,
            int children_number = 0,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("cityName zorunlu.");

            if (checkoutDate <= checkinDate)
                return BadRequest("checkoutDate > checkinDate olmalı.");

            var destId = await GetDestId(cityName, ct);
            if (string.IsNullOrEmpty(destId))
                return NotFound("Şehir için destinasyon bulunamadı.");

            var hotels = await SearchHotels(destId, checkinDate, checkoutDate, adults_number, children_number, ct:ct);

            ViewBag.CheckinDate = checkinDate.ToString("yyyy-MM-dd");
            ViewBag.CheckoutDate = checkoutDate.ToString("yyyy-MM-dd");
            return View("GetAllHotels", hotels);
        }

        // cityName -> dest_id (sadece dest_id döner)
        [NonAction]
        private async Task<string> GetDestId(string cityName, CancellationToken ct)
        {
            var url = $"https://{_apiHost}/v1/hotels/locations?locale=en-gb&name={Uri.EscapeDataString(cityName)}";

            using var client = new HttpClient();
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Add("x-rapidapi-key", _apiKey);
            req.Headers.Add("x-rapidapi-host", _apiHost);

            using var resp = await client.SendAsync(req, ct);
            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync(ct);
            var list = JsonConvert.DeserializeObject<List<BookingApiLocationSearchViewModel>>(json) ?? new();

            return list.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.dest_id))?.dest_id;
        }

        // /v2/hotels/search (children_ages gönderilmiyor)
        [NonAction]
        private async Task<List<BookingApiViewModel.Result>> SearchHotels(
            string destId,
            DateTime checkinDate,
            DateTime checkoutDate,
            int adults_number,
            int children_number,
            string currency = "AED",
            string? children_ages = null,
            string? categories_filter_ids = "class::2,class::4,free_cancellation::1",
            CancellationToken ct = default)
        {
            var qp = System.Web.HttpUtility.ParseQueryString(string.Empty);

            // sabit/önerilenler
            qp["locale"] = "en-gb";
            qp["units"] = "metric";
            qp["order_by"] = "popularity";
            qp["page_number"] = "0";
            qp["include_adjacency"] = "true";
            qp["dest_type"] = "city";
            qp["room_number"] = "1";

            // zorunlular
            qp["dest_id"] = destId;
            qp["checkin_date"] = checkinDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            qp["checkout_date"] = checkoutDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            qp["adults_number"] = Math.Max(adults_number, 1).ToString(CultureInfo.InvariantCulture);
            qp["filter_by_currency"] = currency;

            // --- kritik değişiklik: çocuk parametrelerini yalnızca >=1 ise gönder ---
            if (children_number >= 1)
            {
                qp["children_number"] = children_number.ToString(CultureInfo.InvariantCulture);

                // bazı destinasyonlarda ages zorunlu olabilir; yoksa otomatik doldur
                if (string.IsNullOrWhiteSpace(children_ages))
                    children_ages = string.Join(",", Enumerable.Repeat(7, children_number));

                qp["children_ages"] = children_ages; // örn: "5,0"
            }
            // children_number == 0 ise HIÇBIR çocuk parametresi eklenmez

            if (!string.IsNullOrWhiteSpace(categories_filter_ids))
                qp["categories_filter_ids"] = categories_filter_ids;

            var url = $"https://{_apiHost}/v2/hotels/search?{qp}";

            using var client = new HttpClient();
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Add("x-rapidapi-key", _apiKey);
            req.Headers.Add("x-rapidapi-host", _apiHost);

            using var resp = await client.SendAsync(req, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException($"SearchHotels failed {(int)resp.StatusCode}: {body}");

            var vm = JsonConvert.DeserializeObject<BookingApiViewModel>(body);
            return vm?.results?.ToList() ?? new List<BookingApiViewModel.Result>();
        }



        [HttpGet]
        // GET: /Booking/HotelDetail?hotelId=1676161&checkinDate=2025-10-14&checkoutDate=2025-10-15&currency=EUR&locale=en-gb
        public async Task<IActionResult> HotelDetail(
     long hotelId,
     DateTime checkinDate,
     DateTime checkoutDate,
         string coverImage = null,
     string currency = "AED",
     string locale = "en-gb",
     CancellationToken ct = default)
        {
            // 1) details
            var detailsUrl =
                $"https://{_apiHost}/v2/hotels/details" +
                $"?checkout_date={checkoutDate:yyyy-MM-dd}" +
                $"&checkin_date={checkinDate:yyyy-MM-dd}" +
                $"&currency={Uri.EscapeDataString(currency)}" +
                $"&locale={Uri.EscapeDataString(locale)}" +
                $"&hotel_id={hotelId.ToString(CultureInfo.InvariantCulture)}";

            string detailsJson;
            using (var client = new HttpClient())
            using (var req = new HttpRequestMessage(HttpMethod.Get, detailsUrl))
            {
                req.Headers.Add("x-rapidapi-key", _apiKey);
                req.Headers.Add("x-rapidapi-host", _apiHost);

                using var resp = await client.SendAsync(req, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);
                if (!resp.IsSuccessStatusCode)
                    return BadRequest($"details failed {(int)resp.StatusCode}: {body}");
                detailsJson = body;
            }

            var o = JObject.Parse(detailsJson);

            // Şehir
            var city = (string)(o["city"] ?? o["city_trans"] ?? o["city_name_en"]) ?? "Bilinmiyor";

            // Fiyat: all_inclusive -> gross -> gross_hotel_currency
            string price = null;
            var allInc = o["composite_price_breakdown"]?["all_inclusive_amount"];
            if (allInc?["value"] != null)
                price = $"{allInc["value"]} {allInc["currency"]}";
            if (price == null)
            {
                var gross = o["composite_price_breakdown"]?["gross_amount"];
                if (gross?["value"] != null)
                    price = $"{gross["value"]} {gross["currency"]}";
            }
            if (price == null)
            {
                var grossHotel = o["composite_price_breakdown"]?["gross_amount_hotel_currency"];
                if (grossHotel?["value"] != null)
                    price = $"{grossHotel["value"]} {grossHotel["currency"]}";
            }

            // 2) Kapak foto (details içinde her zaman olmayabiliyor)
            string cover = await GetHotelCoverPhotoAsync(hotelId, ct);

            // 3) ViewModel doldur
            var vm = new HotelDetailViewModel
            {
                HotelName = (string)o["hotel_name"] ?? "Otel",
                City = city,
                Price = price ?? "Fiyat bilgisi yok",
                CoverImageURL = coverImage ?? cover,   // önce query’den gelen, yoksa fallback                      // <<< burada 'cover' kullanılıyor
                Address = (string)o["address"],
                Url = (string)o["url"]
            };

            return View("HotelDetail", vm);
        }

        // Kapak foto helper (aynı controller içinde)
        private async Task<string> GetHotelCoverPhotoAsync(long hotelId, CancellationToken ct)
        {
            var url = $"https://{_apiHost}/v1/hotels/photos?hotel_id={hotelId}";
            using var client = new HttpClient();
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Add("x-rapidapi-key", _apiKey);
            req.Headers.Add("x-rapidapi-host", _apiHost);

            using var resp = await client.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return null;

            var json = await resp.Content.ReadAsStringAsync(ct);
            var arr = JArray.Parse(json);
            if (arr.Count == 0) return null;

            var first = arr[0];
            var url300 = (string?)first?["url_max300"];
            var urlOrig = (string?)first?["url_original"];
            return !string.IsNullOrWhiteSpace(url300) ? url300 : urlOrig;
        }


        // ---- helpers ----

        private string BuildPriceText(BookingHotelDetailViewModel.Rootobject model)
            {
                // Öncelik: all_inclusive_amount -> gross_amount -> gross_amount_hotel_currency (hangi alan doluysa)
                var allInc = model?.composite_price_breakdown?.all_inclusive_amount;
                if (allInc != null && allInc.value > 0)
                    return $"{allInc.value} {allInc.currency}";

                var gross = model?.composite_price_breakdown?.gross_amount;
                if (gross != null && gross.value > 0)
                    return $"{gross.value} {gross.currency}";

                var grossHotel = model?.composite_price_breakdown?.gross_amount_hotel_currency;
                if (grossHotel != null && grossHotel.value > 0)
                    return $"{grossHotel.value} {grossHotel.currency}";

                return null;
            }

     
          
        }
    }



