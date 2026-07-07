using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Newtonsoft.Json;
using RapiApiConsume.Models;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace RapiApiConsume.Controllers
{
    public class BookingByCityController : Controller
    {
        public async Task<IActionResult> Index(string cityID)
        {
            if (!string.IsNullOrEmpty(cityID))
            {
                var client = new HttpClient();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"https://booking-com.p.rapidapi.com/v2/hotels/search?children_ages=5%2C0&adults_number=2&categories_filter_ids=class%3A%3A2%2Cclass%3A%3A4%2Cfree_cancellation%3A%3A1&page_number=0&dest_type=city&children_number=2&order_by=popularity&filter_by_currency=EUR&room_number=1&units=metric&checkin_date=2026-09-18&dest_id=-{cityID}&locale=en-gb&checkout_date=2026-09-19&include_adjacency=true"),
                    Headers =
    {
        { "x-rapidapi-key", "e31d816d2dmsh3d10e08476349ffp18db98jsn29ecd13f65d9" },
        { "x-rapidapi-host", "booking-com.p.rapidapi.com" },
    },
                };
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<BookingApiViewModel>(body);
                    return View(values.results.ToList());
                }
            }
            else
            {
                var client = new HttpClient();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri("https://booking-com.p.rapidapi.com/v2/hotels/search?children_ages=5%2C0&adults_number=2&categories_filter_ids=class%3A%3A2%2Cclass%3A%3A4%2Cfree_cancellation%3A%3A1&page_number=0&dest_type=city&children_number=2&order_by=popularity&filter_by_currency=EUR&room_number=1&units=metric&checkin_date=2026-09-18&dest_id=-1456928&locale=en-gb&checkout_date=2026-09-19&include_adjacency=true"),
                    Headers =
    {
        { "x-rapidapi-key", "e31d816d2dmsh3d10e08476349ffp18db98jsn29ecd13f65d9" },
        { "x-rapidapi-host", "booking-com.p.rapidapi.com" },
    },
                };
                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();
                    var values = JsonConvert.DeserializeObject<BookingApiViewModel>(body);
                    return View(values.results.ToList());
                }
            }
        }
    }
}
