using HotelProject.WebUI.Dtos.FollowersDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace HotelProject.WebUI.ViewComponents.Dashboard
{
    public class _DashboardSubscribeCountPartial : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            //        var client = new HttpClient();
            //        var request = new HttpRequestMessage
            //        {
            //            Method = HttpMethod.Get,
            //            RequestUri = new Uri("https://instagram-profile1.p.rapidapi.com/getprofile/ariefeesat"),
            //            Headers =
            //{
            //    { "x-rapidapi-key", "ApiKey" },
            //    { "x-rapidapi-host", "instagram-profile1.p.rapidapi.com" },
            //},
            //        };
            //        using (var response = await client.SendAsync(request))
            //        {
            //            response.EnsureSuccessStatusCode();
            //            var body = await response.Content.ReadAsStringAsync();
            //            ResultInstagramFollowersDto resultInstagramFollowersDto = JsonConvert.DeserializeObject<ResultInstagramFollowersDto>(body);
            //            ViewBag.v1=resultInstagramFollowersDto.followers;
            //            ViewBag.v2=resultInstagramFollowersDto.following;
            //        }

            //        var client2 = new HttpClient();
            //        var request2 = new HttpRequestMessage
            //        {
            //            Method = HttpMethod.Get,
            //            RequestUri = new Uri("https://twitter32.p.rapidapi.com/getUserByScreenName?screen_name=murattyucedag"),
            //            Headers =
            //{
            //    { "x-rapidapi-key", "ApiKey" },
            //    { "x-rapidapi-host", "twitter32.p.rapidapi.com" },
            //},
            //        };
            //        using (var response2 = await client2.SendAsync(request2))
            //        {
            //            response2.EnsureSuccessStatusCode();
            //            var body2 = await response2.Content.ReadAsStringAsync();
            //            ResultTwitterFollowersDto resultTwitterFollowersDto = JsonConvert.DeserializeObject<ResultTwitterFollowersDto>(body2);
            //            ViewBag.v3=resultTwitterFollowersDto.result.legacy.fast_followers_count;
            //            ViewBag.v4=resultTwitterFollowersDto.result.legacy.favourites_count;
            //        }
            return View();
        }

    }
}
