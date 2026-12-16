using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NhaTrangTravel.Models
{
    public class PlaceEventItem
    {
        public string Title { get; set; }
        public string Schedule { get; set; }
        public string Summary { get; set; }
    }

    public class PlaceStepItem
    {
        public string TimeSlot { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
    }

    public class PlaceDetailViewModel
    {
        public Place Place { get; set; }
        public List<Place> RelatedPlaces { get; set; }
        public List<string> DescriptionParagraphs { get; set; }
        public List<string> GalleryImages { get; set; }
        public string OpeningHours { get; set; }
        public string BestTimeToVisit { get; set; }
        public string TicketInfo { get; set; }
        public string SuggestedDuration { get; set; }
        public string GettingThere { get; set; }
        public List<string> Highlights { get; set; }
        public List<PlaceStepItem> SuggestedItinerary { get; set; }
        public List<PlaceEventItem> Events { get; set; }
        public List<string> NearbyFood { get; set; }
        public List<string> VisitorTips { get; set; }

        public static PlaceDetailViewModel Build(Place place, List<Place> relatedPlaces, string appRootPath)
        {
            var vm = new PlaceDetailViewModel
            {
                Place = place,
                RelatedPlaces = relatedPlaces ?? new List<Place>(),
                DescriptionParagraphs = SplitParagraphs(place.Description),
                GalleryImages = LoadGalleryImages(place.ImageUrl, appRootPath),
                Highlights = new List<string>(),
                SuggestedItinerary = new List<PlaceStepItem>(),
                Events = new List<PlaceEventItem>(),
                NearbyFood = new List<string>(),
                VisitorTips = new List<string>()
            };

            ApplyEditorialMetadata(vm, place);
            return vm;
        }

        private static List<string> SplitParagraphs(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return new List<string>();
            }

            return description
                .Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();
        }

        private static List<string> LoadGalleryImages(string imageUrl, string appRootPath)
        {
            var images = new List<string>();
            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                images.Add(imageUrl);
            }

            if (string.IsNullOrWhiteSpace(imageUrl) || string.IsNullOrWhiteSpace(appRootPath))
            {
                return images;
            }

            string slug = Path.GetFileNameWithoutExtension(imageUrl);
            if (string.IsNullOrWhiteSpace(slug))
            {
                return images;
            }

            string galleryFolder = Path.Combine(appRootPath, "Content", "images", "gallery", slug);
            if (!Directory.Exists(galleryFolder))
            {
                return images;
            }

            foreach (string file in Directory.GetFiles(galleryFolder, "*.jpg").OrderBy(f => f))
            {
                string fileName = Path.GetFileName(file);
                string virtualPath = $"/Content/images/gallery/{slug}/{fileName}";
                if (!images.Contains(virtualPath))
                {
                    images.Add(virtualPath);
                }
            }

            return images;
        }

        private static void ApplyEditorialMetadata(PlaceDetailViewModel vm, Place place)
        {
            string name = (place.PlaceName ?? string.Empty).Trim();

            if (ContainsKey(name, "Ponagar"))
            {
                SetFacts(vm, "06:00 – 17:30 hằng ngày", "06:30 – 09:00 hoặc 15:30 – 17:00", "Khoảng 30.000đ / người lớn", "1,5 – 2 giờ",
                    "Cách trung tâm đường Trần Phú khoảng 3 km về phía Bắc; đi dọc đường Trần Phú qua cầu Trần Phú và cầu Xóm Bóng khoảng 10 phút bằng xe máy, taxi hoặc xe buýt nội đô.");
                vm.Highlights.AddRange(new[]
                {
                    "Quần thể tháp gạch nung Chăm Pa thế kỷ VIII–XIII còn nguyên vẹn bậc nhất Việt Nam.",
                    "Khu tiền đình Mandapa với 4 hàng cột gạch bát giác đặc trưng và phù điêu tinh xảo.",
                    "Tầm nhìn bao quát cửa sông Cái, cầu Xóm Bóng và thuyền cá neo đậu."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:00", "Dạo khu Mandapa & chụp ảnh tháp gạch", "Leo bậc thang đá cổ lên sân tháp vào buổi sáng sớm khi nắng nhẹ chiếu rực màu gạch đỏ trên nền trời xanh."),
                    Step("Bước 02 • 07:45", "Chiêm bái Tháp Chính & xem múa Chăm", "Tham quan điện thờ Nữ thần Thiên Y A Na, tìm hiểu kỹ thuật xây gạch không vữa và xem tiết mục múa Chăm."),
                    Step("Bước 03 • 08:30", "Ngắm cửa sông Cái & ghé Xóm Bóng", "Đi sang phía Đông sân tháp ngắm cầu Xóm Bóng rồi kết hợp thưởng thức bún cá hoặc ghé tắm bùn gần đó.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lễ hội Tháp Bà Ponagar", "20 – 23/03 Âm lịch hằng năm", "Di sản văn hóa phi vật thể quốc gia với nghi thức mộc dục, dâng hương, rước kiệu và hát văn tưởng nhớ Thánh Mẫu Thiên Y A Na."),
                    Event("Biểu diễn múa Chăm & nhạc cụ dân tộc", "Khung giờ sáng & chiều mỗi ngày", "Điệu múa đội bình nước, múa quạt cùng trống Paranưng và kèn Saranai diễn ra ngay tại sân tháp.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Bún chả cá & bánh canh chả cá trên đường 2 Tháng 4 (ngay khu vực gần cổng Tháp Bà).",
                    "Hải sản tươi sống bình dân dọc Bờ Kè – Cù Lao bên bờ sông Cái.",
                    "Bánh căn mực, bánh xèo hải sản buổi chiều quanh khu vực Vĩnh Phước."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mặc trang phục lịch sự, kín đáo khi bước vào điện thờ chính bên trong tháp.",
                    "Đi sớm trước 09:00 để tránh nắng gắt và tránh khung giờ đoàn khách du lịch đông.",
                    "Giữ gìn vệ sinh và không chạm tay vào các mảng phù điêu gạch cổ."
                });
                return;
            }

            if (ContainsKey(name, "Hòn Mun"))
            {
                SetFacts(vm, "07:30 – 16:30 (theo chuyến tàu/cano)", "Tháng 3 – Tháng 9 (biển êm, nước trong)", "Vé bảo tồn ~22.000đ + tàu/cano 200.000đ–450.000đ", "Nửa ngày (4 – 5 giờ)",
                    "Di chuyển tới Cảng Du lịch Nha Trang (Vĩnh Trường), sau đó đi tàu gỗ khoảng 45 phút hoặc cano cao tốc khoảng 20 phút ra khu bảo tồn biển.");
                vm.Highlights.AddRange(new[]
                {
                    "Khu bảo tồn biển đầu tiên của Việt Nam với hơn 350 loài san hô và sinh vật biển.",
                    "Nước biển xanh trong thấy đáy, lý tưởng cho lặn bình khí và bơi ống thở.",
                    "Những vách đá đen tuyền như gỗ mun và hang yến tự nhiên độc đáo."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:00", "Xuất bến tại cảng Vĩnh Trường", "Lên cano hoặc tàu gỗ băng qua vịnh Nha Trang, ngắm nhìn dãy Hòn Tre và Hòn Miễu hai bên."),
                    Step("Bước 02 • 08:45", "Lặn biển hoặc đi tàu đáy kính", "Bơi ống thở / lặn bình khí cùng huấn luyện viên ngắm các rạn san hô nhiều màu sắc ở vùng nước nông."),
                    Step("Bước 03 • 11:00", "Thư giãn trên tàu & dùng bữa trưa vịnh", "Nghỉ ngơi trên boong tàu, thưởng thức bữa trưa hải sản trước khi ghé tiếp Hòn Tằm hoặc về bờ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lặn biển khám phá san hô (Snorkeling / Diving)", "Hằng ngày (08:30 – 14:30)", "Trải nghiệm ngắm rạn san hô ở độ sâu 6–15m cùng hướng dẫn viên chuyên nghiệp."),
                    Event("Tàu đáy kính & Thuyền thúng quanh vách đá đen", "Theo lịch tour vịnh Nha Trang", "Quan sát đàn cá và san hô qua lớp kính đáy tàu, phù hợp cho gia đình có trẻ nhỏ.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Bữa trưa hải sản trên bè nổi khu vực Làng Chài (tôm hùm, cá mú hấp, mực nướng).",
                    "Cơm niêu hoặc hải sản tươi sống gần khu vực cảng Vĩnh Trường – Phước Long.",
                    "Nước mía, dừa tươi giải nhiệt mang theo hoặc tại điểm dừng chân."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Ưu tiên kem chống nắng thân thiện san hô (reef-safe) và mang túi chống nước cho điện thoại.",
                    "Tuyệt đối không giẫm chân lên san hô hoặc tự ý mang vỏ ốc, san hô ra khỏi khu bảo tồn.",
                    "Nếu dễ say sóng, hãy chọn đi cano buổi sáng và uống thuốc chống say trước 30 phút."
                });
                return;
            }

            if (ContainsKey(name, "VinWonders"))
            {
                SetFacts(vm, "08:30 – 21:00 hằng ngày", "Cả ngày (nên ở lại xem show tối 19:30)", "800.000đ – 950.000đ / người lớn (gồm cáp treo)", "1 ngày trọn vẹn",
                    "Đi taxi hoặc xe buýt số 04 đến bến cảng Vinpearl tại khu vực Cầu Đá (cuối đường Trần Phú), rồi đi cáp treo vượt biển hoặc tàu cao tốc sang đảo Hòn Tre.");
                vm.Highlights.AddRange(new[]
                {
                    "Tuyến cáp treo vượt biển ngắm toàn cảnh vịnh Nha Trang từ trên cao.",
                    "6 phân khu chủ đề lớn: Fairy Land, Tropical Paradise, World Garden, Sea World, Adventure Land, King's Garden.",
                    "Bánh xe bầu trời cao 120m và đại nhạc cảnh Tata Show lúc 19:30 mỗi tối."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Vượt biển bằng cáp treo & chơi cảm giác mạnh", "Check-in lâu đài Fairy Land, thử đường trượt Zipline và các trò chơi ngoài trời trước khi nắng gắt."),
                    Step("Bước 02 • 12:30", "Thủy cung Sea World & Công viên nước", "Ăn trưa nghỉ mát, tham quan đường hầm thủy cung, sau đó vui chơi công viên nước buổi chiều."),
                    Step("Bước 03 • 17:30", "Bánh xe bầu trời & Tata Show buổi tối", "Ngắm hoàng hôn trên vịnh từ cabin vòng quay và thưởng thức Tata Show tại Quảng trường Thần Thoại.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Siêu show thực cảnh Tata Show", "19:30 – 20:15 hằng tối", "Màn trình diễn 3D mapping kết hợp âm thanh, ánh sáng, pháo hoa và hàng trăm diễn viên quốc tế."),
                    Event("Biểu diễn Nhạc nước & Diễu hành Carnival", "Buổi chiều & đầu tối", "Màn trình diễn nhạc nước laser bên biển và diễu hành nhân vật cổ tích qua các quảng trường.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Khu nhà hàng buffet và ẩm thực đường phố ngay bên trong tổ hợp VinWonders & Vinpearl Harbour.",
                    "Các quán hải sản khu vực Cầu Đá – Vĩnh Nguyên sau khi trở về đất liền.",
                    "Kem mát và đồ uống giải khát dọc lối đi Fairy Land."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Tải ứng dụng bản đồ công viên trước để theo dõi lịch diễn các show cá heo, nàng tiên cá và Tata Show.",
                    "Mang theo đồ bơi, khăn tắm và dép kẹp nếu tham gia công viên nước bãi biển.",
                    "Kiểm tra giờ chạy cáp treo hoặc tàu cao tốc lượt về vào khung giờ sau 20:30."
                });
                return;
            }

            if (ContainsKey(name, "Trần Phú"))
            {
                SetFacts(vm, "Mở cửa tự do 24/7", "05:15 – 07:30 & 17:00 – 21:30", "Miễn phí tắm biển (thuê ghế/dù 50.000đ–100.000đ)", "2 – 3 giờ",
                    "Nằm ngay trục đường ven biển trung tâm thành phố Nha Trang; dễ dàng đi bộ từ hầu hết khách sạn trung tâm hoặc bắt xe buýt, taxi.");
                vm.Highlights.AddRange(new[]
                {
                    "Bờ cát trắng dài hơn 7 km với làn nước xanh êm dịu do được các đảo chắn sóng.",
                    "Công viên bờ biển xanh mát, cụm điêu khắc nghệ thuật và Quảng trường 2/4.",
                    "Kết nối trực tiếp với Tháp Trầm Hương, Chợ Đêm và chuỗi cà phê biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 05:30", "Đón bình minh & tắm biển sáng sớm", "Ngắm mặt trời mọc sau đảo Hòn Tre và hòa mình vào làn nước biển mát lành buổi sáng."),
                    Step("Bước 02 • 16:30", "Chơi thể thao biển & dạo công viên", "Trải nghiệm dù bay, mô tô nước hoặc dạo bộ dưới hàng dừa dọc công viên bờ biển."),
                    Step("Bước 03 • 19:00", "Check-in Quảng trường 2/4 & dạo đêm", "Ghé Quảng trường trung tâm ngắm Tháp Trầm Hương lên đèn và đi bộ sang Chợ Đêm.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Festival Biển Nha Trang – Khánh Hòa", "Định kỳ 2 năm/lần (Tháng 6)", "Chuỗi diễu hành đường phố, lễ hội ánh sáng, pháo hoa và ẩm thực lớn nhất tỉnh dọc đường Trần Phú."),
                    Event("Không gian sinh hoạt cộng đồng & nghệ thuật tối cuối tuần", "18:30 – 22:00 Thứ Sáu – Chủ Nhật", "Các hoạt động biểu diễn acoustic, trượt patin và chợ đêm nhộn nhịp dọc tuyến phố biển.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản tươi sống dọc trục Trần Phú – Phạm Văn Đồng.",
                    "Bánh mì chấm, cà phê muối và kem bơ tại các quán ngay mặt đường biển.",
                    "Các món ăn vặt đường phố tại Chợ Đêm Nha Trang kề bên Quảng trường 2/4."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên tắm biển ở các đoạn có chòi cứu hộ và cờ báo an toàn.",
                    "Không để tài sản có giá trị trên bãi cát không có người trông giữ khi xuống nước.",
                    "Thuê xe đạp đôi dạo dọc đường Trần Phú vào buổi tối là trải nghiệm rất thư giãn."
                });
                return;
            }

            if (ContainsKey(name, "Long Sơn"))
            {
                SetFacts(vm, "07:00 – 17:30 hằng ngày", "07:30 – 10:00 hoặc 15:30 – 17:00", "Miễn phí tham quan", "1 – 1,5 giờ",
                    "Cách bãi biển Trần Phú khoảng 2,5 km về phía Tây; đi thẳng theo đường Thái Nguyên qua Nhà thờ Đá hoặc đường 23 Tháng 10 khoảng 8 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Ngôi cổ tự hơn 100 năm tuổi với kiến trúc Á Đông chạm khắc rồng phượng tinh xảo.",
                    "Tượng Kim Thân Phật Tổ trắng cao 24m uy nghiêm trên đỉnh đồi Trại Thủy.",
                    "Tượng Phật nhập Niết Bàn dài 17m và tháp chuông Đại Hồng Chung nặng 1,5 tấn."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Tham quan chính điện chùa", "Chiêm ngưỡng kiến trúc mái ngói cong và không gian thờ tự thanh tịnh dưới chân đồi."),
                    Step("Bước 02 • 08:00", "Leo gần 200 bậc tam cấp", "Dừng chân chiêm bái tượng Phật nằm và Đại Hồng Chung giữa hàng cây xanh mát."),
                    Step("Bước 03 • 08:30", "Đỉnh đồi Kim Thân Phật Tổ", "Chiêm bái tượng Phật trắng khổng lồ và ngắm toàn cảnh thành phố Nha Trang từ trên cao.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Đại lễ Phật Đản & Lễ Vu Lan", "Rằm tháng 4 & Rằm tháng 7 Âm lịch", "Không khí trang nghiêm với nghi lễ tụng kinh, thả hoa đăng và hàng nghìn Phật tử hành hương."),
                    Event("Lễ cầu an đầu xuân", "Mùng 1 – Rằm tháng Giêng", "Người dân và du khách về dâng hương đầu năm tại ngôi cổ tự linh thiêng bậc nhất Khánh Hòa.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cơm chay thanh đạm dọc đường 23 Tháng 10 và khu vực Phương Sơn.",
                    "Bún bò, bánh xèo hoặc nước mía giải nhiệt ngay trên đường Thái Nguyên gần chùa.",
                    "Kết hợp ghé Chợ Đầm thưởng thức bún chả cá cách đó khoảng 2 km."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mặc quần áo kín đáo, lịch sự khi vào chính điện và khu tượng Phật.",
                    "Chuẩn bị giày hoặc dép thoải mái để leo gần 200 bậc đá lên đỉnh đồi.",
                    "Nên giữ im lặng và từ chối lịch sự nếu gặp người chèo kéo mua nhang ngoài cổng."
                });
                return;
            }

            if (ContainsKey(name, "Hải dương học"))
            {
                SetFacts(vm, "06:00 – 18:00 hằng ngày", "08:00 – 11:00 sáng", "40.000đ / người lớn • 20.000đ / sinh viên", "1,5 – 2 giờ",
                    "Nằm tại số 1 Cầu Đá ở cuối phía Nam đường Trần Phú, cách trung tâm khoảng 5 km; rất dễ đi bằng xe buýt số 04, taxi hoặc xe máy.");
                vm.Highlights.AddRange(new[]
                {
                    "Bảo tàng sinh vật biển lâu đời nhất Việt Nam (thành lập năm 1922).",
                    "Hơn 20.000 mẫu vật cùng bộ xương cá voi lưng gù dài 18 mét và bò biển Dugong.",
                    "Khu thủy cung sống động và phòng trưng bày tư liệu biển đảo Hoàng Sa – Trường Sa."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Tham quan khu thủy cung ngoài trời & trong nhà", "Quan sát cá mập, rùa biển, cá đuối, san hô sống và các loài cá cảnh rực rỡ."),
                    Step("Bước 02 • 09:15", "Phòng mẫu vật & Bộ xương Cá voi", "Khám phá bộ sưu tập mẫu vật sinh vật Biển Đông và gian trưng bày xương cá voi khổng lồ."),
                    Step("Bước 03 • 10:00", "Tư liệu Hoàng Sa – Trường Sa & khuôn viên Pháp cổ", "Tìm hiểu lịch sử nghiên cứu biển và chụp ảnh bên tòa nhà kiến trúc cổ rợp bóng cây.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Trưng bày chuyên đề Tài nguyên Biển đảo Việt Nam", "Mở cửa hằng ngày", "Giới thiệu tư liệu lịch sử và đa dạng sinh học vùng biển Hoàng Sa – Trường Sa."),
                    Event("Hoạt động giáo dục trải nghiệm đại dương cho học sinh", "Theo đoàn tham quan trong tuần", "Tìm hiểu công tác bảo tồn rùa biển và hệ sinh thái rạn san hô.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản tươi sống bình dân dọc khu vực Cảng Cầu Đá – Vĩnh Nguyên.",
                    "Quán cà phê sân vườn và kem dừa mát lạnh dọc cuối đường Trần Phú.",
                    "Bánh căn, bánh xèo hải sản buổi chiều khu vực Bình Tân gần cảng."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Không gõ vào mặt kính bể nuôi và tắt đèn flash máy ảnh khi chụp sinh vật biển.",
                    "Mang theo thẻ học sinh, sinh viên để được giảm giá vé tại quầy.",
                    "Rất thuận tiện kết hợp tham quan ngay trước hoặc sau khi đi Biệt thự Bảo Đại kế bên."
                });
                return;
            }

            if (ContainsKey(name, "Hòn Chồng"))
            {
                SetFacts(vm, "07:00 – 19:00 hằng ngày", "06:30 – 08:30 hoặc 16:00 – 17:30", "30.000đ / người lớn", "1 – 1,5 giờ",
                    "Cách trung tâm khoảng 3,5 km về phía Bắc; chạy qua cầu Trần Phú rẽ vào đường Phạm Văn Đồng là tới khu danh thắng bên phải.");
                vm.Highlights.AddRange(new[]
                {
                    "Quần thể đá hoa cương khổng lồ xếp chồng kỳ thú vươn thẳng ra mặt biển xanh.",
                    "Truyền thuyết dấu bàn tay năm ngón in hằn trên tảng đá lớn.",
                    "Hội quán Vịnh Nha Trang với kiến trúc nhà rường cổ và biểu diễn nhạc cụ dân tộc."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:00", "Khám phá ghềnh đá Hòn Chồng – Hòn Vợ", "Men theo lối đá ngắm sóng vỗ trắng xóa và check-in tảng đá dấu bàn tay khổng lồ."),
                    Step("Bước 02 • 07:45", "Thưởng thức nhạc cụ dân tộc tại Hội quán", "Ngồi tại nhà cổ thưởng trà và nghe hòa tấu đàn đá Khánh Sơn, đàn tranh, đàn bầu."),
                    Step("Bước 03 • 08:30", "Cà phê ngắm biển Phạm Văn Đồng", "Dừng chân tại các quán cà phê ven bờ ngắm toàn cảnh núi Cô Tiên và vịnh Nha Trang.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Hòa tấu nhạc cụ dân tộc tại Hội quán Vịnh Nha Trang", "Nhiều suất diễn sáng & chiều mỗi ngày", "Biểu diễn đàn đá, đàn T'rưng, đàn tranh miễn phí phục vụ khách tham quan."),
                    Event("Triển lãm ảnh nghệ thuật Nha Trang xưa và nay", "Mở cửa hằng ngày trong nhà cổ", "Trưng bày các tác phẩm nhiếp ảnh về biển đảo và di sản văn hóa Khánh Hòa.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cà phê ngắm biển nổi tiếng ngay sát khu vực Hòn Chồng trên đường Phạm Văn Đồng.",
                    "Hải sản Bờ Kè cầu Trần Phú và ốc tươi đường Tháp Bà cách đó chưa đầy 1 km.",
                    "Bánh xèo chảo, nem nướng khu vực Vĩnh Phước."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mang giày thể thao hoặc sandal có độ bám tốt khi đi trên các tảng đá ven sóng.",
                    "Chú ý an toàn, không leo ra các mỏm đá trơn sát mép sóng lớn.",
                    "Ánh sáng buổi chiều tà hoặc sáng sớm tạo màu nước biển xanh đẹp nhất khi lên ảnh."
                });
                return;
            }

            if (ContainsKey(name, "Hòn Tằm"))
            {
                SetFacts(vm, "08:00 – 17:00 (theo khung tàu ra đảo)", "Tháng 1 – Tháng 9 (nắng đẹp, biển lặng)", "Gói tham quan / tắm bùn 350.000đ – 750.000đ", "Nửa ngày – 1 ngày",
                    "Di chuyển tới Cảng Hòn Tằm hoặc Cảng Du lịch Nha Trang (Vĩnh Trường), sau đó đi cano cao tốc khoảng 15 phút ra đảo.");
                vm.Highlights.AddRange(new[]
                {
                    "Khu phức hợp tắm bùn khoáng trên đảo lớn nhất Việt Nam với hồ bơi vô cực hướng biển.",
                    "Cây cầu gỗ check-in huyền thoại vươn ra làn nước xanh ngọc êm ả.",
                    "Đa dạng trò chơi biển: kayak, dù bay, mô tô nước và đi bộ dưới đáy biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 09:00", "Lên cano ra đảo & check-in cầu gỗ", "Chụp ảnh trên chiếc cầu gỗ nổi tiếng và tắm biển tại bãi cát trắng mịn khu Bãi Biển A."),
                    Step("Bước 02 • 11:30", "Thưởng thức buffet trưa & nghỉ mát", "Dùng bữa trưa hải sản – món Việt tại nhà hàng hướng biển dưới rặng dừa xanh."),
                    Step("Bước 03 • 13:30", "Tắm bùn khoáng & hồ bơi vô cực", "Ngâm bùn khoáng nóng, tắm ôn tuyền thủy liệu pháp và thư giãn tại hồ Jacuzzi trước khi về bờ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Tắm bùn khoáng & Ôn tuyền thủy liệu pháp trên đảo", "08:30 – 16:30 hằng ngày", "Chăm sóc sức khỏe trong các bồn bùn giữa thiên nhiên xanh mát nhìn ra vịnh."),
                    Event("Thể thao biển & Seawalker", "Hằng ngày tại khu vực cầu cảng", "Trải nghiệm dù bay, phao chuối và đi bộ dưới đáy biển ngắm cá.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Buffet trưa nhà hàng Hồn Việt ngay trong khu du lịch đảo Hòn Tằm.",
                    "Sinh tố trái cây nhiệt đới và dừa tươi bên hồ bơi vô cực.",
                    "Hải sản nướng khu vực cảng Vĩnh Trường sau khi cano cập bến."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mua combo vé bao gồm cano 2 chiều + tắm bùn + ăn trưa để tối ưu chi phí.",
                    "Mang sẵn đồ bơi sẫm màu (tiện cho tắm bùn), mũ rộng vành và kem chống nắng.",
                    "Nên đi cano chuyến sớm 08:30 – 09:00 để tận hưởng đảo khi còn vắng khách."
                });
                return;
            }

            if (ContainsKey(name, "Nhà thờ Đá"))
            {
                SetFacts(vm, "05:30 – 17:00 (trừ giờ hành lễ riêng)", "08:00 – 10:30 hoặc 14:30 – 16:30", "Miễn phí tham quan", "45 – 60 phút",
                    "Nằm ngay trung tâm nút giao ngã sáu (đầu đường Thái Nguyên & Nguyễn Trãi), cách bãi biển Trần Phú khoảng 1,5 km.");
                vm.Highlights.AddRange(new[]
                {
                    "Kiến trúc Gothic phương Tây xây dựng hoàn toàn bằng đá chẻ từ năm 1928–1933.",
                    "Tháp chuông gắn chiếc đồng hồ lớn nhìn về bốn hướng và các ô cửa kính màu nghệ thuật.",
                    "Lối bậc thang đá cổ kính trên đỉnh đồi Hoàng Lân giữa lòng thành phố."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Tản bộ lên lối bậc thang đá cổ", "Ngắm nhìn mặt tiền tháp chuông cao vút và hàng tượng Thánh dọc hành lang đá."),
                    Step("Bước 02 • 08:50", "Chiêm ngưỡng không gian thánh đường", "Bước vào bên trong ngắm mái vòm nhọn Gothic và ánh sáng rực rỡ qua cửa kính hoa hồng."),
                    Step("Bước 03 • 09:15", "Ngắm phố từ đồi Hoàng Lân & đi bộ sang Chùa Long Sơn", "Chụp ảnh lưu niệm ở sân trước nhà thờ rồi tiếp tục khám phá khu trung tâm.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Thánh lễ cuối tuần", "Thứ Bảy & Chủ Nhật hằng tuần", "Không khí trang nghiêm cùng tiếng chuông cổ ngân vang giữa trung tâm Nha Trang."),
                    Event("Đại lễ Giáng Sinh (Noel)", "Đêm 24/12 hằng năm", "Nhà thờ được trang hoàng hang đá và đèn hoa lung linh thu hút đông đảo người dân.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cà phê cổ điển, bánh mì chảo và bún bò trên đường Thái Nguyên – Lê Thành Phương.",
                    "Chè thập cẩm và ăn vặt học sinh quanh khu vực ngã sáu Nha Trang.",
                    "Dễ dàng ghé quán nem nướng nổi tiếng trên đường Lê Hồng Phong hoặc Nguyễn Thị Minh Khai."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Ăn mặc lịch sự, đi nhẹ nói khẽ và không chụp ảnh làm phiền khi đang cử hành thánh lễ.",
                    "Cẩn thận khi gửi xe và hỏi giá rõ ràng tại các bãi giữ xe quanh chân đồi.",
                    "Ánh sáng buổi sáng (8h–10h) chiếu vào mặt tiền đá rất đẹp, không bị ngược sáng."
                });
                return;
            }

            if (ContainsKey(name, "Chợ Đầm"))
            {
                SetFacts(vm, "05:00 – 18:30 hằng ngày", "06:30 – 10:00 (ăn sáng & mua đặc sản)", "Miễn phí vào cổng", "1 – 2 giờ",
                    "Nằm tại khu vực Xương Huân trung tâm thành phố, cách đường biển Trần Phú khoảng 700 m; dễ dàng đi bộ, taxi hoặc xe máy.");
                vm.Highlights.AddRange(new[]
                {
                    "Công trình chợ tròn với kiến trúc mái xếp hình hoa sen độc đáo từ thập niên 1970.",
                    "Thiên đường đặc sản Khánh Hòa: mực một nắng, chả cá thu, yến sào, nem nướng.",
                    "Khu ẩm thực sáng nhộn nhịp phản ánh trọn vẹn đời sống người dân phố biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:00", "Ăn sáng đặc sản địa phương", "Thưởng thức một tô bún chả cá sứa nóng hổi hoặc bánh canh hẹ ngay khu ẩm thực quanh chợ."),
                    Step("Bước 02 • 07:45", "Tham quan chợ tròn & khu đồ thủ công", "Dạo quanh công trình chợ hình hoa sen, xem đồ lưu niệm vỏ ốc và trang phục đi biển."),
                    Step("Bước 03 • 08:30", "Chọn mua đặc sản làm quà", "Mua mực rim me, cá ngựa khô, xoài sấy muối ớt và nhờ đóng gói hút chân không cẩn thận.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Phiên chợ sáng hải sản & ẩm thực phố biển", "05:30 – 10:00 mỗi ngày", "Không khí buôn bán tấp nập với hải sản tươi vừa cập cảng và các hàng quán ăn sáng."),
                    Event("Mùa mua sắm Lễ Tết & Du lịch hè", "Tháng Chạp & Tháng 6 – 8", "Các gian hàng đặc sản, bánh mứt và sản phẩm thủ công nhộn nhịp từ sáng đến chiều.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Bún chả cá, bún sứa truyền thống ngay bên hông Chợ Đầm.",
                    "Bánh canh bột gạo chả cá và chè đậu xanh đánh giải nhiệt.",
                    "Nem nướng Ninh Hòa, bánh ướt diên khánh tại các quán quanh đường Phan Bội Châu."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Tham khảo giá từ 2–3 gian hàng và trả giá nhẹ nhàng khi mua đồ lưu niệm hoặc đặc sản khô.",
                    "Nhờ người bán hút chân không và bọc kín nếu mua hải sản khô mang lên máy bay.",
                    "Đi vào buổi sáng sẽ mát mẻ hơn và đồ ăn sáng còn đầy đủ, tươi nóng."
                });
                return;
            }

            if (ContainsKey(name, "Ninh Vân"))
            {
                SetFacts(vm, "Mở cửa hằng ngày (di chuyển bằng tàu/cano)", "Tháng 2 – Tháng 8 (biển êm, trời trong)", "Chi phí tùy lịch trình tour ngày hoặc nghỉ dưỡng", "1 – 2 ngày",
                    "Từ trung tâm Nha Trang đi theo Quốc lộ 1A hướng Bắc tới bến tàu Đá Chồng / Cầu Đá rồi đi cano cao tốc khoảng 20 phút sang bán đảo Hòn Mèo.");
                vm.Highlights.AddRange(new[]
                {
                    "Vịnh biển biệt lập yên tĩnh bao bọc bởi núi đá hoa cương và rừng nguyên sinh.",
                    "Làn nước ngọc bích phẳng lặng, lý tưởng cho chèo kayak và lặn ngắm san hô.",
                    "Không gian nghỉ dưỡng sinh thái bằng gỗ gần gũi với thiên nhiên."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Đi cano vượt vịnh sang bán đảo", "Tận hưởng gió biển mát rượi khi tiến vào vịnh xanh yên bình tách biệt phố thị."),
                    Step("Bước 02 • 10:00", "Chèo Kayak & Lặn ngắm san hô", "Tự tay chèo thuyền kayak dọc bờ đá hoa cương và bơi ngắm hệ sinh thái biển nguyên sơ."),
                    Step("Bước 03 • 16:30", "Đi bộ đường mòn & ngắm hoàng hôn", "Dạo bước dưới tán rừng ven biển và chiêm ngưỡng hoàng hôn dịu êm trên mặt vịnh.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Chèo Kayak bình minh & Ngắm hoàng hôn trên vịnh", "05:30 – 07:30 & 17:00 – 18:15", "Trải nghiệm mặt nước lặng như gương giữa khung cảnh núi non trùng điệp."),
                    Event("Trekking nhẹ khám phá bán đảo Hòn Mèo", "Theo lịch trình hướng dẫn địa phương", "Chiêm ngưỡng toàn cảnh Vịnh Nha Phu và Vịnh Ninh Vân từ các điểm cao ven núi.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản nướng tươi sống tại các nhà hàng ven vịnh và làng chài Ninh Vân.",
                    "Đặc sản Ninh Hòa trên đường về: nem nướng Ninh Hòa, bún cá Ninh Hòa.",
                    "Tiệc BBQ hải sản buổi tối trên bãi biển (theo dịch vụ khu nghỉ dưỡng)."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Đặt trước phương tiện đưa đón tàu/cano vì đường bộ ra bán đảo bị chia cắt bởi núi.",
                    "Mang theo giày đi bộ có độ bám tốt, thuốc chống côn trùng và máy ảnh.",
                    "Hạn chế đồ nhựa dùng một lần để giữ gìn vẻ nguyên sơ của vịnh."
                });
                return;
            }

            if (ContainsKey(name, "Trầm Hương"))
            {
                SetFacts(vm, "Mở cửa tự do 24/7 (khuôn viên quảng trường)", "05:30 – 07:30 hoặc 17:30 – 21:30", "Miễn phí tham quan", "30 – 60 phút",
                    "Tọa lạc ngay trung tâm Quảng trường 2 Tháng 4 trên đường Trần Phú, đối diện các khách sạn trung tâm và liền kề bãi biển.");
                vm.Highlights.AddRange(new[]
                {
                    "Biểu tượng kiến trúc hình búp sen hướng biển đặc trưng của thành phố Nha Trang.",
                    "Quảng trường 2/4 rộng lớn là nơi diễn ra hầu hết lễ hội văn hóa của tỉnh Khánh Hòa.",
                    "Khoảng cách đi bộ vài bước sang bãi biển Trần Phú và Chợ Đêm Nha Trang."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 17:15", "Check-in Tháp Trầm Hương lúc hoàng hôn", "Chụp ảnh tháp biểu tượng trong ánh chiều dịu mát hòa cùng gió biển lộng."),
                    Step("Bước 02 • 18:15", "Dạo bộ Quảng trường 2/4 lên đèn", "Ngắm cảnh biển đêm và hòa vào dòng người dạo mát tại quảng trường trung tâm."),
                    Step("Bước 03 • 19:00", "Khám phá Chợ Đêm ngay kế bên", "Rẽ sang đường Hùng Vương – Trần Phú thưởng thức đồ ăn vặt và mua quà lưu niệm.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lễ hội Countdown & Chương trình nghệ thuật Festival Biển", "Dịp Giao thừa & các kỳ Festival lớn", "Sân khấu ngoài trời quy mô lớn với ca nhạc, ánh sáng và pháo hoa bên bờ biển."),
                    Event("Triển lãm ảnh & Sinh hoạt văn hóa cuối tuần", "Cuối tuần & các ngày lễ lớn", "Không gian cộng đồng sôi động ngay dưới chân tháp và dọc sân quảng trường.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Ẩm thực đường phố Chợ Đêm Nha Trang nằm ngay sát quảng trường.",
                    "Các quán cà phê view biển và kem tươi dọc trục Trần Phú – Nguyễn Thị Minh Khai.",
                    "Bánh tráng nướng, xoài lắc, chè thái tại phố đi bộ buổi tối."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Khung giờ đẹp nhất để chụp ảnh không ngược nắng là buổi sáng sớm (6h–8h) hoặc lúc lên đèn tối.",
                    "Có thể gửi xe tại các bãi giữ xe ven quảng trường hoặc đi bộ từ khách sạn trung tâm.",
                    "Chú ý quan sát khi băng qua đường Trần Phú vào giờ cao điểm buổi tối."
                });
                return;
            }

            if (ContainsKey(name, "Dốc Lết"))
            {
                SetFacts(vm, "Mở cửa tự do cả ngày", "Tháng 1 – Tháng 8 (nắng ấm, biển lặng)", "Miễn phí bãi công cộng (vé khu dịch vụ ~50.000đ)", "Nửa ngày – 1 ngày",
                    "Cách trung tâm Nha Trang khoảng 49 km về phía Bắc; đi xe máy hoặc ô tô theo Quốc lộ 1A qua Ninh Hòa rồi rẽ phải vào đường tỉnh lộ tới phường Ninh Hải.");
                vm.Highlights.AddRange(new[]
                {
                    "Dải cát trắng mịn dài gần 10 km cùng đồi cát thoai thoải và rừng phi lao xanh mát.",
                    "Đáy biển rất nông và sóng cực êm, cực kỳ an toàn cho trẻ nhỏ và người mới tập bơi.",
                    "Khu chợ hải sản tươi sống đánh bắt trong ngày giá bình dân ngay sát bãi biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Khởi hành từ Nha Trang theo cung đường biển Bắc", "Chạy xe khoảng 1 giờ qua đèo Rọ Tượng và những cánh đồng muối trắng Ninh Hòa."),
                    Step("Bước 02 • 09:00", "Tắm biển & vui chơi trên cát trắng", "Tắm làn nước trong veo, nghỉ dưới bóng hàng phi lao hoặc thử mô tô nước, dù bay."),
                    Step("Bước 03 • 11:30", "Ăn hải sản tươi sống ven biển", "Chọn ghẹ xanh, ốc hương, mực lá hấp hoặc nướng ngay tại các quán bình dân sát bờ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Trải nghiệm thể thao biển & Cắm trại dã ngoại", "Cuối tuần & Mùa hè (Tháng 5 – 8)", "Hoạt động chèo SUP, mô tô nước và team-building trên bãi cát rộng dài."),
                    Event("Phiên chợ cá sáng của ngư dân Ninh Hải", "05:30 – 07:30 mỗi ngày", "Ngư dân kéo lưới thúng vào bờ bán cá mực tươi rói ngay trên bãi cát.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Ghẹ xanh hấp, mực lá nướng, sò nướng mỡ hành tại khu quán hải sản Dốc Lết.",
                    "Nem nướng và bún cá Ninh Hòa trên đường quay về trung tâm.",
                    "Dừa xiêm tươi giải khát ngay dưới các lán nghỉ hàng phi lao."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên đi vào buổi sáng để có nắng đẹp chụp ảnh nước biển hai màu và ăn hải sản tươi nhất.",
                    "Mang theo mũ, kính râm và kem chống nắng vì bãi cát trắng phản chiếu ánh nắng rất mạnh.",
                    "Hỏi giá rõ ràng trước khi gọi món hải sản hoặc thuê chòi, phao bơi tại bãi."
                });
                return;
            }

            if (ContainsKey(name, "Yersin"))
            {
                SetFacts(vm, "08:00 – 11:30 & 14:00 – 16:30 (Thứ Hai – Thứ Bảy)", "Buổi sáng 08:30 – 10:30", "Khoảng 20.000đ / người lớn", "45 – 60 phút",
                    "Nằm tại số 10 đường Trần Phú (trong khuôn viên Viện Pasteur Nha Trang), ngay gần cầu Trần Phú và Bảo tàng Khánh Hòa.");
                vm.Highlights.AddRange(new[]
                {
                    "Lưu giữ hơn 1.000 hiện vật gốc và phòng làm việc của bác sĩ Alexandre Yersin.",
                    "Bộ sưu tập kính thiên văn, máy ảnh cổ, dụng cụ thí nghiệm thế kỷ XIX và thư tay bản gốc.",
                    "Gắn liền với lịch sử phát hiện cao nguyên Lâm Viên (Đà Lạt) và Viện Pasteur Nha Trang."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Tham quan phòng làm việc tái hiện của bác sĩ Yersin", "Chiêm ngưỡng bàn viết, tủ sách và những vật dụng giản dị gắn bó suốt đời với ông Năm Yersin."),
                    Step("Bước 02 • 09:00", "Xem bộ sưu tập khoa học & ảnh tư liệu", "Tìm hiểu công trình nghiên cứu dịch hạch, khí tượng học và chuyến thám hiểm vùng đất mới."),
                    Step("Bước 03 • 09:30", "Dạo khuôn viên Viện Pasteur & Công viên Yersin", "Chụp ảnh tượng bác sĩ Yersin rồi đi bộ ra công viên ven biển đối diện.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lễ tưởng niệm bác sĩ Alexandre Yersin", "Ngày 01/03 (ngày mất) & 22/09 (ngày sinh)", "Các hoạt động dâng hoa, triển lãm tư liệu tri ân vị ân nhân gắn bó trọn đời với Nha Trang."),
                    Event("Tham quan chuyên đề Lịch sử Y học & Thám hiểm", "Thứ Hai – Thứ Bảy hằng tuần", "Thuyết minh theo đoàn tìm hiểu di sản khoa học quý giá tại Viện Pasteur.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cà phê cổ kính và điểm tâm sáng quanh trục Trần Phú – Phan Chu Trinh.",
                    "Bún bò, bánh mì Nha Trang tại khu vực Xương Huân chỉ cách vài phút đi bộ.",
                    "Ghé Chợ Đầm thưởng thức ẩm thực trưa cách đó chưa đầy 800 m."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Bảo tàng thường nghỉ Chủ Nhật và giờ nghỉ trưa (11:30 – 14:00), nên kiểm tra giờ trước khi đi.",
                    "Giữ trật tự, không chạm vào hiện vật trưng bày và tuân thủ quy định chụp ảnh bên trong.",
                    "Kết hợp tham quan Công viên Yersin và cầu Trần Phú ngay gần kề."
                });
                return;
            }

            if (ContainsKey(name, "Chợ Đêm"))
            {
                SetFacts(vm, "18:00 – 23:00 hằng ngày", "19:30 – 21:30 (nhộn nhịp nhất)", "Miễn phí vào cổng", "1,5 – 2 giờ",
                    "Nằm ngay bên hông Trung tâm Văn hóa tỉnh (46 Trần Phú), giao cắt giữa đường Trần Phú và Hùng Vương, đi bộ 2 phút từ Tháp Trầm Hương.");
                vm.Highlights.AddRange(new[]
                {
                    "Tuyến phố đi bộ lung linh đèn lồng với hàng trăm gian hàng ẩm thực và lưu niệm.",
                    "Đậm nét không gian chợ quê Việt với dãy ki-ốt mái ngói đỏ ấm cúng.",
                    "Vị trí đắc địa ngay trung tâm biển Trần Phú, thuận tiện đi bộ buổi tối."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 19:00", "Dạo phố đèn lồng & thưởng thức ẩm thực đường phố", "Thử kem cuộn Thái Lan, hải sản xiên nướng, bánh tráng nướng và chè sầu riêng."),
                    Step("Bước 02 • 19:45", "Khám phá khu hàng thủ công mỹ nghệ", "Xem tranh thêu, đồ gỗ dừa, vòng tay vỏ sò, ngọc trai và nón lá vẽ tay."),
                    Step("Bước 03 • 20:30", "Đi bộ ra biển hóng gió tại Quảng trường 2/4", "Mang theo ly nước dừa hoặc trà chanh ra bờ biển Trần Phú ngồi thư giãn nghe sóng vỗ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Không gian Phố đi bộ & Ẩm thực đêm Nha Trang", "18:00 – 23:00 mỗi tối", "Tụ điểm vui chơi, mua sắm và thưởng thức đặc sản buổi tối sôi động nhất khu trung tâm."),
                    Event("Hoạt động giao lưu văn nghệ & Lễ hội mùa hè", "Các dịp lễ hội & cuối tuần cao điểm", "Tuyến phố trang trí cờ hoa rực rỡ đón khách du lịch trong và ngoài nước.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Kem cuộn, chè thái, bánh tráng nướng, xiên nướng hải sản ngay bên trong Chợ Đêm.",
                    "Nem nướng, bánh căn và hải sản tại phố Nguyễn Thị Minh Khai – Hùng Vương liền kề.",
                    "Nước mía sầu riêng và trà tắc khổng lồ dọc lối vào chợ."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên hỏi giá trước khi ăn uống hoặc mua quà lưu niệm và giữ cẩn thận tư trang nơi đông người.",
                    "Mang theo tiền mặt lẻ để thanh toán nhanh tại các quầy đồ ăn vặt nhỏ.",
                    "Gửi xe ở khu vực bãi xe được niêm yết giá rõ ràng bên ngoài phố đi bộ."
                });
                return;
            }

            if (ContainsKey(name, "Bảo Đại"))
            {
                SetFacts(vm, "07:00 – 17:30 hằng ngày", "08:00 – 10:00 hoặc 15:30 – 17:00", "Khoảng 20.000đ – 50.000đ (tùy khu vực mở cửa)", "1 – 1,5 giờ",
                    "Tọa lạc trên đồi Cảnh Long ở cuối đường Trần Phú (khu vực Cầu Đá, Vĩnh Nguyên), ngay sát Viện Hải dương học Nha Trang.");
                vm.Highlights.AddRange(new[]
                {
                    "Quần thể 5 ngôi biệt thự Pháp cổ xây từ năm 1923 gắn với vua Bảo Đại và Nam Phương Hoàng hậu.",
                    "Kiến trúc Đông – Tây tinh tế với ban công rộng mở hướng trọn ra vịnh Nha Trang.",
                    "Khuôn viên đồi xanh rợp bóng phượng vĩ, hoa giấy và các góc ngắm biển trên cao tuyệt đẹp."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Tản bộ lên đồi Cảnh Long ngắm cảnh vịnh", "Đi dưới hàng cây xanh mát và dừng chân tại các điểm ngắm cảnh nhìn xuống cảng Cầu Đá."),
                    Step("Bước 02 • 09:00", "Tham quan kiến trúc các biệt thự cổ", "Chiêm ngưỡng biệt thự Nghinh Phong, Vọng Nguyệt cùng không gian vườn hoa cổ điển."),
                    Step("Bước 03 • 09:45", "Chụp ảnh ban công hướng biển & ghé Viện Hải dương học", "Ghi lại những bức ảnh mang hơi hướng hoài cổ rồi di chuyển sang Viện Hải dương học ngay bên dưới.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Tham quan di sản kiến trúc Lầu Bảo Đại", "Hằng ngày (theo giờ mở cửa khu di tích)", "Tìm hiểu câu chuyện lịch sử triều Nguyễn tại Nha Trang qua không gian biệt thự nghỉ dưỡng xưa."),
                    Event("Mùa hoa phượng & hoa giấy nở rộ trên đồi Cảnh Long", "Tháng 4 – Tháng 7 hằng năm", "Sắc hoa đỏ hồng nổi bật trên nền tường vàng cổ và biển xanh thu hút giới nhiếp ảnh.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán hải sản tươi sống và bún cá ven đường Trần Phú đoạn Cầu Đá.",
                    "Cà phê sân vườn hướng biển ngay gần khu vực cảng Cầu Đá – Vĩnh Nguyên.",
                    "Đặc sản chả cá, bánh bèo nóng buổi chiều khu vực Bình Tân."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Kiểm tra thông tin mở cửa từng khu vực biệt thự nếu đi vào dịp đang tu bổ cảnh quan.",
                    "Chuẩn bị mũ nón, nước suối và giày đế bệt vì có đoạn dốc thoai thoải trên đồi.",
                    "Ánh nắng buổi sáng chiếu xiên qua tán cây tạo hiệu ứng ảnh kiến trúc rất đẹp."
                });
                return;
            }

            if (ContainsKey(name, "Vân Phong"))
            {
                SetFacts(vm, "Mở cửa tự do cả ngày (nên đi theo lịch tàu/lều)", "Tháng 2 – Tháng 8 (biển êm, nắng đẹp)", "Chi phí tùy cung đường tự túc hoặc tour đảo", "1 – 2 ngày",
                    "Cách Nha Trang khoảng 60 km về phía Bắc; đi dọc Quốc lộ 1A qua đèo Cổ Mã tới huyện Vạn Ninh hoặc rẽ về bán đảo Đầm Môn.");
                vm.Highlights.AddRange(new[]
                {
                    "Vịnh biển tự nhiên rộng lớn giữ nguyên vẻ đẹp hoang sơ hiếm có của Khánh Hòa.",
                    "Điểm đến Mũi Đôi – Cực Đông trên đất liền và con đường đi bộ giữa biển Điệp Sơn.",
                    "Cung đường ven biển đèo Cổ Mã – Đầm Môn ngoạn mục với đồi cát trắng."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:00", "Chinh phục cung đường đèo Cổ Mã – Đầm Môn", "Chạy xe dọc con đường ven vịnh tuyệt đẹp với một bên là biển xanh và một bên là đồi cát trắng."),
                    Step("Bước 02 • 09:30", "Khám phá đảo Điệp Sơn hoặc bãi biển Sơn Đừng", "Đi thuyền ra đảo, trải nghiệm con đường cát nối đảo giữa biển hoặc chèo SUP trên mặt vịnh phẳng lặng."),
                    Step("Bước 03 • 12:30", "Thưởng thức hải sản bè nổi & ngắm vịnh chiều", "Ăn trưa tôm hùm, cá bớp trên bè của ngư dân địa phương trước khi quay về Nha Trang.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Hành trình đón bình minh sớm nhất tại Cực Đông – Mũi Đôi", "Quanh năm (lý tưởng Tháng 3 – 8)", "Hoạt động trekking và cắm trại đón tia nắng đầu tiên trên đất liền Việt Nam."),
                    Event("Khám phá con đường cát xuyên biển Điệp Sơn", "Theo lịch thủy triều rút hằng ngày", "Đi bộ giữa hai làn nước biển trong vắt nối liền các đảo nhỏ trong vịnh.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Tôm hùm nướng, cá bớp nấu lá giang, mực lá hấp trên các nhà bè tại Đầm Môn – Vạn Giã.",
                    "Bánh căn mực và bún cá Vạn Giã nổi tiếng vùng Bắc Khánh Hòa.",
                    "Hải sản tươi sống tại chợ Vạn Giã."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Kiểm tra lịch thủy triều lên xuống nếu dự định đi con đường cát xuyên biển tại Điệp Sơn.",
                    "Đổ đầy xăng và chuẩn bị nước uống trước khi vào đoạn đường bán đảo Đầm Môn khá vắng.",
                    "Mang theo áo khoác chống nắng, kính râm và thuê hướng dẫn viên địa phương nếu đi Mũi Đôi."
                });
                return;
            }

            if (ContainsKey(name, "Xóm Bóng"))
            {
                SetFacts(vm, "Mở cửa tự do cả ngày (ẩm thực Bờ Kè 16:00 – 23:00)", "05:30 – 07:00 (ngắm thuyền) & 17:30 – 21:00 (ăn hải sản)", "Miễn phí tham quan • Hải sản từ 80.000đ/món", "1,5 – 2,5 giờ",
                    "Nằm ngay chân Tháp Bà Ponagar tại đầu phía Bắc cầu Trần Phú – cầu Xóm Bóng, cách quảng trường trung tâm khoảng 3 km.");
                vm.Highlights.AddRange(new[]
                {
                    "Khung cảnh hàng trăm tàu cá rực rỡ sắc màu neo đậu trên cửa sông Cái dưới chân cầu Xóm Bóng.",
                    "Gắn liền với Tháp Bà Ponagar tạo nên góc ảnh giao hòa giữa di sản và đời sống ngư dân.",
                    "Phố hải sản Bờ Kè – Cù Lao sầm uất và bình dân nổi tiếng nhất của người dân Nha Trang."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 16:30", "Tham quan Tháp Bà Ponagar nhìn xuống cửa sông", "Ngắm toàn cảnh cầu Xóm Bóng, cồn Ngọc Thảo và dòng sông Cái chuyển màu ánh vàng cuối ngày."),
                    Step("Bước 02 • 17:30", "Dạo bộ trên cầu Xóm Bóng đón gió biển", "Chụp ảnh hoàng hôn trên mặt sông với đoàn thuyền đánh cá chuẩn bị ra khơi hoặc neo bến."),
                    Step("Bước 03 • 18:30", "Thưởng thức hải sản phố Bờ Kè", "Ghé dãy quán ven đường Cù Lao – Bờ Kè thưởng thức hàu nướng, sò huyết và lẩu cá tươi.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Nhịp sống bến thuyền & Làng nghề nước mắm cửa sông", "05:00 – 07:30 mỗi sáng", "Quan sát cảnh tàu cá cập bến sau chuyến ra khơi đêm và sinh hoạt mộc mạc của ngư dân."),
                    Event("Phố ẩm thực Hải sản Bờ Kè về đêm", "16:30 – 23:00 hằng tối", "Khu ẩm thực hải sản tươi sống nhộn nhịp gió mát lộng bên cửa sông Cái.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hàu nướng mỡ hành, sò huyết rang me, ốc hương hấp sả và cá bò da nướng tại đường Bờ Kè – Cù Lao.",
                    "Bánh xèo tôm mực giòn rụm và nem nướng trên đường Tháp Bà gần cầu.",
                    "Nước mắm nhĩ truyền thống mua trực tiếp tại các cơ sở lâu năm khu Cù Lao."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Khi đi bộ chụp ảnh trên cầu Xóm Bóng hãy đi gọn trên phần vỉa hè dành cho người đi bộ.",
                    "Nên xem thực đơn có niêm yết giá rõ ràng trước khi chọn hải sản tươi sống tại bể.",
                    "Rất lý tưởng để kết hợp thành chặng cuối buổi chiều sau khi thăm Hòn Chồng và Tháp Bà."
                });
                return;
            }

            // Fallback tự động cho địa điểm mới do Admin thêm vào
            vm.OpeningHours = "07:00 – 18:00 hằng ngày";
            vm.BestTimeToVisit = "Tháng 1 – Tháng 8 (mùa nắng đẹp tại Nha Trang)";
            vm.TicketInfo = "Theo quy định thực tế tại điểm tham quan";
            vm.SuggestedDuration = "1,5 – 2 giờ";
            vm.GettingThere = $"Từ trung tâm đường Trần Phú, bạn có thể di chuyển đến {place.PlaceName} tại {place.Address} bằng xe máy, taxi hoặc xe buýt nội đô.";
            vm.Highlights.AddRange(new[]
            {
                $"Điểm đến thuộc nhóm {(place.Category != null ? place.Category.CategoryName : "du lịch Nha Trang")} với cảnh quan đặc trưng.",
                "Thông tin địa chỉ rõ ràng, thuận tiện kết hợp trong lịch trình tham quan nội đô.",
                "Phù hợp cho du khách khám phá, chụp ảnh và tìm hiểu nét đẹp địa phương."
            });
            vm.SuggestedItinerary.AddRange(new[]
            {
                Step("Bước 01 • Buổi sáng", "Di chuyển & tham quan tổng quan", $"Ghé thăm {place.PlaceName} vào khung giờ sáng mát mẻ để tham quan và chụp ảnh."),
                Step("Bước 02 • Trải nghiệm chính", "Khám phá nét nổi bật tại điểm đến", "Dành thời gian tìm hiểu không gian văn hóa, cảnh quan và dịch vụ tại địa điểm."),
                Step("Bước 03 • Kết nối lân cận", "Thưởng thức ẩm thực địa phương", "Kết hợp dùng bữa với các đặc sản Nha Trang ở khu vực lân cận.")
            });
            vm.Events.Add(Event("Hoạt động tham quan & Trải nghiệm địa phương", "Hằng ngày", $"Khám phá không gian văn hóa, cảnh quan đặc trưng và các hoạt động du lịch nổi bật tại {place.PlaceName}."));
            vm.NearbyFood.AddRange(new[]
            {
                "Bún chả cá Nha Trang, nem nướng Ninh Hòa và hải sản tươi sống tại khu vực lân cận.",
                "Cà phê phố biển và các món ăn vặt địa phương."
            });
            vm.VisitorTips.AddRange(new[]
            {
                "Kiểm tra dự báo thời tiết và mang theo nước uống, kem chống nắng khi tham quan ngoài trời.",
                "Nên đi vào buổi sáng sớm hoặc chiều mát để có trải nghiệm thoải mái và ánh sáng chụp ảnh đẹp."
            });
        }

        private static void SetFacts(
            PlaceDetailViewModel vm,
            string openingHours,
            string bestTime,
            string ticketInfo,
            string duration,
            string gettingThere)
        {
            vm.OpeningHours = openingHours;
            vm.BestTimeToVisit = bestTime;
            vm.TicketInfo = ticketInfo;
            vm.SuggestedDuration = duration;
            vm.GettingThere = gettingThere;
        }

        private static bool ContainsKey(string source, string keyword)
        {
            return !string.IsNullOrEmpty(source) && source.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static PlaceEventItem Event(string title, string schedule, string summary)
        {
            return new PlaceEventItem { Title = title, Schedule = schedule, Summary = summary };
        }

        private static PlaceStepItem Step(string timeSlot, string title, string detail)
        {
            return new PlaceStepItem { TimeSlot = timeSlot, Title = title, Detail = detail };
        }
    }
}
