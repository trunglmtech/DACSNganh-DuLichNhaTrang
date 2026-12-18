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

            // 1. Viện Hải Dương học
            if (ContainsKey(name, "Hải Dương học"))
            {
                SetFacts(vm, "06:00 – 18:00 hằng ngày", "08:00 – 11:00 sáng", "40.000đ / người lớn • 20.000đ / sinh viên", "1,5 – 2 giờ",
                    "Nằm tại số 1 Cầu Đá ở cuối phía Nam đường Trần Phú, cách trung tâm khoảng 5 km; thuận tiện đi bằng xe buýt số 04, taxi hoặc xe máy.");
                vm.Highlights.AddRange(new[]
                {
                    "Bảo tàng sinh vật biển lâu đời nhất Việt Nam (thành lập năm 1922) với hơn 20.000 mẫu vật.",
                    "Khu \"thủy cung thu nhỏ\" nuôi dưỡng cá mập, rùa biển, san hô và bộ xương cá voi dài gần 18 mét.",
                    "Gian trưng bày tư liệu quý giá khẳng định chủ quyền biển đảo Hoàng Sa, Trường Sa."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Tham quan khu thủy cung ngoài trời & trong nhà", "Quan sát cá mập, rùa biển, cá đuối, san hô sống và các loài cá rạn rực rỡ."),
                    Step("Bước 02 • 09:15", "Phòng mẫu vật & Bộ xương Cá voi", "Khám phá bộ sưu tập mẫu vật Biển Đông và chiêm ngưỡng bộ xương cá voi lưng gù khổng lồ."),
                    Step("Bước 03 • 10:00", "Tư liệu Hoàng Sa – Trường Sa & khuôn viên Pháp cổ", "Tìm hiểu lịch sử nghiên cứu biển và chụp ảnh bên tòa nhà kiến trúc cổ rợp bóng cây.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Trưng bày chuyên đề Tài nguyên Biển đảo Việt Nam", "Mở cửa hằng ngày", "Giới thiệu tư liệu lịch sử và đa dạng sinh học vùng biển Hoàng Sa – Trường Sa."),
                    Event("Hoạt động giáo dục trải nghiệm đại dương", "Các ngày trong tuần", "Tìm hiểu công tác bảo tồn rùa biển và hệ sinh thái rạn san hô cho học sinh, sinh viên.")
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
                    "Mang theo thẻ học sinh, sinh viên để được áp dụng mức vé ưu đãi tại quầy.",
                    "Rất thuận tiện kết hợp tham quan ngay trước hoặc sau khi đi tàu ra Hòn Một, Hòn Miễu tại cảng Cầu Đá."
                });
                return;
            }

            // 2. Công viên giải trí VinWonders Nha Trang
            if (ContainsKey(name, "VinWonders"))
            {
                SetFacts(vm, "08:30 – 21:00 hằng ngày", "Cả ngày (ở lại xem show tối 19:30)", "800.000đ – 950.000đ / người lớn (gồm cáp treo)", "1 ngày trọn vẹn",
                    "Đi taxi hoặc xe buýt số 04 đến cảng Vinpearl tại khu vực Cầu Đá, sau đó đi tuyến cáp treo vượt biển dài hơn 3.300m sang đảo Hòn Tre.");
                vm.Highlights.AddRange(new[]
                {
                    "Tuyến cáp treo vượt biển dài hơn 3.300m ngắm trọn vịnh Nha Trang từ trên cao.",
                    "Cung Điện Hải Vương kỳ ảo, Vịnh phao nổi, Công viên nước ngọt trên biển và Zipline kỷ lục.",
                    "Bánh xe bầu trời cao 120m và đại nhạc cảnh Tata Show lúc 19:30 mỗi tối."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Vượt cáp treo & chơi cảm giác mạnh", "Check-in lâu đài Fairy Land, thử đường trượt Zipline và các trò chơi ngoài trời buổi sáng."),
                    Step("Bước 02 • 12:30", "Cung Điện Hải Vương & Công viên nước", "Ăn trưa nghỉ mát, tham quan thủy cung và vui chơi tại Vịnh phao nổi buổi chiều."),
                    Step("Bước 03 • 17:30", "Bánh xe bầu trời & Tata Show buổi tối", "Ngắm hoàng hôn trên vịnh từ cabin vòng quay rồi thưởng thức Tata Show tại Quảng trường Thần Thoại.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Siêu show thực cảnh Tata Show", "19:30 – 20:15 hằng tối", "Màn trình diễn 3D mapping kết hợp âm thanh, ánh sáng, pháo hoa và hàng trăm diễn viên."),
                    Event("Nhạc nước & Diễu hành Carnival", "Buổi chiều & đầu tối", "Chương trình nhạc nước laser bên vịnh biển và đoàn diễu hành sắc màu qua các quảng trường.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hệ thống nhà hàng buffet và ẩm thực đường phố ngay trong VinWonders & Vinpearl Harbour.",
                    "Các quán hải sản khu vực Cầu Đá – Vĩnh Nguyên sau khi trở về đất liền.",
                    "Kem mát và đồ uống giải khát dọc lối đi Fairy Land."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Xem trước lịch diễn các show trong ngày để sắp xếp lộ trình hợp lý giữa các phân khu.",
                    "Mang theo đồ bơi, khăn tắm và dép kẹp nếu tham gia công viên nước bãi biển.",
                    "Kiểm tra giờ chạy cáp treo hoặc tàu cao tốc lượt về sau khi kết thúc Tata Show."
                });
                return;
            }

            // 3. Tháp Bà Ponagar
            if (ContainsKey(name, "Ponagar"))
            {
                SetFacts(vm, "06:00 – 17:30 hằng ngày", "06:30 – 09:00 hoặc 15:30 – 17:00", "Khoảng 30.000đ / người lớn", "1,5 – 2 giờ",
                    "Cách trung tâm đường Trần Phú khoảng 3 km về phía Bắc; đi dọc đường Trần Phú qua cầu Trần Phú và cầu Xóm Bóng khoảng 10 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Quần thể kiến trúc Chăm Pa cổ kính từ thế kỷ VIII tôn thờ Nữ thần Ponagar (Mẹ Xứ Sở).",
                    "Kỹ thuật xếp gạch nung đỏ khít mạch không lộ vữa cùng khu Mandapa 4 hàng cột bát giác.",
                    "Tầm nhìn bao quát dòng sông Cái, cầu Xóm Bóng và thuyền cá neo đậu."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:00", "Dạo khu Mandapa & chụp ảnh tháp gạch", "Leo bậc thang đá cổ lên sân tháp vào buổi sáng khi nắng nhẹ chiếu rực màu gạch đỏ."),
                    Step("Bước 02 • 07:45", "Chiêm bái Tháp Chính & xem múa Chăm", "Tham quan điện thờ Nữ thần Thiên Y A Na, tìm hiểu phù điêu cổ và xem múa Chăm."),
                    Step("Bước 03 • 08:30", "Ngắm sông Cái & ghé khu tắm bùn Tháp Bà", "Nhìn xuống cửa sông Cái từ phía Đông sân tháp rồi thưởng thức đặc sản quanh đường 2/4.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lễ hội Tháp Bà Ponagar", "20 – 23/03 Âm lịch hằng năm", "Di sản văn hóa phi vật thể quốc gia với nghi thức mộc dục, dâng hương, rước kiệu và hát văn."),
                    Event("Biểu diễn múa Chăm & nhạc cụ dân tộc", "Khung giờ sáng & chiều mỗi ngày", "Điệu múa đội bình nước, múa quạt cùng trống Paranưng và kèn Saranai ngay tại sân tháp.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Bún chả cá & bánh canh chả cá trên đường 2 Tháng 4 ngay gần cổng Tháp Bà.",
                    "Hải sản tươi sống bình dân dọc Bờ Kè – Cù Lao bên bờ sông Cái.",
                    "Bánh căn mực, bánh xèo hải sản buổi chiều quanh khu vực Vĩnh Phước."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mặc trang phục lịch sự, kín đáo khi bước vào điện thờ chính bên trong tháp.",
                    "Đi sớm trước 09:00 để tránh nắng gắt và tránh khung giờ đoàn khách du lịch đông.",
                    "Không chạm tay lên các mảng phù điêu gạch cổ nhằm giữ gìn di sản."
                });
                return;
            }

            // 4. Hòn Tằm Nha Trang
            if (ContainsKey(name, "Hòn Tằm"))
            {
                SetFacts(vm, "08:00 – 17:00 (theo khung tàu ra đảo)", "Tháng 1 – Tháng 9 (nắng đẹp, biển lặng)", "Gói tham quan / tắm bùn 350.000đ – 750.000đ", "Nửa ngày – 1 ngày",
                    "Nằm cách trung tâm Nha Trang khoảng 7 km về phía Đông Nam; đi cano cao tốc từ cảng Hòn Tằm / cảng Vĩnh Trường mất khoảng 15 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Hòn đảo rộng hơn 110 ha với bãi cát trắng mịn và cây cầu gỗ hướng biển thơ mộng.",
                    "Khu tắm bùn khoáng trên đảo lớn nhất Việt Nam thiết kế theo ruộng bậc thang.",
                    "Đa dạng trò chơi dưới nước: chèo kayak, mô tô nước, dù bay và đi bộ dưới đáy biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 09:00", "Đi cano ra đảo & check-in cầu gỗ", "Chụp ảnh trên cầu gỗ Hòn Tằm và tắm biển tại bãi cát trắng khu Bãi Biển A."),
                    Step("Bước 02 • 11:30", "Thưởng thức buffet trưa & nghỉ mát", "Dùng bữa trưa hải sản – món Việt tại nhà hàng hướng biển dưới rặng dừa xanh."),
                    Step("Bước 03 • 13:30", "Tắm bùn khoáng & hồ bơi vô cực", "Ngâm bùn khoáng nóng, tắm ôn tuyền thủy liệu pháp và thư giãn tại hồ Jacuzzi.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Tắm bùn khoáng & Ôn tuyền thủy liệu pháp trên đảo", "08:30 – 16:30 hằng ngày", "Chăm sóc sức khỏe trong các bồn bùn giữa thiên nhiên nhìn thẳng ra vịnh Nha Trang."),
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

            // 5. Hòn Chồng
            if (ContainsKey(name, "Hòn Chồng"))
            {
                SetFacts(vm, "07:00 – 19:00 hằng ngày", "06:30 – 08:30 hoặc 16:00 – 17:30", "30.000đ / người lớn", "1 – 1,5 giờ",
                    "Cách trung tâm khoảng 3,5 km về phía Bắc; qua cầu Trần Phú rẽ vào đường Phạm Văn Đồng là thấy khu danh thắng bên phải.");
                vm.Highlights.AddRange(new[]
                {
                    "Quần thể bãi đá hoa cương khổng lồ xếp chồng tự nhiên kỳ thú ngay sát mặt biển.",
                    "Khối đá in dấu bàn tay năm ngón gắn liền với truyền thuyết dân gian xứ Trầm.",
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
                    "Ánh sáng buổi sáng sớm hoặc hoàng hôn tạo màu nước biển xanh đẹp nhất khi chụp ảnh."
                });
                return;
            }

            // 6. Đảo Khỉ Nha Trang
            if (ContainsKey(name, "Đảo Khỉ"))
            {
                SetFacts(vm, "07:30 – 16:30 hằng ngày", "08:30 – 14:30 (có nhiều suất xiếc thú)", "Khoảng 160.000đ – 220.000đ (gồm tàu 2 chiều)", "Nửa ngày (4 – 5 giờ)",
                    "Đi theo Quốc lộ 1A hướng Bắc khoảng 18 km tới bến tàu Đá Chồng (Long Phú), rồi đi tàu gỗ hoặc cano ra đảo Hòn Lao giữa vịnh Nha Phu.");
                vm.Highlights.AddRange(new[]
                {
                    "Nơi sinh sống tự nhiên của hơn 1.200 chú khỉ thân thiện giữa rừng sinh thái đảo Hòn Lao.",
                    "Các chương trình xiếc khỉ, đua chó, thi khỉ bơi lội và đường đua ProKart sôi động.",
                    "Bãi biển êm đềm, công viên phao nổi, chèo kayak và lặn ngắm san hô."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Lên tàu tại bến Đá Chồng sang vịnh Nha Phu", "Ngắm cảnh non nước vịnh Nha Phu yên bình khoảng 15 phút trước khi cập đảo."),
                    Step("Bước 02 • 09:15", "Tham quan rừng khỉ & xem biểu diễn nghệ thuật", "Dạo công viên hoa, chụp ảnh cùng đàn khỉ và xem xiếc thú lúc 09:30 / 10:30."),
                    Step("Bước 03 • 11:30", "Tắm biển, chèo kayak & ăn trưa trên đảo", "Thư giãn tại bãi biển cát trắng hoặc vui chơi công viên phao nổi trước khi về bờ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Biểu diễn Xiếc Khỉ, Khỉ bơi lội & Đua chó", "Các suất 09:30, 10:30 và 15:15 hằng ngày", "Tiết mục giải trí vui nhộn ngoài trời rất được trẻ em và gia đình yêu thích."),
                    Event("Tour kết hợp Đảo Khỉ – Suối Hoa Lan", "Khởi hành mỗi sáng tại bến Đá Chồng", "Khám phá trọn vẹn hai hòn đảo sinh thái nổi bật nhất vịnh Nha Phu trong 1 ngày.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Nhà hàng Hương Sứ ngay trên Đảo Khỉ phục vụ cơm gia đình và hải sản.",
                    "Bánh canh, nem nướng và hải sản khu vực Lương Sơn – Vĩnh Lương gần bến tàu.",
                    "Nước mía, kem mát và trái cây giải khát tại các quầy nghỉ trên đảo."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Không đeo trang sức lấp lánh, không cầm đồ ăn hở trên tay hoặc trêu chọc khỉ để tránh bị giật đồ.",
                    "Mang theo mũ nón, nước uống và giày thể thao để đi bộ thoải mái trong khu rừng đảo.",
                    "Nên kiểm tra giờ diễn của các suất xiếc thú ngay khi vừa đặt chân lên đảo."
                });
                return;
            }

            // 7. Hòn Miễu
            if (ContainsKey(name, "Hòn Miễu"))
            {
                SetFacts(vm, "07:30 – 17:00 hằng ngày", "08:30 – 14:30 (biển êm, nắng đẹp)", "Vé Bãi Tranh ~70.000đ + tàu/cano từ cảng", "Nửa ngày (3 – 4 giờ)",
                    "Là đảo gần đất liền nhất; đi tàu gỗ hoặc cano từ Cảng Du lịch Nha Trang (Vĩnh Trường) chỉ mất khoảng 10–15 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Bãi Tranh dài gần 500m độc đáo với một bên là cát trắng mịn và một bên là bãi sỏi tự nhiên.",
                    "Làng chài Trí Nguyên bình dị với hoạt động đi thuyền thúng thăm bè nuôi hải sản.",
                    "Thủy cung Trí Nguyên tạo hình con tàu hóa thạch khổng lồ."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Đi tàu ra đảo Hòn Miễu", "Khởi hành nhanh chóng từ cảng Vĩnh Trường ngắm cảnh ngư dân làng chài buổi sáng."),
                    Step("Bước 02 • 09:00", "Tắm biển & thể thao nước tại Bãi Tranh", "Check-in bãi sỏi – bãi cát đôi, tắm biển hoặc thử dù bay, mô tô nước, phao chuối."),
                    Step("Bước 03 • 11:30", "Ghé Thủy cung Trí Nguyên & ăn trưa làng chài", "Tham quan con tàu thủy cung và thưởng thức hải sản tươi sống ngay trên bè nổi.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Trải nghiệm thể thao biển tại Bãi Tranh", "Hằng ngày (08:30 – 16:00)", "Dù kéo, mô tô nước, chèo kayak và đi bộ dưới đáy biển sôi động."),
                    Event("Đi thuyền thúng & tham quan bè hải sản Trí Nguyên", "Theo lịch tour trong ngày", "Trải nghiệm chèo thuyền thúng truyền thống cùng ngư dân địa phương.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản tươi sống tự chọn ngay tại các bè nổi làng chài Trí Nguyên.",
                    "Các món nướng, gỏi cá và lẩu hải sản tại nhà hàng Bãi Tranh.",
                    "Đồ uống giải nhiệt tại các lán nghỉ dọc bờ biển."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mang theo dép có quai hậu hoặc giày đi nước nếu muốn đi lại thoải mái trên phần bãi sỏi.",
                    "Hỏi giá rõ ràng trước khi chọn hải sản trên bè nổi hoặc tham gia trò chơi biển.",
                    "Dễ dàng ghép chung trong tour 3 đảo hoặc 4 đảo vịnh Nha Trang."
                });
                return;
            }

            // 8. Hòn Một
            if (ContainsKey(name, "Hòn Một"))
            {
                SetFacts(vm, "08:00 – 16:30 (theo chuyến tàu/cano)", "Tháng 3 – Tháng 9 (nước trong, ít sóng)", "Thuê tàu/cano hoặc đi tour đảo ~250.000đ–400.000đ", "2 – 4 giờ",
                    "Nằm giữa vịnh Nha Trang; đi tàu gỗ hoặc cano xuất phát từ khu vực cảng Cầu Đá / Vĩnh Trường chỉ khoảng 10–15 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Hòn đảo nhỏ mộc mạc giữ trọn nét yên bình của làng chài ven vịnh Nha Trang.",
                    "Rạn san hô sắc màu phân bố ngay tầng nước nông sát bờ, rất dễ ngắm.",
                    "Trải nghiệm bơi ống thở, đi thuyền thúng đáy kính, mô tô nước và dù kéo."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Di chuyển từ đất liền ra Hòn Một", "Ngắm cảnh mặt vịnh xanh ngọc và những ghềnh đá nhỏ quanh đảo."),
                    Step("Bước 02 • 09:00", "Lặn ngắm san hô & đi thúng đáy kính", "Bơi ống thở hoặc ngồi thúng đáy kính quan sát rạn san hô ngay sát mặt nước."),
                    Step("Bước 03 • 11:00", "Dạo làng chài & thưởng thức hải sản", "Nghỉ mát dưới bóng cây và ăn hải sản tươi nướng của người dân địa phương.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Bơi ống thở & Thúng đáy kính ngắm san hô gần bờ", "Hằng ngày (08:30 – 15:00)", "Hoạt động nhẹ nhàng phù hợp cho cả du khách không biết bơi."),
                    Event("Giao lưu văn nghệ & tiệc trưa trên tàu du lịch", "Trong khung giờ 11:30 – 13:00", "Không khí vui tươi kết nối du khách trên hành trình khám phá các đảo.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Mực nướng, cầu gai (nhum biển) nướng mỡ hành và tôm cá tươi tại làng chài Hòn Một.",
                    "Bữa trưa hải sản trên tàu hoặc nhà bè gần khu vực đảo.",
                    "Nước dừa tươi và trái cây giải khát sau khi tắm biển."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Chuẩn bị áo phao và kính bơi nếu muốn tự do lặn ngắm san hô sát ghềnh đá.",
                    "Không giẫm chân lên rạn san hô và không xả rác xuống vùng nước quanh đảo.",
                    "Nên đi buổi sáng để mặt nước phẳng lặng và ánh nắng chiếu rõ rạn san hô."
                });
                return;
            }

            // 9. Đảo Yến - Hòn Nội
            if (ContainsKey(name, "Hòn Nội") || ContainsKey(name, "Đảo Yến"))
            {
                SetFacts(vm, "Chỉ mở cửa theo tour ngày (Tháng 3 – Tháng 9)", "Tháng 4 – Tháng 8 (trời nắng đẹp, biển êm)", "Tour trọn gói Sanest Tourist ~490.000đ–790.000đ", "1 ngày (07:30 – 15:30)",
                    "Cách đất liền khoảng 25 km; phải đặt vé tàu gỗ hoặc cano chính thức của Công ty Yến Sào Khánh Hòa xuất phát từ cảng Cầu Đá / Vĩnh Trường.");
                vm.Highlights.AddRange(new[]
                {
                    "Bãi tắm đôi độc đáo nhất Việt Nam với dải cát trắng mịn chia tách hai làn nước biển.",
                    "Hang yến tự nhiên với hàng vạn chim yến sinh sống trên các vách đá cheo leo.",
                    "Đỉnh núi Du Hạ cao 90m với góc nhìn toàn cảnh bãi tắm đôi tuyệt mỹ."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Lên tàu ra Đảo Yến - Hòn Nội", "Dùng điểm tâm nhẹ trên tàu và nghe thuyết minh về nghề khai thác yến sào Khánh Hòa."),
                    Step("Bước 02 • 09:00", "Thăm Hang Yến & tắm biển Bãi Tắm Đôi", "Check-in dải cát trắng giữa hai dòng nước ấm – mát và bơi ngắm san hô."),
                    Step("Bước 03 • 13:30", "Chinh phục đỉnh núi Du Hạ", "Leo 220 bậc thang đá lên đỉnh núi ngắm toàn cảnh bãi tắm đôi và đảo yến trước khi về bờ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Mùa tham quan du lịch Đảo Yến - Hòn Nội", "Tháng 3 – Tháng 9 hằng năm", "Khung thời gian duy nhất trong năm đảo mở cửa đón khách với số lượng giới hạn mỗi ngày."),
                    Event("Tham quan Đền thờ Tổ nghề Yến sào trên đảo", "Theo lịch trình hướng dẫn viên đoàn", "Tìm hiểu lịch sử hơn 700 năm nghề khai thác yến đảo thiên nhiên Khánh Hòa.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Chè yến hoặc nước yến sào Khánh Hòa phục vụ theo tour trên đảo.",
                    "Bữa trưa hải sản – món Việt tại nhà hàng trên đảo Hòn Nội.",
                    "Hải sản khu vực Vĩnh Trường sau khi tàu cập cảng buổi chiều."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Bắt buộc đặt tour trước ít nhất 3–7 ngày vì đảo giới hạn số lượng khách mỗi ngày.",
                    "Mang theo CMND/CCCD để làm thủ tục lên tàu tại cảng.",
                    "Mang giày thể thao nhẹ để leo lên đỉnh Du Hạ và chuẩn bị sẵn túi bảo vệ máy ảnh."
                });
                return;
            }

            // 10. Chùa Long Sơn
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
                    "Các quán ăn sáng, cà phê phố quanh khu vực Ga Nha Trang – ngã sáu."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mặc quần áo kín đáo, lịch sự khi vào chính điện và khu tượng Phật.",
                    "Chuẩn bị giày hoặc dép thoải mái để leo gần 200 bậc đá lên đỉnh đồi.",
                    "Nên giữ im lặng và từ chối lịch sự nếu gặp người chèo kéo mua nhang ngoài cổng."
                });
                return;
            }

            // 11. Hang Heo
            if (ContainsKey(name, "Hang Heo"))
            {
                SetFacts(vm, "Mở cửa tự do 24/7", "05:15 – 07:00 (bình minh) & 16:30 – 17:45", "Miễn phí tham quan", "45 – 60 phút",
                    "Cách trung tâm khoảng 16 km về phía Bắc; đi dọc đường Phạm Văn Đồng qua đèo Lương Sơn tới đoạn rẽ xuống khu bãi đá ven biển Vĩnh Lương.");
                vm.Highlights.AddRange(new[]
                {
                    "Khung cảnh thiên nhiên hoang sơ miễn phí với các khối đá sẫm màu xếp lớp gai góc.",
                    "Phông nền check-in đầy chất thơ với sóng biển trắng xóa vỗ lên triền đá đen.",
                    "Cung đường di chuyển dọc đèo Lương Sơn ngắm toàn cảnh vịnh Nha Phu tuyệt đẹp."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 05:30", "Chạy xe qua cung đường biển Phạm Văn Đồng", "Tận hưởng không khí trong lành sáng sớm dọc cung đèo biển hướng Bắc."),
                    Step("Bước 02 • 06:00", "Đón bình minh & chụp ảnh tại Hang Heo", "Ghi lại những khung hình nghệ thuật khi tia nắng đầu ngày rọi xuống ghềnh đá."),
                    Step("Bước 03 • 07:15", "Ghé chợ Vĩnh Lương hoặc ăn sáng ven đường", "Thưởng thức bánh căn, bún cá nóng hổi của người dân làng chài Lương Sơn.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Săn bình minh & hoàng hôn bên vách đá hoang sơ", "Mỗi ngày (đẹp nhất Tháng 3 – 8)", "Hoạt động yêu thích của cộng đồng nhiếp ảnh và khách du lịch tự túc."),
                    Event("Khám phá cung đường ven biển Nha Trang – Nha Phu", "Quanh năm", "Kết hợp tham quan Hang Heo, Bến Đá Chồng (Đảo Khỉ) và đèo Lương Sơn.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản tươi sống giá bình dân tại các quán dọc cảng cá Vĩnh Lương.",
                    "Bún cá, bánh căn mực sáng sớm tại khu chợ Lương Sơn.",
                    "Cà phê ngắm biển dọc đường Phạm Văn Đồng trên đường quay về trung tâm."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Mang giày thể thao có độ bám tốt vì các mỏm đá tại Hang Heo khá sắc và gồ ghề.",
                    "Chú ý quan sát thủy triều, không đứng quá sát mép đá có rêu trơn khi sóng lớn.",
                    "Mang theo nước uống và giữ gìn vệ sinh, không để lại rác tại khu vực tự nhiên."
                });
                return;
            }

            // 12. Nhà hát Đó
            if (ContainsKey(name, "Nhà hát Đó"))
            {
                SetFacts(vm, "08:00 – 22:00 (show diễn thường lúc 18:00 / 20:00)", "16:30 – 20:30 (vừa ngắm kiến trúc vừa xem show)", "Check-in ngoài trời miễn phí • Vé show từ ~350.000đ", "1,5 – 2,5 giờ",
                    "Nằm tại khu vực Bãi Tiên trên đại lộ Phạm Văn Đồng (phía Bắc cầu Trần Phú ~8 km); đi taxi, xe máy hoặc xe buýt điện rất thuận tiện.");
                vm.Highlights.AddRange(new[]
                {
                    "Kiến trúc nghệ thuật cao 20m, diện tích 2.500m² lấy cảm hứng từ chiếc đó bắt cá truyền thống.",
                    "Khán phòng 500 chỗ ngồi đạt chuẩn quốc tế chuyên biểu diễn vở rối thực cảnh \"Rối Mơ\".",
                    "Không gian quảng trường bên biển Bãi Tiên lung linh ánh đèn khi đêm xuống."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 16:45", "Check-in kiến trúc Nhà hát Đó bên biển Bãi Tiên", "Chụp ảnh cùng công trình đan nan khổng lồ soi bóng dưới ánh nắng chiều."),
                    Step("Bước 02 • 18:00", "Thưởng thức vở diễn nghệ thuật \"Rối Mơ\"", "Hòa mình vào không gian rối nước, rối cạn kết hợp nhạc cụ truyền thống sống động."),
                    Step("Bước 03 • 19:30", "Dạo quảng trường ánh sáng & ăn tối ven biển", "Ngắm Nhà hát Đó lên đèn rực rỡ và thưởng thức ẩm thực quanh khu Bãi Tiên.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Vở diễn thực cảnh đa văn hóa \"Rối Mơ\" (Life Puppets)", "Định kỳ các buổi tối trong tuần (thường 18:00)", "Kết hợp nghệ thuật rối truyền thống Việt Nam cùng dàn khí nhạc dân tộc và hiệu ứng sân khấu."),
                    Event("Lễ hội ánh sáng & Nghệ thuật đường phố Bãi Tiên", "Cuối tuần & các dịp lễ lớn", "Các hoạt động âm nhạc ngoài trời và trưng bày nghệ thuật tại quảng trường trước nhà hát.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các nhà hàng ẩm thực Việt – Âu và cà phê ngay trong khuôn viên Libera / Bãi Tiên.",
                    "Hải sản tươi sống dọc đường Phạm Văn Đồng đoạn Vĩnh Hải – Hòn Chồng.",
                    "Kem tươi, đồ uống giải khát tại khu vực quảng trường ven biển."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Đặt vé xem show \"Rối Mơ\" trực tuyến trước nếu đi vào cuối tuần hoặc mùa cao điểm.",
                    "Nên tới sớm 30–45 phút trước giờ diễn để kịp chụp ảnh kiến trúc lúc hoàng hôn.",
                    "Trang phục lịch sự, gọn gàng và giữ trật tự không quay phim có đèn flash trong khán phòng."
                });
                return;
            }

            // 13. Làng nghề Trường Sơn
            if (ContainsKey(name, "Trường Sơn"))
            {
                SetFacts(vm, "07:30 – 17:30 hằng ngày", "08:00 – 10:30 hoặc 15:00 – 17:00", "Khoảng 40.000đ – 50.000đ / người", "1,5 – 2 giờ",
                    "Tọa lạc tại số 8 Trường Sơn, phường Vĩnh Trường (gần cảng Cầu Đá và khu vực Bình Tân), cách trung tâm Trần Phú khoảng 4,5 km.");
                vm.Highlights.AddRange(new[]
                {
                    "Không gian xanh gần 2 ha quy tụ nghề gốm Lư Cấm, đan võng Nha Trang, chằm nón Diên Khánh.",
                    "Hàng trăm tác phẩm mỹ nghệ độc đáo: tranh cát, tranh thêu tay và tượng đất nung.",
                    "Trải nghiệm trực tiếp làm đồ thủ công truyền thống cùng các nghệ nhân địa phương."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Dạo khuôn viên vườn xanh & nhà cổ trưng bày", "Ngắm nhìn các công trình bằng tre gỗ và khu vườn hoa rợp bóng mát."),
                    Step("Bước 02 • 09:00", "Xem nghệ nhân trình diễn làng nghề truyền thống", "Tìm hiểu quy trình nặn gốm Lư Cấm, chằm nón lá và đan lát thủ công."),
                    Step("Bước 03 • 09:45", "Trải nghiệm tự tay làm quà lưu niệm", "Thử làm tranh cát hoặc nặn gốm và chọn mua sản phẩm thủ công mang về.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Trình diễn & Workshop trải nghiệm nghề thủ công", "Hằng ngày trong giờ mở cửa", "Du khách trực tiếp giao lưu cùng nghệ nhân làm nón, dệt chiếu và nặn gốm."),
                    Event("Không gian văn hóa Tết cổ truyền & Lễ hội dân gian", "Các dịp lễ lớn trong năm", "Tái hiện trò chơi dân gian, viết thư pháp và ẩm thực bánh truyền thống.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Thức uống thảo mộc và bánh quê truyền thống phục vụ ngay trong khuôn viên làng nghề.",
                    "Hải sản và bún cá khu vực Vĩnh Trường – cảng Cầu Đá gần kề.",
                    "Các quán ăn bình dân trên đường Võ Thị Sáu – Tô Hiệu."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Rất phù hợp cho gia đình có trẻ nhỏ và nhóm học sinh muốn trải nghiệm văn hóa địa phương.",
                    "Nên đi buổi sáng để tận hưởng không khí mát mẻ và đầy đủ quầy nghệ nhân làm việc.",
                    "Có thể kết hợp ghé Viện Hải dương học ngay gần khu vực Vĩnh Trường."
                });
                return;
            }

            // 14. Tháp Trầm Hương
            if (ContainsKey(name, "Trầm Hương"))
            {
                SetFacts(vm, "Mở cửa tự do 24/7 (khuôn viên quảng trường)", "05:30 – 07:30 hoặc 17:30 – 21:30", "Miễn phí tham quan", "30 – 60 phút",
                    "Tọa lạc ngay trung tâm Quảng trường 2/4 trên trục đường Trần Phú, đối diện các khách sạn trung tâm và liền kề bãi biển.");
                vm.Highlights.AddRange(new[]
                {
                    "Biểu tượng 6 tầng lấy ý tưởng từ hoa sen Việt Nam và cánh buồm vươn ra biển Đông.",
                    "Quảng trường 2/4 rộng lớn là tâm điểm tổ chức hầu hết sự kiện văn hóa của Nha Trang.",
                    "Vị trí trung tâm, chỉ vài bước chân tới bãi biển Trần Phú và Chợ đêm Nha Trang."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 17:15", "Check-in Tháp Trầm Hương lúc hoàng hôn", "Chụp ảnh tháp biểu tượng trong ánh chiều dịu mát hòa cùng gió biển lộng."),
                    Step("Bước 02 • 18:15", "Dạo bộ Quảng trường 2/4 lên đèn", "Ngắm cảnh biển đêm và hòa vào dòng người dạo mát tại quảng trường trung tâm."),
                    Step("Bước 03 • 19:00", "Khám phá Chợ đêm Nha Trang ngay kế bên", "Rẽ sang khu phố đi bộ thưởng thức đồ ăn vặt và mua quà lưu niệm.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lễ hội Countdown & Chương trình nghệ thuật Festival Biển", "Dịp Giao thừa & các kỳ Festival lớn", "Sân khấu ngoài trời quy mô lớn với ca nhạc, ánh sáng và pháo hoa bên bờ biển."),
                    Event("Triển lãm ảnh & Sinh hoạt văn hóa cuối tuần", "Cuối tuần & các ngày lễ lớn", "Không gian cộng đồng sôi động ngay dưới chân tháp và dọc sân quảng trường.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Ẩm thực đường phố Chợ đêm Nha Trang nằm ngay sát quảng trường.",
                    "Runam Bistro, Toastina Cafe và các quán cà phê biển dọc trục Trần Phú.",
                    "Bánh tráng nướng, kem cuộn, nước dừa tươi tại phố đi bộ buổi tối."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Khung giờ chụp ảnh đẹp nhất không ngược nắng là buổi sáng sớm (6h–8h) hoặc buổi tối lên đèn.",
                    "Có thể gửi xe tại các bãi giữ xe ven quảng trường hoặc đi bộ từ khách sạn trung tâm.",
                    "Chú ý quan sát đèn tín hiệu khi băng qua đại lộ Trần Phú vào giờ cao điểm."
                });
                return;
            }

            // 15. Bãi biển Trần Phú
            if (ContainsKey(name, "Trần Phú") && !ContainsKey(name, "cafe"))
            {
                SetFacts(vm, "Mở cửa tự do 24/7", "05:15 – 07:30 & 17:00 – 21:30", "Miễn phí tắm biển (thuê ghế/dù 50.000đ–100.000đ)", "2 – 3 giờ",
                    "Nằm ngay trục đường ven biển trung tâm thành phố Nha Trang; đi bộ từ hầu hết khách sạn hoặc bắt xe buýt, taxi.");
                vm.Highlights.AddRange(new[]
                {
                    "Bãi biển miễn phí trung tâm dài hơn 7 km với hàng dừa xanh và bờ cát trắng mịn.",
                    "Nước biển xanh ngắt, sóng êm dịu an toàn cho hoạt động tắm biển, lướt sóng và chèo thuyền.",
                    "Kết nối trực tiếp với Tháp Trầm Hương, Công viên Bạch Đằng và chuỗi quán cafe biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 05:30", "Đón bình minh & tắm biển sáng sớm", "Ngắm mặt trời mọc sau đảo Hòn Tre và hòa mình vào làn nước biển mát lành."),
                    Step("Bước 02 • 16:30", "Chơi thể thao biển & dạo công viên", "Trải nghiệm chèo SUP, dù bay, lướt sóng hoặc dạo bộ dưới hàng dừa ven bờ."),
                    Step("Bước 03 • 19:00", "Ngắm biển đêm & ghé Chợ đêm", "Dạo bộ qua Quảng trường 2/4 ngắm Tháp Trầm Hương lên đèn và thưởng thức ẩm thực.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Festival Biển Nha Trang – Khánh Hòa", "Định kỳ 2 năm/lần (Tháng 6)", "Chuỗi diễu hành đường phố, lễ hội ánh sáng, pháo hoa và ẩm thực dọc đường Trần Phú."),
                    Event("Không gian sinh hoạt cộng đồng & nghệ thuật tối cuối tuần", "18:30 – 22:00 Thứ Sáu – Chủ Nhật", "Các hoạt động biểu diễn acoustic, trượt patin và dạo phố biển nhộn nhịp.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Chuỗi cafe view biển Trần Phú: Runam Bistro, Sailing Club, Ana Beach House, Toastina.",
                    "Hải sản tươi sống dọc trục Trần Phú – Phạm Văn Đồng.",
                    "Đồ ăn vặt đường phố tại Chợ đêm Nha Trang kề bên Quảng trường 2/4."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên tắm biển ở các đoạn có chòi cứu hộ và cờ báo an toàn.",
                    "Không để tài sản có giá trị trên bãi cát không có người trông giữ khi xuống nước.",
                    "Thuê xe đạp đôi dạo dọc đại lộ Trần Phú vào buổi tối là trải nghiệm rất thư giãn."
                });
                return;
            }

            // 16. Chợ đêm Nha Trang
            if (ContainsKey(name, "Chợ đêm"))
            {
                SetFacts(vm, "18:00 – 23:00 hằng ngày", "19:30 – 21:30 (nhộn nhịp nhất)", "Miễn phí vào cổng", "1,5 – 2 giờ",
                    "Nằm ngay bên hông Trung tâm Văn hóa tỉnh trên đường Trần Phú – Hùng Vương, đi bộ 2 phút từ Quảng trường 2/4 và Tháp Trầm Hương.");
                vm.Highlights.AddRange(new[]
                {
                    "Phố đi bộ lung linh đèn lồng với hàng trăm gian hàng ẩm thực đặc sản và đồ lưu niệm.",
                    "Thiên đường món ngon phố biển: kem cuộn, cá nướng, tôm hùm và đủ loại ốc biển.",
                    "Vị trí trung tâm ngay sát bãi biển Trần Phú, rất thuận tiện dạo bộ buổi tối."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 19:00", "Dạo phố đèn lồng & thưởng thức đặc sản", "Thử kem cuộn, cá nướng, tôm hùm nướng, các loại ốc và chè sầu riêng."),
                    Step("Bước 02 • 19:45", "Khám phá gian hàng thủ công & quần áo biển", "Xem đồ mỹ nghệ vỏ ốc, trang sức ngọc trai, quần áo hoa đi biển và quà tặng."),
                    Step("Bước 03 • 20:30", "Ra bờ biển Trần Phú hóng gió đêm", "Đi bộ vài bước ra Quảng trường 2/4 thư giãn trong tiếng sóng biển rì rào.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Không gian Phố đi bộ & Ẩm thực đêm Nha Trang", "18:00 – 23:00 mỗi tối", "Tụ điểm vui chơi, mua sắm và thưởng thức đặc sản buổi tối sôi động nhất khu trung tâm."),
                    Event("Hoạt động giao lưu văn nghệ & Lễ hội mùa hè", "Các dịp lễ hội & cuối tuần cao điểm", "Tuyến phố trang trí cờ hoa rực rỡ đón khách du lịch trong và ngoài nước.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Kem cuộn Thái Lan, cá nướng, tôm hùm, ốc biển hấp xào ngay bên trong Chợ đêm.",
                    "Nem nướng, bánh căn và hải sản tại phố Nguyễn Thị Minh Khai – Hùng Vương liền kề.",
                    "Nước dừa tươi, nước mía sầu riêng dọc lối vào phố đi bộ."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Hỏi giá rõ ràng trước khi gọi món ăn hoặc mua quà lưu niệm và giữ gìn tư trang nơi đông người.",
                    "Mang theo tiền mặt lẻ để thanh toán thuận tiện tại các quầy đồ ăn vặt nhỏ.",
                    "Gửi xe ở các bãi giữ xe chính thức có niêm yết giá bên ngoài cổng chợ đêm."
                });
                return;
            }

            // 17. Nhà thờ Đá
            if (ContainsKey(name, "Nhà thờ Đá"))
            {
                SetFacts(vm, "05:30 – 17:00 (trừ giờ hành lễ riêng)", "08:00 – 10:30 hoặc 14:30 – 16:30", "Miễn phí tham quan", "45 – 60 phút",
                    "Tọa lạc ngay trung tâm nút giao ngã sáu (đầu đường Thái Nguyên & Nguyễn Trãi), cách bãi biển Trần Phú khoảng 1,5 km.");
                vm.Highlights.AddRange(new[]
                {
                    "Công trình lịch sử mang đậm kiến trúc Gothic phương Tây cổ kính bằng đá lập thể.",
                    "Tháp chuông gắn chiếc đồng hồ lớn nhìn về bốn hướng và các ô cửa kính màu nghệ thuật.",
                    "Lối bậc thang đá cổ kính trên đỉnh đồi Hoàng Lân giữa lòng thành phố."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Tản bộ lên lối bậc thang đá cổ", "Ngắm mặt tiền tháp chuông cao vút và hàng tượng Thánh dọc hành lang đá."),
                    Step("Bước 02 • 08:50", "Chiêm ngưỡng không gian thánh đường", "Bước vào bên trong ngắm mái vòm nhọn Gothic và ánh sáng qua cửa kính màu."),
                    Step("Bước 03 • 09:15", "Chụp ảnh sân trước & đi tiếp Ga Nha Trang", "Ghi lại những bức ảnh kiến trúc ấn tượng rồi dạo sang Ga Nha Trang hoặc Chùa Long Sơn gần đó.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Thánh lễ cuối tuần", "Thứ Bảy & Chủ Nhật hằng tuần", "Không khí trang nghiêm cùng tiếng chuông cổ ngân vang giữa trung tâm Nha Trang."),
                    Event("Đại lễ Giáng Sinh (Noel)", "Đêm 24/12 hằng năm", "Nhà thờ được trang hoàng hang đá và đèn hoa lung linh thu hút đông đảo người dân.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cà phê cổ điển, bánh mì chảo và bún bò trên đường Thái Nguyên – Lê Thành Phương.",
                    "Chè thập cẩm và ăn vặt quanh khu vực ngã sáu Nha Trang.",
                    "Quán nem nướng và bún cá nổi tiếng trên đường Lê Hồng Phong – Nguyễn Thị Minh Khai."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Ăn mặc lịch sự, đi nhẹ nói khẽ và không làm phiền khi đang cử hành thánh lễ.",
                    "Gửi xe đúng nơi quy định và hỏi giá rõ ràng quanh khu vực chân đồi.",
                    "Ánh sáng buổi sáng (8h–10h) chiếu vào mặt tiền đá rất đẹp, không bị ngược sáng."
                });
                return;
            }

            // 18. Công viên Bạch Đằng
            if (ContainsKey(name, "Bạch Đằng"))
            {
                SetFacts(vm, "Mở cửa tự do 24/7", "05:30 – 07:30 hoặc 16:30 – 19:00", "Miễn phí tham quan", "45 – 60 phút",
                    "Nằm ngay trên đường Trần Phú đoạn gần cầu Trần Phú (khu vực tượng đài Trần Hưng Đạo), dễ dàng đi bộ hoặc gửi xe ven công viên.");
                vm.Highlights.AddRange(new[]
                {
                    "Công viên xanh rộng 8.000m² xây từ thập niên 60–70 thế kỷ XX tưởng nhớ Trần Hưng Đạo.",
                    "Tượng đài Trần Hưng Đạo uy nghiêm cao 10m hướng mặt thẳng ra biển Đông.",
                    "Không gian thảm cỏ xanh rợp bóng cây lý tưởng cho đi dạo, tập thể dục và picnic."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 16:30", "Chiêm ngưỡng tượng đài Đức Thánh Trần", "Tìm hiểu dấu ấn lịch sử của tượng đài cao 10m bên bờ biển Nha Trang."),
                    Step("Bước 02 • 17:00", "Tản bộ dưới tán cây & picnic trên thảm cỏ", "Thư giãn trên ghế đá, hít thở gió biển trong lành và ngắm mặt biển chiều."),
                    Step("Bước 03 • 18:00", "Dạo nối tiếp dọc đường Trần Phú", "Tiếp tục đi bộ về phía Quảng trường 2/4 hoặc các quán cà phê ven biển.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lễ dâng hương tưởng niệm Đức Thánh Trần Hưng Đạo", "Ngày 20/08 Âm lịch hằng năm", "Các đoàn thể và người dân Nha Trang tới dâng hương tri ân tại tượng đài."),
                    Event("Sinh hoạt thể thao & thư giãn cộng đồng", "Sáng sớm & chiều mát mỗi ngày", "Không gian xanh quen thuộc cho đi bộ, yoga và dã ngoại gia đình.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cà phê ven biển và kem mát dọc đường Trần Phú đối diện công viên.",
                    "Bánh mì, bún cá và nước giải khát trên đường Nguyễn Thị Minh Khai – Trần Phú.",
                    "Chuỗi nhà hàng hải sản phía Nam đường Trần Phú."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên ghé vào sáng sớm hoặc chiều muộn để tránh nắng trưa và đón gió biển mát mẻ.",
                    "Giữ gìn cảnh quan xanh sạch nếu tổ chức picnic nhẹ trên thảm cỏ.",
                    "Rất thuận tiện kết hợp trong lịch trình dạo biển Trần Phú – Tháp Trầm Hương."
                });
                return;
            }

            // 19. Ga Nha Trang
            if (ContainsKey(name, "Ga Nha Trang"))
            {
                SetFacts(vm, "Hoạt động 24/7 theo giờ tàu (check-in đẹp 07:00–17:00)", "07:30 – 09:30 hoặc 15:30 – 17:00", "Miễn phí chụp ảnh khu vực mặt tiền", "30 – 45 phút",
                    "Tọa lạc tại số 17 đường Thái Nguyên ngay nút giao ngã sáu trung tâm thành phố, cách Nhà thờ Đá chỉ khoảng 200m đi bộ.");
                vm.Highlights.AddRange(new[]
                {
                    "Nhà ga lịch sử xây dựng từ năm 1936 thời Pháp thuộc với kiến trúc châu Âu cổ kính.",
                    "Mặt tiền gam màu nâu đỏ và kem hoài niệm cùng các ô cửa vòm cao cân xứng.",
                    "Tọa độ chụp ảnh phong cách retro được giới trẻ và nhiếp ảnh gia đặc biệt yêu thích."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:00", "Dạo Công viên Võ Văn Ký trước sân ga", "Ngắm toàn cảnh mặt tiền kiến trúc Pháp cổ giữa hàng cây xanh mát."),
                    Step("Bước 02 • 08:20", "Chụp ảnh phong cách hoài niệm tại sảnh & mặt tiền", "Ghi lại khung hình với đồng hồ tròn cổ điển và tường gạch nâu đỏ."),
                    Step("Bước 03 • 08:45", "Đi bộ sang Nhà thờ Đá & Chùa Long Sơn", "Ba công trình kiến trúc – văn hóa nằm trên cùng trục đường Thái Nguyên rất tiện tham quan.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Hoạt động đón các chuyến tàu du lịch Bắc – Nam", "Theo lịch trình đường sắt hằng ngày", "Nhịp sống đặc trưng của nhà ga hơn 90 năm tuổi bên bờ biển miền Trung."),
                    Event("Check-in du lịch đường sắt & ảnh cưới cổ điển", "Quanh năm", "Bối cảnh kiến trúc xưa nổi bật ngay giữa trung tâm đô thị.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các quán cà phê cổ điển, bánh mì ốp la và bún bò ngay trên đường Thái Nguyên.",
                    "Quán phở, hủ tiếu và đồ ăn vặt khu vực ngã sáu – công viên Võ Văn Ký.",
                    "Dễ dàng di chuyển sang khu ẩm thực đường Lê Thánh Tôn gần đó."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Tuân thủ hướng dẫn của nhân viên nhà ga và không tự ý vào khu vực đường ray nếu không có vé tàu.",
                    "Trang phục tông trắng, be hoặc cổ điển rất hợp với nền tường nâu đỏ – kem của nhà ga.",
                    "Buổi sáng sớm lượng xe cộ phía trước sân ga ít hơn, dễ chụp ảnh toàn cảnh."
                });
                return;
            }

            // 20. Đảo Hòn Mun
            if (ContainsKey(name, "Hòn Mun"))
            {
                SetFacts(vm, "07:30 – 16:30 (theo chuyến tàu/cano)", "Tháng 3 – Tháng 9 (biển êm, nước trong)", "Vé bảo tồn ~22.000đ + tàu/cano 200.000đ–450.000đ", "Nửa ngày (4 – 5 giờ)",
                    "Di chuyển tới Cảng Du lịch Nha Trang (Vĩnh Trường), sau đó đi tàu gỗ khoảng 45 phút hoặc cano cao tốc khoảng 20 phút ra khu bảo tồn biển.");
                vm.Highlights.AddRange(new[]
                {
                    "Khu bảo tồn biển sở hữu hệ sinh thái san hô đa dạng bậc nhất Việt Nam do WWF đánh giá.",
                    "Nước biển xanh trong thấy đáy cùng những vách đá đen tuyền như gỗ mun.",
                    "Trải nghiệm lặn bình khí, đi tàu đáy kính và không khí sôi động của bar nổi trên biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:00", "Xuất bến tại cảng Vĩnh Trường", "Lên cano hoặc tàu gỗ băng qua vịnh Nha Trang ngắm nhìn các đảo hai bên."),
                    Step("Bước 02 • 08:45", "Lặn biển hoặc đi tàu đáy kính", "Bơi ống thở / lặn bình khí cùng huấn luyện viên ngắm các rạn san hô nhiều màu sắc."),
                    Step("Bước 03 • 11:00", "Trải nghiệm bar nổi & dùng bữa trưa vịnh", "Tham gia hoạt động giao lưu trên mặt biển và ăn trưa hải sản trước khi về bờ.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Lặn biển ngắm san hô & Đi tàu đáy kính", "Hằng ngày (08:30 – 14:30)", "Khám phá hơn 350 loài san hô cùng đàn cá nhiệt đới tại vùng lõi bảo tồn biển."),
                    Event("Trải nghiệm Bar nổi trên vịnh Nha Trang", "Trong khung giờ 11:30 – 13:30", "Hoạt động âm nhạc và thưởng thức đồ uống độc đáo ngay giữa mặt nước xanh.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Bữa trưa hải sản trên tàu hoặc bè nổi khu vực vịnh Nha Trang.",
                    "Cơm niêu hoặc hải sản tươi sống gần khu vực cảng Vĩnh Trường – Phước Long.",
                    "Nước trái cây và dừa tươi giải nhiệt trên tàu."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Ưu tiên kem chống nắng thân thiện san hô (reef-safe) và mang túi chống nước cho điện thoại.",
                    "Tuyệt đối không giẫm chân lên san hô hoặc tự ý mang vỏ ốc, san hô ra khỏi khu bảo tồn.",
                    "Chọn đi cano buổi sáng và chuẩn bị thuốc chống say nếu dễ say sóng."
                });
                return;
            }

            // 21. Bãi Trũ
            if (ContainsKey(name, "Bãi Trũ"))
            {
                SetFacts(vm, "07:30 – 17:00 (theo chuyến tàu/cano)", "Tháng 2 – Tháng 8 (biển phẳng lặng)", "Miễn phí tắm biển • Chi phí tàu/cano từ đất liền", "Nửa ngày (3 – 4 giờ)",
                    "Tọa lạc trên đảo Hòn Tre hướng về đất liền; đi tàu gỗ hoặc cano từ cảng Cầu Đá / Vĩnh Trường mất khoảng 15–20 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Bãi biển yên bình trên đảo Hòn Tre với làn nước trong vắt nhìn rõ đáy cát trắng.",
                    "Không gian làng chài nhỏ mộc mạc nằm nép mình ngay dưới chân núi.",
                    "Hoạt động lặn ngắm san hô gần bờ, lướt sóng và bay dù lượn."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Ra đảo Hòn Tre tới Bãi Trũ", "Tận hưởng làn gió mát và ngắm thành phố Nha Trang từ phía đảo Hòn Tre."),
                    Step("Bước 02 • 09:00", "Tắm biển & lặn ngắm san hô gần bờ", "Bơi lội trong làn nước êm dịu hoặc trải nghiệm dù lượn, lướt sóng."),
                    Step("Bước 03 • 11:30", "Dạo làng chài & thưởng thức hải sản", "Ghé các quán nhỏ ven làng chài thưởng thức hải sản tươi đánh bắt trong ngày.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Thể thao biển: Dù lượn & Lướt sóng trên vịnh", "Hằng ngày (09:00 – 16:00)", "Trải nghiệm cảm giác bay trên mặt nước xanh trong trước dãy núi Hòn Tre."),
                    Event("Trải nghiệm đời sống làng chài đảo Hòn Tre", "Buổi sáng hằng ngày", "Gặp gỡ ngư dân hiền hòa và tìm hiểu nghề đánh bắt ven đảo.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản tươi sống chế biến tại chỗ bởi các hộ gia đình làng chài Bãi Trũ.",
                    "Tôm nướng, mực hấp gừng và cháo hải sản nóng hổi.",
                    "Nước dừa tươi giải khát ngay dưới các lán nghỉ ven biển."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Chủ động liên hệ trước lịch tàu/cano đón trả hai chiều nếu đi theo nhóm tự túc.",
                    "Mang theo đồ bơi, khăn tắm, kính râm và kem chống nắng.",
                    "Giữ gìn vệ sinh bãi biển chung và không xả rác vào khu vực làng chài."
                });
                return;
            }

            // 22. Đầm Bấy
            if (ContainsKey(name, "Đầm Bấy"))
            {
                SetFacts(vm, "08:00 – 16:30 (theo tour/cano)", "Tháng 3 – Tháng 9 (nắng ráo, biển lặng)", "Chi phí thuê cano hoặc đi theo tour vịnh", "Nửa ngày (3 – 4 giờ)",
                    "Nằm ở phía Đông Nam đảo Hòn Tre; đi cano từ đất liền mất khoảng 20–25 phút men theo sườn đảo.");
                vm.Highlights.AddRange(new[]
                {
                    "Vịnh nhỏ hoang sơ với bờ cát trắng mịn thoai thoải và mặt nước xanh lặng sóng.",
                    "Được bao bọc bởi núi đá nên biển rất nông và êm, lý tưởng để bơi lội thư giãn.",
                    "Điểm chụp ảnh thiên nhiên và lặn ngắm san hô yên tĩnh tách biệt đám đông."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Đi cano vòng qua phía Đông Nam Hòn Tre", "Ngắm những vách núi đá tự nhiên dựng đứng bên mặt biển xanh thẫm."),
                    Step("Bước 02 • 09:00", "Tắm biển & lặn ngắm san hô tại Đầm Bấy", "Bơi lội trong vùng nước êm phẳng lặng và chụp ảnh cùng bãi cát mịn."),
                    Step("Bước 03 • 11:30", "Nghỉ mát & ăn trưa hải sản", "Thư giãn dưới rặng cây xanh mát trước khi tiếp tục hành trình vịnh.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Bơi lội & Lặn ngắm san hô tự nhiên", "Hằng ngày trong giờ nắng đẹp", "Trải nghiệm vùng biển êm ả phù hợp cho mọi lứa tuổi."),
                    Event("Chèo SUP & Du thuyền dã ngoại vịnh", "Theo lịch trình du thuyền vịnh Nha Trang", "Tận hưởng không gian riêng tư giữa thiên nhiên hoang sơ.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Các món hải sản nướng và cơm trưa theo lịch tour tại Đầm Bấy.",
                    "Trái cây tươi và nước giải khát chuẩn bị sẵn cho chuyến dã ngoại.",
                    "Hải sản ven cảng Vĩnh Trường sau khi quay về đất liền."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Đầm Bấy còn khá hoang sơ nên hãy chuẩn bị sẵn nước uống, khăn tắm và đồ cá nhân.",
                    "Mang theo máy ảnh hoặc túi chống nước để lưu lại sắc nước xanh ngọc đặc trưng.",
                    "Không để lại vỏ chai nhựa hay rác thải trên bãi cát."
                });
                return;
            }

            // 23. Khu du lịch Nha Trang Con Sẻ Tre
            if (ContainsKey(name, "Con Sẻ Tre"))
            {
                SetFacts(vm, "08:00 – 21:00 (có khu cắm trại qua đêm)", "Tháng 2 – Tháng 8 (biển êm, trời quang)", "Vé vào cổng & tàu khứ hồi ~150.000đ–300.000đ", "Nửa ngày – 1 ngày",
                    "Nằm ở phía Nam đảo Hòn Tre; đi tàu gỗ hoặc cano từ cảng Cầu Đá chỉ khoảng 10–15 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Kiến trúc làng quê Việt độc đáo khi toàn bộ nhà hàng, cầu và bàn ghế làm bằng tre.",
                    "Tích hợp nhiều hoạt động: tắm biển, lặn ngắm san hô, câu cá giải trí và cắm trại.",
                    "Tiệc nướng BBQ hải sản trên lò đá và đốt lửa trại buổi tối bên sóng biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Đi tàu ra đảo Con Sẻ Tre", "Check-in cổng làng tre mộc mạc với những bức tượng đá ngộ nghĩnh."),
                    Step("Bước 02 • 09:30", "Tắm biển, lặn san hô & câu cá giải trí", "Tham gia các trò chơi biển hoặc thử tài câu cá bên cầu tre."),
                    Step("Bước 03 • 17:30", "Tiệc nướng BBQ trên lò đá & lửa trại", "Thưởng thức hải sản nướng thơm lừng và giao lưu lửa trại buổi tối.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Tiệc nướng BBQ hải sản trên lò đá & Lửa trại đêm", "Buổi tối theo đoàn hoặc cuối tuần", "Không gian sinh hoạt tập thể ấm cúng giữa tiếng sóng biển Hòn Tre."),
                    Event("Team-building & Cắm trại dã ngoại trên đảo", "Theo nhu cầu nhóm khách", "Tổ chức trò chơi bãi biển, câu cá và ngủ lều ngắm sao đêm.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Hải sản nướng trên lò đá đặc trưng ngay tại nhà hàng Con Sẻ Tre.",
                    "Bánh xèo, gỏi cá và các món dân dã miền Trung phục vụ trên đảo.",
                    "Đồ uống giải khát tại các chòi tre hướng biển."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Đặt trước suất ăn BBQ hoặc dịch vụ lều trại nếu dự định ở lại qua buổi tối.",
                    "Mang theo đồ bơi, dép đi biển, kem chống muỗi (nếu cắm trại) và pin dự phòng.",
                    "Giữ gìn an toàn cháy nổ và vệ sinh chung tại khu vực cầu tre, bãi cát."
                });
                return;
            }

            // 24. Đảo Bình Lập
            if (ContainsKey(name, "Bình Lập"))
            {
                SetFacts(vm, "Mở cửa hằng ngày", "Tháng 3 – Tháng 8 (nắng đẹp, nước trong nhất)", "Chi phí di chuyển tự túc hoặc vé khu du lịch ~50.000đ–100.000đ", "1 ngày (hoặc 2 ngày 1 đêm)",
                    "Thuộc xã Cam Lập, vịnh Cam Ranh (cách trung tâm Nha Trang khoảng 80 km về phía Nam); đi xe máy hoặc ô tô theo Quốc lộ 1A rồi rẽ cung đường ven biển Bình Tiên – Bình Lập.");
                vm.Highlights.AddRange(new[]
                {
                    "Nằm trong nhóm Tứ Bình nổi tiếng vịnh Cam Ranh với vẻ đẹp dung dị và nguyên sơ.",
                    "Các bãi biển tuyệt đẹp: Bãi Bình Châu, Bãi Lao với nước trong vắt và san hô gần bờ.",
                    "Khung cảnh hoàng hôn yên bình bên những chiếc võng lưới và xích đu trên mặt biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Chạy xe cung đường biển hướng vịnh Cam Ranh", "Tận hưởng cảnh sắc núi đá và biển xanh trải dài trên đường vào bán đảo Cam Lập."),
                    Step("Bước 02 • 10:00", "Check-in Bãi Lao, Bãi Bình Châu & lặn san hô", "Tắm biển trong làn nước xanh ngọc và chụp ảnh với cầu gỗ, võng trên biển."),
                    Step("Bước 03 • 16:30", "Ngắm hoàng hôn & ăn hải sản vịnh Cam Ranh", "Thưởng thức tôm hùm, mực tươi trong khung cảnh hoàng hôn tĩnh lặng.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Ngắm hoàng hôn & Nghỉ dưỡng sinh thái bên vịnh", "17:00 – 18:15 mỗi ngày", "Khoảnh khắc yên bình nhất tại các khu nghỉ dưỡng gỗ sát mép nước."),
                    Event("Hành trình khám phá Tứ Bình Cam Ranh", "Quanh năm (đẹp nhất mùa hè)", "Kết hợp tham quan Bình Lập, Bình Ba, Bình Hưng và Bình Tiên.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Tôm hùm nướng phô mai, ốc mặt trăng và mực lá nướng tại các quán ven Bãi Lao.",
                    "Bánh căn hải sản và gỏi cá mai đặc trưng vùng Cam Ranh.",
                    "Nước dừa tươi và sinh tố trái cây tại các khu du lịch sinh thái ven bãi."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Đổ đầy xăng trước khi rẽ vào cung đường bán đảo Cam Lập.",
                    "Mang theo mũ rộng vành, kính râm, đồ bơi và máy ảnh sạc đầy pin.",
                    "Nên khởi hành từ sáng sớm nếu đi về trong ngày từ Nha Trang để có nhiều thời gian vui chơi."
                });
                return;
            }

            // 25. Bãi Dài
            if (ContainsKey(name, "Bãi Dài"))
            {
                SetFacts(vm, "Mở cửa tự do cả ngày", "Tháng 1 – Tháng 8 (biển êm, nắng rực rỡ)", "Miễn phí tắm biển (chi phí thuê chòi/trò chơi biển tùy chọn)", "Nửa ngày – 1 ngày",
                    "Cách trung tâm Nha Trang khoảng 20 km về phía Nam; đi dọc đại lộ Nguyễn Tất Thành qua đèo Cù Hin tuyệt đẹp chỉ mất khoảng 25–30 phút.");
                vm.Highlights.AddRange(new[]
                {
                    "Một trong 4 bãi biển đẹp nhất vịnh Cam Ranh với bờ cát trắng mịn trải dài bất tận.",
                    "Thủy triều rút tạo thành bãi cát phẳng rộng mênh mông soi bóng trời mây.",
                    "Đa dạng trò chơi trẻ trung: mô tô nước, dù bay, lướt ván và hải sản bình dân sát biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:00", "Chạy xe qua đèo Cù Hin ngắm vịnh", "Dừng chân trên đỉnh đèo Cù Hin chụp ảnh toàn cảnh biển xanh và ghềnh đá."),
                    Step("Bước 02 • 09:00", "Tắm biển & chơi thể thao nước tại Bãi Dài", "Tận hưởng bãi cát thoai thoải an toàn hoặc thử lướt ván, mô tô nước, dù bay."),
                    Step("Bước 03 • 11:30", "Ăn hải sản tươi sống ngay lán biển", "Thưởng thức sò huyết, ghẹ hấp và cá nướng trong làn gió biển mát rượi.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Hoạt động thể thao nước & Lướt sóng Bãi Dài", "Hằng ngày (08:30 – 17:00)", "Điểm tụ hội yêu thích của du khách trẻ ưa vận động trên biển."),
                    Event("Ngắm bình minh trên cung đường biển Nguyễn Tất Thành", "05:15 – 06:15 mỗi sáng", "Khung cảnh mặt trời lên thẳng từ đường chân trời biển Đông vô cùng ngoạn mục.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Ốc hương, ghẹ xanh, tôm tích và cá mú nướng tại dãy quán hải sản ven Bãi Dài.",
                    "Sá sùng nướng hoặc cháo hải sản nóng hổi sau khi tắm biển.",
                    "Dừa xiêm ướp lạnh và mía lau giải khát."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Chạy xe qua đèo Cù Hin chú ý tốc độ và dừng chụp ảnh ở đoạn lề đường rộng an toàn.",
                    "Mang theo kem chống nắng, kính râm vì bãi biển rộng mở ít bóng râm tự nhiên.",
                    "Hỏi giá thuê chòi nghỉ và hải sản theo ký trước khi gọi món."
                });
                return;
            }

            // 26. Bãi biển Dốc Lết
            if (ContainsKey(name, "Dốc Lết"))
            {
                SetFacts(vm, "Mở cửa tự do cả ngày", "Tháng 1 – Tháng 8 (nắng ấm, biển lặng)", "Miễn phí bãi công cộng (vé khu dịch vụ ~50.000đ)", "Nửa ngày – 1 ngày",
                    "Cách trung tâm Nha Trang khoảng 49 km về phía Bắc; đi xe máy hoặc ô tô theo Quốc lộ 1A qua Ninh Hòa rồi rẽ phải vào phường Ninh Hải.");
                vm.Highlights.AddRange(new[]
                {
                    "Dải cát trắng mịn dài gần 10 km cùng đồi cát thoai thoải và hàng dương xanh rì rào.",
                    "Đáy biển rất nông và sóng cực êm, cực kỳ an toàn cho trẻ nhỏ và người mới tập bơi.",
                    "Khu chợ hải sản tươi sống đánh bắt trong ngày giá bình dân ngay sát bãi biển."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Khởi hành từ Nha Trang theo cung đường Bắc", "Chạy xe khoảng 1 giờ qua đèo Rọ Tượng và những cánh đồng muối trắng Ninh Hòa."),
                    Step("Bước 02 • 09:00", "Tắm biển & nghỉ dưỡng dưới hàng dương xanh", "Tắm làn nước trong veo như ngọc và thử mô tô nước, dù bay."),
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
                    "Dừa xiêm tươi giải khát ngay dưới các lán nghỉ hàng dương."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên đi vào buổi sáng để có nắng đẹp chụp ảnh và ăn hải sản tươi nhất.",
                    "Mang theo mũ, kính râm và kem chống nắng vì bãi cát trắng phản chiếu ánh nắng mạnh.",
                    "Hỏi giá rõ ràng trước khi gọi món hải sản hoặc thuê chòi, phao bơi tại bãi."
                });
                return;
            }

            // 27. Đảo Điệp Sơn
            if (ContainsKey(name, "Điệp Sơn"))
            {
                SetFacts(vm, "07:00 – 17:00 (phụ thuộc lịch thủy triều rút)", "Tháng 12 – Tháng 6 (biển êm, con đường lộ rõ)", "Tàu/cano từ cảng Vạn Giã ~200.000đ–300.000đ khứ hồi", "1 ngày (07:00 – 16:00)",
                    "Nằm trong vịnh Vân Phong; từ Nha Trang đi theo Quốc lộ 1A khoảng 60 km ra cảng Vạn Giã (Vạn Ninh), rồi đi tàu/cano khoảng 15–30 phút ra đảo.");
                vm.Highlights.AddRange(new[]
                {
                    "Nơi duy nhất tại Việt Nam có con đường cát trắng đi bộ giữa biển dài gần 1 km.",
                    "Quần thể 3 đảo nhỏ (Hòn Bịp, Hòn Giữa, Hòn Đuốc) với làn nước trong thấy cá bơi.",
                    "Trải nghiệm chèo thuyền kayak và khám phá đời sống ngư dân làng chài Vạn Ninh."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Khởi hành tới cảng Vạn Giã ra Điệp Sơn", "Đi cano vượt qua mặt vịnh Vân Phong yên ả để đặt chân lên đảo."),
                    Step("Bước 02 • 09:30", "Đi bộ trên con đường cát xuyên biển", "Chụp ảnh check-in dọc dải cát nối giữa hai làn nước biển xanh trong."),
                    Step("Bước 03 • 12:00", "Chèo kayak & dùng bữa trưa làng chài", "Thưởng thức hải sản tươi của ngư dân địa phương trước khi về lại đất liền.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Trải nghiệm đi bộ trên con đường giữa lòng biển", "Theo khung giờ thủy triều rút mỗi ngày", "Đi bộ giữa đại dương qua 3 hòn đảo nhỏ trong vịnh Vân Phong."),
                    Event("Chèo thuyền Kayak & Tham quan làng chài Điệp Sơn", "Hằng ngày", "Tìm hiểu cuộc sống bình dị của người dân đảo và chụp ảnh cây cầu Ngọc Trai.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Mực hấp, cá nướng, ghẹ luộc và bánh xèo hải sản tại các quán dân dã trên đảo.",
                    "Bún cá Vạn Giã và bánh căn mực tại thị trấn Vạn Giã ngay gần bến tàu.",
                    "Nước mía, dừa tươi giải nhiệt trên đảo."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Quan trọng nhất: tra trước lịch thủy triều rút trong ngày để canh đúng giờ con đường cát nổi lên.",
                    "Mang dép kẹp hoặc đi chân trần trên đoạn cát, bảo quản điện thoại cẩn thận tránh rơi xuống nước.",
                    "Chuẩn bị nước uống, kem chống nắng và pin dự phòng vì điện trên đảo phát theo giờ."
                });
                return;
            }

            // 28. Vịnh Vân Phong
            if (ContainsKey(name, "Vân Phong"))
            {
                SetFacts(vm, "Mở cửa tự do cả ngày", "Tháng 2 – Tháng 8 (biển êm, nắng đẹp)", "Chi phí tùy cung đường tự túc hoặc tour đảo", "1 – 2 ngày",
                    "Cách Nha Trang khoảng 60 km về phía Bắc; đi dọc Quốc lộ 1A qua đèo Cổ Mã tới huyện Vạn Ninh hoặc rẽ về bán đảo Đầm Môn.");
                vm.Highlights.AddRange(new[]
                {
                    "Vịnh biển tự nhiên hoang sơ rộng lớn kết hợp hài hòa giữa núi, biển và nhiều đảo nhỏ.",
                    "Khí hậu ôn hòa, lý tưởng cho lướt ván, lướt sóng, chèo kayak và lặn ngắm san hô.",
                    "Gồm nhiều tọa độ nổi tiếng: Đầm Môn, Sơn Đừng, đảo Điệp Sơn và Cực Đông Mũi Đôi."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:00", "Chinh phục cung đường đèo Cổ Mã – Đầm Môn", "Chạy xe dọc con đường ven vịnh ngoạn mục với biển xanh một bên và đồi cát trắng một bên."),
                    Step("Bước 02 • 09:30", "Chèo kayak & lặn ngắm san hô quanh vịnh", "Đi thuyền khám phá bãi Sơn Đừng, lặn ngắm san hô hoặc trải nghiệm lướt ván."),
                    Step("Bước 03 • 12:30", "Thưởng thức hải sản bè nổi & ngắm hoàng hôn", "Ăn trưa tôm hùm, cá bớp trên bè ngư dân trước khi quay về Nha Trang.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Hành trình đón bình minh sớm nhất tại Cực Đông – Mũi Đôi", "Quanh năm (lý tưởng Tháng 3 – 8)", "Hoạt động trekking và cắm trại đón tia nắng đầu tiên trên đất liền Việt Nam."),
                    Event("Thể thao biển & Lặn ngắm san hô vịnh Vân Phong", "Hằng ngày vào mùa nắng", "Trải nghiệm mặt nước êm ả rất thuận lợi cho kayak và lướt sóng.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Tôm hùm nướng, cá bớp nấu lá giang, mực lá hấp trên các nhà bè tại Đầm Môn – Vạn Giã.",
                    "Bánh căn mực và bún cá Vạn Giã nổi tiếng vùng Bắc Khánh Hòa.",
                    "Hải sản tươi sống tại chợ Vạn Giã."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Đổ đầy xăng và chuẩn bị nước uống trước khi vào đoạn đường bán đảo Đầm Môn khá vắng.",
                    "Mang theo áo khoác chống nắng, kính râm và thuê hướng dẫn viên địa phương nếu đi Mũi Đôi.",
                    "Kiểm tra dự báo thời tiết biển trước khi đặt tàu tham quan các đảo ngoài vịnh."
                });
                return;
            }

            // 29. Vịnh Ninh Vân
            if (ContainsKey(name, "Ninh Vân"))
            {
                SetFacts(vm, "Mở cửa hằng ngày (di chuyển bằng tàu/cano)", "Tháng 2 – Tháng 8 (biển êm, trời trong)", "Chi phí tùy lịch trình tour ngày hoặc nghỉ dưỡng", "1 – 2 ngày",
                    "Cách trung tâm Nha Trang cũ khoảng 60 km; đi theo Quốc lộ 1A hướng Bắc tới bến tàu Đá Chồng / Cầu Đá rồi đi tàu/cano khoảng 20 phút sang bán đảo.");
                vm.Highlights.AddRange(new[]
                {
                    "Thiên đường nghỉ dưỡng yên bình với bãi biển tự nhiên trải dài và cây xanh bốn mùa.",
                    "Làn nước ngọc bích phẳng lặng, lý tưởng cho tắm biển, chèo kayak và lặn ngắm rạn san hô.",
                    "Khung cảnh bình minh và hoàng hôn lãng mạn tách biệt hoàn toàn khỏi sự ồn ào."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 08:30", "Đi cano vượt vịnh sang bán đảo Ninh Vân", "Tận hưởng gió biển mát rượi khi tiến vào vịnh xanh yên bình tách biệt phố thị."),
                    Step("Bước 02 • 10:00", "Tắm biển & lặn ngắm rạn san hô ven bờ", "Tự tay chèo thuyền kayak dọc bờ đá hoa cương và bơi ngắm san hô tự nhiên."),
                    Step("Bước 03 • 16:30", "Đi bộ đường mòn & ngắm hoàng hôn trên vịnh", "Dạo bước dưới tán rừng xanh mát và chiêm ngưỡng hoàng hôn dịu êm trên mặt biển.")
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

            // 30. Các quán cafe view đẹp đường Trần Phú
            if (ContainsKey(name, "cafe") || ContainsKey(name, "Trần Phú"))
            {
                SetFacts(vm, "06:00 – 02:00 sáng (tùy từng quán)", "07:00 – 09:30 hoặc 17:00 – 23:00", "Đồ uống từ 60.000đ – 220.000đ", "1,5 – 2,5 giờ",
                    "Trải dài ngay mặt tiền đại lộ Trần Phú (từ số 26 đến 74 Trần Phú và khuôn viên Evason Ana Mandara), rất dễ đi bộ hoặc taxi từ trung tâm.");
                vm.Highlights.AddRange(new[]
                {
                    "Runam Bistro (32–34 Trần Phú, 7h–23h): không gian châu Âu sang trọng hướng thẳng ra biển.",
                    "Cà phê Sailing Club (72–74 Trần Phú, 7h–2h): bãi cát riêng, kiến trúc tre lá và đèn vàng lãng mạn.",
                    "Ana Beach House Cafe (6h–22h) & Toastina Cafe (26–28 Trần Phú, Sheraton, 7h–22h) đậm chất Ý."
                });
                vm.SuggestedItinerary.AddRange(new[]
                {
                    Step("Bước 01 • 07:30", "Thưởng thức cà phê Ý & bánh ngọt tại Toastina hoặc Runam", "Bắt đầu buổi sáng với tách espresso đậm vị dưới tán dừa và tiếng sóng biển."),
                    Step("Bước 02 • 17:00", "Ngắm hoàng hôn tại Ana Beach House Cafe", "Chọn góc bàn trắng – xanh dương sát bờ biển để đón ánh hoàng hôn rực rỡ."),
                    Step("Bước 03 • 20:30", "Chill tối bên bãi cát riêng tại Sailing Club", "Thư giãn dưới ánh đèn vàng ấm áp cùng cocktail và âm nhạc sôi động đến khuya.")
                });
                vm.Events.AddRange(new[]
                {
                    Event("Acoustic & DJ Night bên bãi biển Sailing Club", "Hằng đêm từ 20:30 – 02:00 sáng", "Không gian âm nhạc quốc tế, múa lửa trên bãi cát riêng nổi tiếng nhất Trần Phú."),
                    Event("Giờ vàng ngắm hoàng hôn & Trà chiều ven biển", "16:30 – 18:30 mỗi ngày", "Khung giờ lý tưởng tại Ana Beach House Cafe và Runam Bistro.")
                });
                vm.NearbyFood.AddRange(new[]
                {
                    "Bánh ngọt kiểu Pháp – Ý tại Toastina Cafe và các món fusion tại Runam Bistro.",
                    "Hải sản, pizza nướng củi và cocktail nhiệt đới ngay trong khuôn viên Sailing Club.",
                    "Dễ dàng đi bộ sang Chợ đêm Nha Trang ăn vặt buổi tối."
                });
                vm.VisitorTips.AddRange(new[]
                {
                    "Nên đặt bàn sát mép biển trước nếu ghé Sailing Club hoặc Runam Bistro vào tối cuối tuần.",
                    "Kiểm tra khung giờ mở cửa riêng từng quán (Sailing Club mở tới 2h sáng, Ana mở từ 6h sáng).",
                    "Mang theo trang phục sáng màu hoặc đi biển thanh lịch để lên ảnh đẹp với nền biển xanh."
                });
                return;
            }

            // Fallback tự động cho địa điểm mới do Admin tự thêm vào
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
