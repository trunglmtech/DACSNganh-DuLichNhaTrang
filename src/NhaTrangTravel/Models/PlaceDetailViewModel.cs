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

    public class PlaceDetailViewModel
    {
        public Place Place { get; set; }
        public List<Place> RelatedPlaces { get; set; }
        public List<string> DescriptionParagraphs { get; set; }
        public List<string> GalleryImages { get; set; }
        public string OpeningHours { get; set; }
        public string BestTimeToVisit { get; set; }
        public string TicketInfo { get; set; }
        public List<PlaceEventItem> Events { get; set; }
        public List<string> VisitorTips { get; set; }

        public static PlaceDetailViewModel Build(Place place, List<Place> relatedPlaces, string appRootPath)
        {
            var vm = new PlaceDetailViewModel
            {
                Place = place,
                RelatedPlaces = relatedPlaces ?? new List<Place>(),
                DescriptionParagraphs = SplitParagraphs(place.Description),
                GalleryImages = LoadGalleryImages(place.ImageUrl, appRootPath)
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

            if (name.IndexOf("Ponagar", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "06:00 – 17:30 hằng ngày";
                vm.BestTimeToVisit = "06:30 – 09:00 hoặc 15:30 – 17:00";
                vm.TicketInfo = "Khoảng 30.000đ / người lớn";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Lễ hội Tháp Bà Ponagar",
                        Schedule = "20 – 23/03 Âm lịch hằng năm",
                        Summary = "Lễ hội dân gian cấp quốc gia tưởng nhớ Thánh Mẫu Thiên Y A Na với nghi thức mộc dục, dâng hương, rước kiệu và biểu diễn nghệ thuật truyền thống."
                    },
                    new PlaceEventItem
                    {
                        Title = "Biểu diễn múa Chăm & nhạc cụ dân tộc",
                        Schedule = "Khung giờ sáng & chiều mỗi ngày",
                        Summary = "Các tiết mục múa đội bình nước, múa quạt cùng tiếng trống Paranưng và kèn Saranai diễn ra ngay tại sân tháp cổ."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Nên mặc trang phục lịch sự, kín đáo khi bước vào khu vực điện thờ chính của tháp.",
                    "Đi vào sáng sớm để tránh nắng gắt và dễ chụp ảnh tháp gạch đỏ trên nền trời xanh.",
                    "Có thể kết hợp tham quan Hòn Chồng và tắm bùn Tháp Bà ngay trong cùng buổi sáng."
                };
                return;
            }

            if (name.IndexOf("Hòn Mun", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "07:30 – 16:30 (theo chuyến tàu/cano)";
                vm.BestTimeToVisit = "Tháng 3 – Tháng 9 (nước trong nhất)";
                vm.TicketInfo = "Vé bảo tồn ~22.000đ + vé tàu/cano tùy tour";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Lặn biển & Bơi ngắm san hô (Snorkeling / Diving)",
                        Schedule = "Hằng ngày (08:30 – 14:30)",
                        Summary = "Khám phá rạn san hô đa sắc màu ở độ sâu 6–15 mét cùng hướng dẫn viên chuyên nghiệp tại vùng lõi bảo tồn biển."
                    },
                    new PlaceEventItem
                    {
                        Title = "Tàu đáy kính & Chèo thuyền thúng quanh đảo",
                        Schedule = "Theo lịch trình tour vịnh Nha Trang",
                        Summary = "Trải nghiệm ngắm sinh vật biển trực tiếp qua mặt kính tàu mà không cần xuống nước, phù hợp cho cả trẻ em và người lớn tuổi."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Chuẩn bị kem chống nắng thân thiện với san hô, kính râm và túi chống nước cho điện thoại.",
                    "Tuyệt đối không giẫm đạp hoặc bẻ san hô để bảo vệ hệ sinh thái khu bảo tồn biển.",
                    "Xuất phát từ cảng Vĩnh Trường vào buổi sáng (08:00) để biển êm và ánh nắng rọi rõ xuống đáy nước."
                };
                return;
            }

            if (name.IndexOf("VinWonders", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "08:30 – 21:00 hằng ngày";
                vm.BestTimeToVisit = "Cả ngày (nên ở lại xem show tối 19:30)";
                vm.TicketInfo = "Khoảng 800.000đ – 950.000đ / người lớn (gồm cáp treo)";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Siêu show thực cảnh Tata Show",
                        Schedule = "19:30 – 20:15 hằng tối",
                        Summary = "Màn trình diễn 3D mapping kết hợp âm thanh, ánh sáng, pháo hoa và hàng trăm diễn viên tại Quảng trường Thần Thoại."
                    },
                    new PlaceEventItem
                    {
                        Title = "Nhạc nước & Diễu hành Carnival",
                        Schedule = "Khung giờ chiều & tối trong ngày",
                        Summary = "Chương trình nhạc nước kết hợp laser bên vịnh biển và đoàn diễu hành sắc màu qua các khu lâu đài."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Nên đi sớm từ 08:30 để trải nghiệm khu trò chơi cảm giác mạnh trước khi trời nắng gắt.",
                    "Mang theo đồ bơi và khăn tắm nếu dự định vui chơi tại Công viên nước Vịnh Phao Nổi.",
                    "Kiểm tra giờ chạy cáp treo hoặc tàu cao tốc lượt về vào buổi tối sau khi kết thúc Tata Show."
                };
                return;
            }

            if (name.IndexOf("Trần Phú", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "Mở cửa tự do 24/7";
                vm.BestTimeToVisit = "05:15 – 07:30 (bình minh) & 17:00 – 21:00";
                vm.TicketInfo = "Miễn phí (chỉ tính phí nếu thuê dù/ghế hoặc chơi thể thao biển)";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Festival Biển Nha Trang – Khánh Hòa",
                        Schedule = "Tổ chức định kỳ 2 năm/lần (tháng 6)",
                        Summary = "Chuỗi sự kiện văn hóa, diễu hành đường phố, lễ hội ánh sáng, pháo hoa và ẩm thực lớn nhất tỉnh diễn ra dọc Quảng trường 2/4 và đường Trần Phú."
                    },
                    new PlaceEventItem
                    {
                        Title = "Chợ đêm & Không gian đi bộ ven biển",
                        Schedule = "18:00 – 22:30 hằng tối",
                        Summary = "Khu vực gần Quảng trường 2/4 và Tháp Trầm Hương sôi động với ẩm thực đường phố, đồ lưu niệm và biểu diễn nghệ thuật cộng đồng."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Đón bình minh trên bãi biển Trần Phú từ khoảng 05:15 là trải nghiệm đẹp và dịu mát nhất trong ngày.",
                    "Chú ý khu vực có cờ báo an toàn và lực lượng cứu hộ trực bãi khi tắm biển.",
                    "Có thể thuê xe đạp đôi dạo sepanjang đại lộ Trần Phú vào buổi tối mát mẻ."
                };
                return;
            }

            if (name.IndexOf("Long Sơn", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "07:00 – 17:30 hằng ngày";
                vm.BestTimeToVisit = "07:30 – 10:00 hoặc 15:30 – 17:00";
                vm.TicketInfo = "Miễn phí tham quan";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Đại lễ Phật Đản & Vu Lan báo hiếu",
                        Schedule = "Rằm tháng 4 & Rằm tháng 7 Âm lịch",
                        Summary = "Chùa đón đông đảo Phật tử và du khách về tụng kinh, thả hoa đăng và chiêm bái cầu bình an."
                    },
                    new PlaceEventItem
                    {
                        Title = "Lễ hội đầu xuân & Chiêm bái Kim Thân Phật Tổ",
                        Schedule = "Mùng 1 – Rằm tháng Giêng hằng năm",
                        Summary = "Không gian văn hóa tâm linh đầu năm tại ngôi cổ tự hơn trăm năm tuổi giữa trung tâm Nha Trang."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Mặc trang phục lịch sự (qua đầu gối, có tay áo) khi vào chính điện và khu tượng Phật.",
                    "Mang giày thể thao hoặc dép đế mềm để leo gần 200 bậc tam cấp lên đỉnh đồi Trại Thủy.",
                    "Nên giữ trật tự và hỏi người dân địa phương trước khi mua nhang lễ để tránh người chèo kéo ngoài cổng."
                };
                return;
            }

            if (name.IndexOf("Hải dương học", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "06:00 – 18:00 hằng ngày";
                vm.BestTimeToVisit = "08:00 – 11:00 sáng";
                vm.TicketInfo = "Khoảng 40.000đ / người lớn, 20.000đ / sinh viên";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Trưng bày chuyên đề Sinh vật Biển Đông & Hoàng Sa – Trường Sa",
                        Schedule = "Phục vụ hằng ngày trong giờ mở cửa",
                        Summary = "Giới thiệu mẫu vật quý hiếm, hệ sinh thái biển Việt Nam và mô hình tài nguyên biển đảo phục vụ tham quan học tập."
                    },
                    new PlaceEventItem
                    {
                        Title = "Tham quan khu Thủy cung & Bộ xương Cá voi khổng lồ",
                        Schedule = "Hằng ngày (06:00 – 18:00)",
                        Summary = "Chiêm ngưỡng cá mập, rùa biển, hải quỳ sống cùng bộ xương cá voi lưng gù dài 18 mét nổi tiếng."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Không gõ vào thành kính bể nuôi và tắt đèn flash khi chụp ảnh để bảo vệ các loài sinh vật biển.",
                    "Vị trí ngay gần cảng Cầu Đá nên rất thuận tiện kết hợp đi trước hoặc sau chuyến tham quan đảo.",
                    "Mang theo thẻ sinh viên (nếu có) để được áp dụng mức vé ưu đãi tại quầy."
                };
                return;
            }

            if (name.IndexOf("Hòn Chồng", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "07:00 – 19:00 hằng ngày";
                vm.BestTimeToVisit = "06:30 – 08:30 hoặc 16:00 – 17:30";
                vm.TicketInfo = "Khoảng 30.000đ / người lớn";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Biểu diễn nhạc cụ dân tộc tại Hội quán Vịnh Nha Trang",
                        Schedule = "Nhiều suất diễn sáng & chiều mỗi ngày",
                        Summary = "Thưởng thức tiếng đàn đá Khánh Sơn, đàn tranh, đàn bầu, sáo trúc và đàn T'rưng ngay bên bờ biển."
                    },
                    new PlaceEventItem
                    {
                        Title = "Ngắm bình minh & triển lãm ảnh vịnh biển",
                        Schedule = "Hằng ngày",
                        Summary = "Không gian nhà cổ trưng bày các bức ảnh tư liệu về Nha Trang xưa và nay cùng góc chụp ghềnh đá tuyệt đẹp."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Nên đi giày có độ bám tốt khi di chuyển trên các tảng đá hoa cương gần mép sóng.",
                    "Đừng bỏ lỡ suất hòa tấu nhạc cụ dân tộc miễn phí trong khuôn viên Hội quán.",
                    "Buổi sáng sớm ánh nắng chiếu xiên lên bãi đá và mặt biển rất đẹp để chụp ảnh."
                };
                return;
            }

            if (name.IndexOf("Hòn Tằm", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "08:00 – 17:00 (theo khung tàu ra đảo)";
                vm.BestTimeToVisit = "Tháng 1 – Tháng 9 (nắng ấm, biển êm)";
                vm.TicketInfo = "Gói tham quan / tắm bùn khoảng 350.000đ – 750.000đ";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Trải nghiệm Tắm bùn khoáng trên đảo & Hồ bơi vô cực",
                        Schedule = "Hằng ngày (08:30 – 16:30)",
                        Summary = "Thư giãn trong bồn bùn khoáng nóng, ôn tuyền thủy liệu pháp và hồ Jacuzzi hướng thẳng ra vịnh Nha Trang."
                    },
                    new PlaceEventItem
                    {
                        Title = "Thể thao biển & Đi bộ dưới đáy biển (Seawalker)",
                        Schedule = "Theo khung giờ tại khu Bãi Biển A",
                        Summary = "Tham gia dù bay, mô tô nước, chèo kayak hoặc đi bộ ngắm cá dưới đáy biển."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Đặt trước combo gồm cano hai chiều, tắm bùn và ăn trưa buffet để tiết kiệm chi phí.",
                    "Chuẩn bị sẵn đồ bơi gọn nhẹ và kem chống nắng khi sử dụng khu tắm bùn và hồ khoáng.",
                    "Chụp ảnh check-in tại cây cầu gỗ Hòn Tằm vào đầu giờ sáng hoặc cuối giờ chiều khi vắng khách."
                };
                return;
            }

            if (name.IndexOf("Nhà thờ Đá", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "05:30 – 17:00 (trừ giờ hành lễ riêng)";
                vm.BestTimeToVisit = "08:00 – 10:30 hoặc 14:30 – 16:30";
                vm.TicketInfo = "Miễn phí tham quan (chỉ giữ gìn trật tự tôn nghiêm)";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Thánh lễ cuối tuần & Các dịp lễ lớn",
                        Schedule = "Thứ Bảy & Chủ Nhật hằng tuần",
                        Summary = "Tiếng chuông ngân vang từ tháp chuông cổ và không khí hành lễ trang nghiêm của cộng đồng giáo dân Nha Trang."
                    },
                    new PlaceEventItem
                    {
                        Title = "Lễ Giáng Sinh (Noel) tại Nhà thờ Chính tòa",
                        Schedule = "Đêm 24/12 hằng năm",
                        Summary = "Toàn bộ khuôn viên đá cổ được trang hoàng hang đá, cây thông và ánh đèn rực rỡ thu hút đông đảo người dân và du khách."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Giữ yên lặng, tắt chuông điện thoại và ăn mặc lịch sự khi vào bên trong thánh đường.",
                    "Kiểm tra trước khung giờ mở cửa đón khách du lịch để tránh trùng lúc đang cử hành thánh lễ.",
                    "Vị trí ngay ngã sáu trung tâm, dễ dàng kết hợp ghé Chùa Long Sơn và Chợ Đầm."
                };
                return;
            }

            if (name.IndexOf("Chợ Đầm", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "05:00 – 18:30 hằng ngày";
                vm.BestTimeToVisit = "06:30 – 10:00 (ăn sáng & mua hải sản tươi)";
                vm.TicketInfo = "Miễn phí vào cổng";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Phiên chợ sáng hải sản & Ẩm thực địa phương",
                        Schedule = "05:30 – 10:00 mỗi ngày",
                        Summary = "Thưởng thức bún chả cá, bánh canh, nem nướng và chọn mua hải sản khô, mực rim me đặc sản Khánh Hòa."
                    },
                    new PlaceEventItem
                    {
                        Title = "Không khí mua sắm Tết & Mùa lễ hội du lịch",
                        Schedule = "Tháng Chạp & Mùa hè (Tháng 6 – 8)",
                        Summary = "Khu chợ tròn hoa sen rực rỡ sắc màu đặc sản, bánh mứt và sản phẩm thủ công mỹ nghệ biển đảo."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Nên hỏi giá trước và thương lượng nhẹ nhàng khi mua sắm đồ lưu niệm hoặc hải sản khô làm quà.",
                    "Nếu mua hải sản khô mang lên máy bay, hãy nhờ tiểu thương đóng gói hút chân không kỹ.",
                    "Gửi xe ở bãi giữ xe chính thức quanh khu chợ để yên tâm dạo chơi và ăn uống."
                };
                return;
            }

            if (name.IndexOf("Ninh Vân", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                vm.OpeningHours = "Mở cửa hằng ngày (di chuyển bằng tàu/cano)";
                vm.BestTimeToVisit = "Tháng 2 – Tháng 8 (biển lặng, nắng đẹp)";
                vm.TicketInfo = "Chi phí tùy lịch trình tàu cano hoặc khu nghỉ dưỡng";
                vm.Events = new List<PlaceEventItem>
                {
                    new PlaceEventItem
                    {
                        Title = "Chèo Kayak bình minh & Ngắm hoàng hôn trên vịnh",
                        Schedule = "05:30 – 07:30 & 17:00 – 18:15 hằng ngày",
                        Summary = "Trải nghiệm mặt vịnh phẳng lặng như gương giữa núi đá xanh thẫm và rừng nhiệt đới nguyên sơ."
                    },
                    new PlaceEventItem
                    {
                        Title = "Lặn ngắm san hô & Trekking nhẹ bán đảo Hòn Mèo",
                        Schedule = "Theo lịch trình nghỉ dưỡng hoặc tour ngày",
                        Summary = "Khám phá hệ sinh thái ven bờ trong xanh và những con đường mòn xuyên rừng ven biển."
                    }
                };
                vm.VisitorTips = new List<string>
                {
                    "Đặt trước phương tiện đưa đón (cano hoặc xe trung chuyển) vì khu vực tách biệt với đất liền.",
                    "Mang theo giày đi bộ nhẹ, kính râm và máy ảnh để ghi lại cảnh bình minh trên vịnh.",
                    "Giữ gìn vệ sinh môi trường biển và hạn chế rác thải nhựa dùng một lần khi tham quan vịnh."
                };
                return;
            }

            // Fallback tự động cho địa điểm mới do Admin thêm vào
            vm.OpeningHours = "07:00 – 18:00 hằng ngày";
            vm.BestTimeToVisit = "Tháng 1 – Tháng 8 (mùa nắng đẹp tại Nha Trang)";
            vm.TicketInfo = "Theo quy định thực tế tại điểm tham quan";
            vm.Events = new List<PlaceEventItem>
            {
                new PlaceEventItem
                {
                    Title = "Hoạt động tham quan & Trải nghiệm địa phương",
                    Schedule = "Hằng ngày",
                    Summary = $"Khám phá không gian văn hóa, cảnh quan đặc trưng và các hoạt động du lịch nổi bật tại {place.PlaceName}."
                }
            };
            vm.VisitorTips = new List<string>
            {
                "Kiểm tra dự báo thời tiết và mang theo nước uống, kem chống nắng khi tham quan ngoài trời.",
                "Nên đi vào buổi sáng sớm hoặc chiều mát để có trải nghiệm thoải mái và ánh sáng chụp ảnh đẹp."
            };
        }

    }
}
