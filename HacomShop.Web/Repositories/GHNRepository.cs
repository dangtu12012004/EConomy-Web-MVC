using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Newtonsoft.Json;
using System.Net.Http;
using static HacomShop.Web.Models.Location;

namespace HacomShop.Web.Repositories
{
    public class GHNRepository : IGHNRepository
    {
        private readonly HttpClient _httpClient;
        public GHNRepository(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<List<Province>> GetProvinces()
        {
            return await _httpClient.GetFromJsonAsync<List<Province>>("https://provinces.open-api.vn/api/v2/p/");
        }

        public async Task<List<District>> GetDistricts(int provinceCode)
        {
            if (provinceCode <= 0) return new List<District>();

            try
            {
                var client = _httpClient;
                // 1. Gọi API lấy Object Tỉnh kèm Huyện (depth=2)
                var response = await client.GetAsync($"https://provinces.open-api.vn/api/v2/p/{provinceCode}?depth=2");

                if (response.IsSuccessStatusCode)
                {
                    // 2. Đọc vào class ProvinceDetailResponse thay vì List<District>
                    var data = await response.Content.ReadFromJsonAsync<ProvinceDetailResponse>();

                    // 3. Trả về mảng districts bên trong
                    return data?.wards ?? new List<District>();
                }
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
            }
            return new List<District>();
        }
    }
}