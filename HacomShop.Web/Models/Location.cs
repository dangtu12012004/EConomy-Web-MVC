namespace HacomShop.Web.Models
{
    public class Location
    {
        public class Province { 
            public int code { get; set; } 
            public string name { get; set; } 
        }
        public class ProvinceDetailResponse
        {
            public int code { get; set; }
            public string name { get; set; }
            // API v2 trả về thuộc tính tên là "districts"
            public List<District> wards { get; set; }
        }

        public class District { 
            public int code { get; set; } 
            public string name { get; set; } 
        }
    }
}
