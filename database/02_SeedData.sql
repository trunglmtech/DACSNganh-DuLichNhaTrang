-- ============================================================================
-- Script: 02_SeedData.sql
-- Dự án: Website Quảng bá Du lịch Nha Trang
-- Mô tả: Dữ liệu mẫu idempotent cho Users (1), Categories (5), Places (18)
--        Mỗi địa điểm có ảnh chụp thực tế lưu cục bộ và bài viết 4 đoạn chuyên sâu
-- ============================================================================

USE [NhaTrangTravel_DACS];
GO

SET NOCOUNT ON;
GO

-- 1. Tài khoản Admin mẫu (admin / Admin@123)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role)
    VALUES (
        N'admin',
        N'10000.0mISPvvzZkgk99NJMGDUSQ==.Jy/ok7BBqNukQIgujLgXGqhwzeptopRF2EUsKmtI4iw=',
        N'Quản trị viên Nha Trang',
        N'Admin'
    );
END
GO

-- 2. Danh mục địa điểm (5 danh mục)
INSERT INTO dbo.Categories (CategoryName, Description)
SELECT v.CategoryName, v.Description
FROM (VALUES
    (N'Biển & Đảo',              N'Những bãi biển cát trắng mịn, vịnh hoang sơ và các hòn đảo xanh ngọc nổi tiếng của vịnh Nha Trang và vùng phụ cận.'),
    (N'Di tích & Văn hóa',       N'Công trình kiến trúc Chăm Pa, Phật giáo, bảo tàng di sản và công trình lịch sử đặc trưng của xứ Trầm Hương.'),
    (N'Khu vui chơi & Giải trí', N'Tổ hợp vui chơi giải trí hàng đầu, cáp treo vượt biển, công viên nước và không gian nghỉ dưỡng hiện đại.'),
    (N'Ẩm thực địa phương',      N'Điểm hẹn thưởng thức hải sản tươi ngon, nem nướng, bún chả cá, chợ đêm và nét sinh hoạt làng chài truyền thống.'),
    (N'Thiên nhiên & Check-in',  N'Danh thắng thiên nhiên kỳ thú, quảng trường biểu tượng và những góc ngắm vịnh Nha Trang ấn tượng.')
) AS v(CategoryName, Description)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Categories c WHERE c.CategoryName = v.CategoryName
);
GO

-- 3. Địa điểm du lịch Nha Trang (18 địa điểm thực tế, bài viết chuyên sâu 4 đoạn)
DECLARE @NL NVARCHAR(4) = CHAR(13) + CHAR(10) + CHAR(13) + CHAR(10);

DECLARE @PlaceSeed TABLE (
    CategoryName NVARCHAR(100) NOT NULL,
    PlaceName    NVARCHAR(150) NOT NULL,
    Address      NVARCHAR(250) NOT NULL,
    Description  NVARCHAR(MAX) NOT NULL,
    ImageUrl     NVARCHAR(500) NOT NULL,
    CreatedAt    DATETIME2     NOT NULL
);

INSERT INTO @PlaceSeed (CategoryName, PlaceName, Address, Description, ImageUrl, CreatedAt)
VALUES
    (N'Di tích & Văn hóa',
     N'Tháp Bà Ponagar',
     N'Đường 2 Tháng 4, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Quần thể kiến trúc Chăm Pa cổ kính tọa lạc trên đồi Cù Lao bên bờ sông Cái, được xây dựng từ thế kỷ VIII đến XIII để thờ Nữ thần Thiên Y A Na.'
     + @NL +
     N'Khu di tích gây ấn tượng mạnh mẽ nhờ kỹ thuật xếp gạch nung đỏ khít mạch không lộ vữa, hệ thống phù điêu điêu khắc tinh xảo trên thân tháp chính cao gần 23 mét cùng khu Mandapa gồm bốn hàng cột gạch bát giác hướng thẳng ra cửa biển.'
     + @NL +
     N'Bên trong tháp chính đặt tượng Nữ thần Ponagar bằng đá hoa cương đen ngồi uy nghi trên đài sen, gắn liền với tín ngưỡng thờ Mẫu của cộng đồng người Chăm và người Việt vùng Nam Trung Bộ suốt nhiều thế kỷ.'
     + @NL +
     N'Đến Tháp Bà Ponagar, du khách không chỉ chiêm ngưỡng di sản kiến trúc nghìn năm mà còn được hòa mình vào không gian tâm linh thanh tịnh, nghe thuyết minh lịch sử vương quốc Chăm Pa và thưởng thức điệu múa đội bình nước truyền thống ngay tại sân tháp.',
     N'/Content/images/places/thap-ba-ponagar.jpg',
     CAST('2026-12-01T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Mun',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Khu bảo tồn biển đầu tiên của Việt Nam nằm ở phía Đông Nam vịnh Nha Trang, nổi tiếng với làn nước xanh trong vắt và những vách đá đen tuyền độc đáo.'
     + @NL +
     N'Nhờ sự giao thoa của hai dòng hải lưu nóng và lạnh, vùng biển quanh Hòn Mun sở hữu hơn 350 loài san hô cứng và mềm rực rỡ cùng hàng nghìn loài cá nhiệt đới, hải quỳ sống gần mặt nước tạo nên hệ sinh thái đại dương phong phú bậc nhất cả nước.'
     + @NL +
     N'Tên gọi Hòn Mun bắt nguồn từ những mỏm đá cao sừng sững có màu đen óng như gỗ mun ở phía Đông Nam đảo, nơi còn có nhiều hang yến tự nhiên cheo leo giữa sóng biển.'
     + @NL +
     N'Hòn Mun là điểm đến không thể thiếu trong hành trình vịnh Nha Trang với các trải nghiệm lặn biển có bình dưỡng khí, bơi ống thở ngắm san hô, đi tàu đáy kính và chèo thuyền thúng khám phá quanh đảo.',
     N'/Content/images/places/dao-hon-mun.jpg',
     CAST('2026-12-02T08:00:00' AS DATETIME2)),

    (N'Khu vui chơi & Giải trí',
     N'VinWonders Nha Trang',
     N'Đảo Hòn Tre, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Tổ hợp công viên giải trí và nghỉ dưỡng quy mô quốc tế trên đảo Hòn Tre, kết nối với đất liền bằng tuyến cáp treo vượt biển ngoạn mục giữa vịnh Nha Trang.'
     + @NL +
     N'Công viên được quy hoạch thành nhiều phân khu chủ đề đặc sắc như Fairy Land với lâu đài cổ tích và đường trượt Zipline dài kỷ lục, Tropical Paradise công viên nước trên bãi biển, World Garden quy tụ thực vật năm châu cùng Thủy cung Sea World.'
     + @NL +
     N'Từ khoang kính cáp treo ở độ cao hàng chục mét trên mặt biển, du khách có thể thu trọn vào tầm mắt toàn cảnh thành phố biển Nha Trang, những đoàn tàu du lịch và đường bờ biển uốn cong tuyệt đẹp.'
     + @NL +
     N'Vào buổi chiều tối, đừng bỏ lỡ khoảnh khắc ngắm hoàng hôn từ Bánh xe bầu trời cao 120 mét, dùng bữa tại khu phố ẩm thực ven vịnh và thưởng thức đại nhạc cảnh Tata Show rực rỡ ánh sáng.',
     N'/Content/images/places/vinwonders-nha-trang.jpg',
     CAST('2026-12-03T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Bãi biển Trần Phú',
     N'Đường Trần Phú, Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Cung đường biển trung tâm dài hơn 7 km uốn cong mềm mại ôm trọn bờ cát trắng mịn và làn nước xanh ngọc dịu êm suốt bốn mùa của thành phố Nha Trang.'
     + @NL +
     N'Chạy dọc theo đại lộ Trần Phú là dải công viên ven biển rợp bóng dừa, những cụm điêu khắc nghệ thuật ngoài trời, Quảng trường 2/4 rộng lớn cùng chuỗi khách sạn, quán cà phê và nhà hàng hướng biển sôi động.'
     + @NL +
     N'Nhờ vị thế được che chắn bởi vòng cung các đảo Hòn Tre, Hòn Miễu và Hòn Tằm ở ngoài khơi, sóng biển tại bãi Trần Phú thường hiền hòa, rất an toàn cho hoạt động bơi lội và vui chơi gia đình.'
     + @NL +
     N'Từ sáng sớm tinh mơ đến đêm muộn, bãi biển luôn tràn đầy sức sống với cảnh người dân tập thể dục đón bình minh, tắm biển buổi sáng, chơi dù bay, mô tô nước và dạo bộ hóng gió biển về đêm.',
     N'/Content/images/places/bai-bien-tran-phu.jpg',
     CAST('2026-12-04T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Chùa Long Sơn',
     N'Số 22 Đường 23 Tháng 10, Phương Sơn, Nha Trang, Khánh Hòa',
     N'Ngôi cổ tự hơn một trăm năm tuổi nằm dưới chân đồi Trại Thủy, là trung tâm Phật giáo lâu đời, trang nghiêm và giàu giá trị văn hóa của tỉnh Khánh Hòa.'
     + @NL +
     N'Được khởi dựng từ cuối thế kỷ XIX và trùng tu mở rộng qua nhiều giai đoạn, chùa mang đậm kiến trúc Á Đông truyền thống với mái ngói cong chạm khắc rồng phượng uyển chuyển và khoảng sân rợp bóng cây cổ thụ.'
     + @NL +
     N'Bước qua gần 200 bậc tam cấp dẫn lên đỉnh đồi, du khách lần lượt chiêm bái tượng Phật nhập Niết Bàn dài 17 mét, tháp chuông Đại Hồng Chung nặng 1.500 kg và bức tượng Kim Thân Phật Tổ màu trắng cao 24 mét tọa trên đài sen.'
     + @NL +
     N'Từ sân tượng Phật trên cao, toàn cảnh mái nhà, sông Cái và đường chân trời biển Nha Trang mở ra khoáng đạt, đem lại cảm giác tĩnh tại hiếm có giữa nhịp sống đô thị.',
     N'/Content/images/places/chua-long-son.jpg',
     CAST('2026-12-05T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Viện Hải dương học',
     N'Số 1 Cầu Đá, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Cơ sở nghiên cứu khoa học biển lâu đời nhất Việt Nam thành lập từ năm 1922, lưu giữ hơn 20.000 mẫu vật của hàng nghìn loài sinh vật vùng Biển Đông.'
     + @NL +
     N'Nằm trên khuôn viên rộng rãi sát cảng Cầu Đá, bảo tàng gây ấn tượng bởi dãy nhà kiến trúc Pháp cổ vàng nhạt hài hòa dưới tán phượng vĩ và hàng dừa xanh mát ven vịnh.'
     + @NL +
     N'Bên trong khu tham quan là hệ thống bể kính thủy cung nuôi dưỡng cá mập, rùa biển, cá đuối, san hô sống cùng gian trưng bày bộ xương cá voi lưng gù khổng lồ dài gần 18 mét và bò biển Dugong quý hiếm.'
     + @NL +
     N'Ngoài giá trị giải trí và chụp ảnh, Viện Hải dương học còn là điểm tham quan giáo dục giàu ý nghĩa với chuyên đề bảo vệ môi trường đại dương và tư liệu chủ quyền biển đảo Hoàng Sa – Trường Sa.',
     N'/Content/images/places/vien-hai-duong-hoc.jpg',
     CAST('2026-12-06T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Hòn Chồng',
     N'Đường Phạm Văn Đồng, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Quần thể những khối đá hoa cương khổng lồ xếp chồng tự nhiên lên nhau bên bờ biển phía Bắc thành phố, tạo thành mũi đá kỳ thú vươn ra vịnh Nha Trang.'
     + @NL +
     N'Gắn liền với truyền thuyết dân gian về dấu bàn tay năm ngón hằn sâu trên tảng đá lớn hướng ra biển khơi, khu danh thắng còn có bãi đá Hòn Vợ dịu dàng nằm nép mình bên cạnh và tầm nhìn thẳng sang núi Cô Tiên.'
     + @NL +
     N'Sau khi dạo bước qua những khe đá mát rượi và chụp ảnh cùng sóng biển vỗ trắng xóa dưới chân ghềnh, du khách có thể ghé thăm nhà cổ Hội quán Vịnh Nha Trang nằm ngay trên đỉnh đồi.'
     + @NL +
     N'Tại không gian nhà rường gỗ truyền thống của Hội quán, tiếng đàn đá Khánh Sơn, đàn tranh và sáo trúc ngân vang hòa cùng tiếng gió biển tạo nên trải nghiệm văn hóa khó quên.',
     N'/Content/images/places/hon-chong.jpg',
     CAST('2026-12-07T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Tằm',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Hòn đảo nghỉ dưỡng xanh mát nằm cách đất liền khoảng 7 km về phía Đông Nam, nổi tiếng với bãi cát trắng mịn, mặt biển êm ả và chiếc cầu gỗ vươn ra biển đầy thơ mộng.'
     + @NL +
     N'Điểm nhấn đặc biệt của Hòn Tằm là khu phức hợp tắm bùn khoáng trên đảo lớn nhất Việt Nam được thiết kế theo mô hình ruộng bậc thang hướng biển cùng hồ bơi vô cực và thác khoáng nóng thư giãn.'
     + @NL +
     N'Nhờ nguồn bùn khoáng thiên nhiên giàu dưỡng chất kết hợp không khí biển trong lành, nơi đây rất được các gia đình, nhóm bạn và cặp đôi lựa chọn để nghỉ dưỡng trọn ngày.'
     + @NL +
     N'Ngoài chăm sóc sức khỏe, khu bãi biển còn sôi động với các trò chơi chèo kayak, mô tô nước, bay dù lượn, phao chuối và dịch vụ đi bộ dưới đáy biển ngắm đàn cá nhiệt đới.',
     N'/Content/images/places/dao-hon-tam.jpg',
     CAST('2026-12-08T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Nhà thờ Đá Nha Trang',
     N'Số 1 Thái Nguyên, Phước Tân, Nha Trang, Khánh Hòa',
     N'Nhà thờ Chính tòa Kitô Vua tọa lạc trên đỉnh đồi Hoàng Lân giữa trung tâm thành phố, được xây dựng từ năm 1928 đến 1933 hoàn toàn bằng đá chẻ theo phong cách Gothic phương Tây.'
     + @NL +
     N'Công trình gây ấn tượng mạnh với những khối đá lập thể xếp chồng vững chãi, vòm cuốn nhọn cao vút, tháp chuông gắn chiếc đồng hồ lớn nhìn về bốn hướng và các ô cửa kính màu phản chiếu ánh nắng lung linh.'
     + @NL +
     N'Bên trong thánh đường, vòm trần cao rộng cùng ánh sáng dịu xuyên qua kính hoa hồng mang lại bầu không khí trang nghiêm, tách biệt hoàn toàn khỏi sự ồn ào của nút giao thông ngã sáu bên dưới.'
     + @NL +
     N'Lối dẫn bậc thang đá cổ kính, hàng tượng Thánh và khoảng sân hướng gió trên đồi cao khiến Nhà thờ Đá trở thành điểm tham quan kiến trúc và chụp ảnh kỷ niệm biểu tượng tại Nha Trang.',
     N'/Content/images/places/nha-tho-da.jpg',
     CAST('2026-12-09T08:00:00' AS DATETIME2)),

    (N'Ẩm thực địa phương',
     N'Chợ Đầm Nha Trang',
     N'Đường Phan Bội Châu, Xương Huân, Nha Trang, Khánh Hòa',
     N'Ngôi chợ truyền thống nổi tiếng bậc nhất phố biển với công trình chợ tròn kiến trúc mái xếp hình hoa sen độc đáo nằm ngay khu vực trung tâm.'
     + @NL +
     N'Bên trong và khu vực xung quanh chợ tập trung hàng trăm gian hàng từ hải sản tươi sống, mực một nắng, chả cá thu, yến sào Khánh Hòa cho đến quần áo và đồ thủ công mỹ nghệ làm từ vỏ ốc biển.'
     + @NL +
     N'Không chỉ là đầu mối giao thương lâu đời từ thập niên 1970, Chợ Đầm còn phản ánh sinh động nhịp sống mộc mạc, cởi mở của người dân vùng biển Nam Trung Bộ.'
     + @NL +
     N'Ghé Chợ Đầm vào buổi sáng là dịp tuyệt vời để thưởng thức trọn vẹn ẩm thực địa phương như bún chả cá, bánh canh hẹ, nem nướng Ninh Hòa, chè đậu xanh đánh và chọn mua quà đặc sản mang về.',
     N'/Content/images/places/cho-dam.jpg',
     CAST('2026-12-09T09:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Vịnh Ninh Vân',
     N'Bán đảo Hòn Mèo, Ninh Vân, Ninh Hòa, Khánh Hòa',
     N'Vịnh biển biệt lập nằm trên bán đảo Hòn Mèo cách trung tâm Nha Trang khoảng 60 km, được bao bọc bởi những dãy núi đá hoa cương xanh thẫm và rừng nguyên sinh yên bình.'
     + @NL +
     N'Nhờ địa thế tách biệt chỉ tiếp cận thuận tiện bằng cano hoặc tàu cao tốc qua vịnh, Ninh Vân giữ trọn nét hoang sơ với làn nước xanh ngọc bích phẳng lặng và những triền đá xếp tầng bên bãi cát mịn.'
     + @NL +
     N'Cảnh quan nơi đây là sự hòa quyện tinh tế giữa kiến trúc nghỉ dưỡng bằng gỗ mộc mạc nép mình bên vách núi với hệ sinh thái biển san hô ven bờ còn nguyên vẹn.'
     + @NL +
     N'Đây là điểm dừng chân lý tưởng cho du khách tìm kiếm sự riêng tư, trải nghiệm chèo kayak lúc bình minh, leo núi nhẹ ngắm toàn vịnh và thưởng thức bữa tối lãng mạn bên sóng biển.',
     N'/Content/images/places/vinh-ninh-van.jpg',
     CAST('2026-12-10T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Tháp Trầm Hương',
     N'Quảng trường 2 Tháng 4, Đường Trần Phú, Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Công trình kiến trúc biểu tượng của thành phố biển Nha Trang tọa lạc ngay trung tâm Quảng trường 2/4 bên bờ biển Trần Phú, nổi bật với dáng hình búp sen vươn cao hướng ra biển Đông.'
     + @NL +
     N'Tháp được thiết kế gồm nhiều tầng cách điệu từ hình ảnh cánh buồm, sóng biển và lõi trầm hương — sản vật quý gắn liền với danh xưng "Xứ Trầm, Biển Yến" của tỉnh Khánh Hòa.'
     + @NL +
     N'Sau đợt chỉnh trang khoác lên sắc trắng tinh khôi thanh lịch, khu vực quanh Tháp Trầm Hương trở thành điểm hẹn văn hóa cộng đồng, nơi diễn ra các sự kiện lớn, triển lãm ảnh và hoạt động chào đón năm mới.'
     + @NL +
     N'Vào sáng sớm hoặc lúc hoàng hôn buông xuống, du khách có thể dạo quảng trường đón gió biển, chụp ảnh cùng biểu tượng thành phố và dễ dàng nối bước sang chợ đêm Nha Trang ngay kế bên.',
     N'/Content/images/places/thap-tram-huong.jpg',
     CAST('2026-12-11T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Bãi biển Dốc Lết',
     N'Phường Ninh Hải, Thị xã Ninh Hòa, Khánh Hòa',
     N'Bãi biển nổi tiếng nằm về phía Bắc thành phố Nha Trang khoảng 49 km, sở hữu dải cát trắng mịn trải dài gần 10 km cùng những đồi cát thoai thoải và hàng phi lao xanh rì rào.'
     + @NL +
     N'Tên gọi Dốc Lết bắt nguồn từ những cồn cát cao ngày xưa khiến bước chân du khách như "lết" qua dốc trước khi bất ngờ mở ra mặt biển xanh ngọc rộng thênh thang trước mắt.'
     + @NL +
     N'Ưu thế lớn nhất của Dốc Lết là đáy biển thoai thoải rất nông, sóng cực êm và làn nước trong vắt, đặc biệt an toàn cho trẻ nhỏ tập bơi và những ai yêu thích tắm biển thư giãn.'
     + @NL +
     N'Sau khi tắm biển hoặc trải nghiệm mô tô nước, dù bay, du khách có thể thưởng thức hải sản tươi sống đánh bắt trong ngày như ghẹ xanh, ốc hương, mực lá nướng ngay tại các quán bình dân ven bờ.',
     N'/Content/images/places/bai-bien-doc-let.jpg',
     CAST('2026-12-12T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Bảo tàng Alexandre Yersin',
     N'Số 10 Đường Trần Phú, Xương Huân, Nha Trang, Khánh Hòa',
     N'Không gian lưu giữ di sản khoa học và cuộc đời gắn bó sâu nặng với Nha Trang của bác sĩ – nhà thám hiểm Alexandre Yersin (1863–1943), người sáng lập Viện Pasteur Nha Trang.'
     + @NL +
     N'Nằm trong khuôn viên Viện Pasteur bên bờ biển Trần Phú, bảo tàng tái hiện sinh động phòng làm việc cũ của ông Năm Yersin với bàn gỗ giản dị, kính thiên văn, máy ảnh cổ và dụng cụ thí nghiệm y học thế kỷ XIX.'
     + @NL +
     N'Hàng trăm hiện vật quý giá, thư tay viết bằng chữ Pháp nắn nót cùng những bức ảnh tư liệu về hành trình khám phá cao nguyên Lâm Viên (Đà Lạt) giúp du khách hiểu sâu sắc về nhân cách lớn của vị ân nhân xứ Trầm.'
     + @NL +
     N'Đây là điểm dừng chân tĩnh lặng, giàu chiều sâu tri thức dành cho những ai muốn tìm hiểu lịch sử hình thành đô thị Nha Trang hiện đại và tinh thần khoa học tận hiến.',
     N'/Content/images/places/bao-tang-yersin.jpg',
     CAST('2026-12-13T08:00:00' AS DATETIME2)),

    (N'Ẩm thực địa phương',
     N'Chợ Đêm Nha Trang',
     N'Đường Trần Phú & Hùng Vương (khu Phố đi bộ), Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Tuyến phố đi bộ và mua sắm sôi động bậc nhất thành phố biển khi màn đêm buông xuống, nằm ngay cạnh Trung tâm Văn hóa và Quảng trường 2/4 trên trục đường Trần Phú.'
     + @NL +
     N'Khi ánh đèn vàng ấm thắp sáng dọc hai bên dãy gian hàng mái ngói mô phỏng kiến trúc làng quê Việt, hàng trăm quầy ẩm thực, thủ công mỹ nghệ, trang sức ngọc trai và thời trang đi biển đồng loạt nhộn nhịp.'
     + @NL +
     N'Du khách có thể vừa tản bộ trong làn gió biển mát rượi vừa thưởng thức các món ăn đường phố hấp dẫn như kem cuộn, bánh tráng nướng, hải sản xiên nướng, chè thái và nước dừa tươi.'
     + @NL +
     N'Ngoài ăn uống, Chợ Đêm Nha Trang còn là nơi lý tưởng để tìm mua quà lưu niệm như tranh thêu, đồ gỗ mỹ nghệ, móc khóa vỏ sò và đặc sản Khánh Hòa đóng gói sẵn.',
     N'/Content/images/places/cho-dem-nha-trang.jpg',
     CAST('2026-12-14T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Biệt thự Bảo Đại',
     N'Đồi Cảnh Long, Đường Trần Phú, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Quần thể 5 ngôi biệt thự cổ mang kiến trúc Pháp được xây dựng từ năm 1923 trên đỉnh đồi Cảnh Long nhô ra biển, từng là nơi nghỉ dưỡng mùa hè của vua Bảo Đại và Nam Phương Hoàng hậu.'
     + @NL +
     N'Mỗi ngôi biệt thự nằm ẩn mình dưới tán cây cổ thụ xanh mát, mang tên các loài hoa quý như Xương Rồng, Bông Sứ, Bông Giấy, Phượng Vĩ và Cây Bàng, với ban công rộng hướng thẳng ra vịnh Nha Trang.'
     + @NL +
     N'Vị trí đắc địa trên sườn núi Cầu Đá giúp nơi đây sở hữu tầm nhìn bao quát cả vùng biển Hòn Miễu, Hòn Tre và con đường Trần Phú uốn lượn phía xa.'
     + @NL +
     N'Ghé thăm Biệt thự Bảo Đại là hành trình tìm về nét kiến trúc giao thoa Đông – Tây đầu thế kỷ XX, đồng thời ghi lại những bức ảnh cổ điển giữa vườn hoa và biển xanh.',
     N'/Content/images/places/biet-thu-bao-dai.jpg',
     CAST('2026-12-15T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Vịnh Vân Phong',
     N'Huyện Vạn Ninh, Tỉnh Khánh Hòa (cách trung tâm Nha Trang ~60 km về phía Bắc)',
     N'Một trong những vịnh biển tự nhiên đẹp và rộng lớn bậc nhất Việt Nam, nổi bật với hàng chục đảo lớn nhỏ, bán đảo cát trắng Đầm Môn và những dãy núi ôm trọn mặt biển xanh thẫm.'
     + @NL +
     N'Nằm khuất khỏi nhịp sống đô thị ồn ào, Vịnh Vân Phong giữ được vẻ đẹp nguyên sơ hiếm có với con đường đi bộ xuyên biển tại Điệp Sơn, mũi Đôi – cực Đông trên đất liền của Tổ quốc và những ruộng muối trắng lấp lánh.'
     + @NL +
     N'Hệ sinh thái tại đây vô cùng phong phú, kết hợp giữa rạn san hô ven đảo, bãi cát mịn dài bất tận và những làng chài bình yên sống bằng nghề nuôi tôm hùm lồng bè.'
     + @NL +
     N'Vân Phong là lựa chọn hoàn hảo cho hành trình khám phá 1–2 ngày bằng xe máy hoặc ô tô dọc cung đường ven biển tuyệt đẹp phía Bắc Khánh Hòa.',
     N'/Content/images/places/vinh-van-phong.jpg',
     CAST('2026-12-15T18:00:00' AS DATETIME2)),

    (N'Ẩm thực địa phương',
     N'Làng chài Xóm Bóng & Cửa sông Cái',
     N'Khu vực Cầu Xóm Bóng – Cù Lao, Vĩnh Thọ, Nha Trang, Khánh Hòa',
     N'Khu vực giao hòa tuyệt đẹp nơi dòng sông Cái đổ ra biển Đông ngay dưới chân cầu Xóm Bóng và Tháp Bà Ponagar, gắn liền với nghề đi biển và nghề làm nước mắm truyền thống của ngư dân Nha Trang.'
     + @NL +
     N'Từ trên cầu Xóm Bóng mới rộng mở, du khách có thể thu trọn vào ống kính bức tranh bình minh rực rỡ với hàng trăm con tàu cá sơn xanh đỏ neo đậu san sát trên mặt nước ánh vàng.'
     + @NL +
     N'Dọc theo trục đường Cù Lao – Bờ Kè bên cửa sông là thiên đường ẩm thực hải sản tươi sống bình dân, nổi tiếng với các món sò huyết, hàu nướng mỡ hành, cá bò da nướng giấy bạc và lẩu cá bớp.'
     + @NL +
     N'Kết hợp tham quan Tháp Bà Ponagar vào buổi chiều rồi dạo cầu Xóm Bóng đón gió sông và thưởng thức bữa tối hải sản bờ kè là lịch trình được người dân địa phương rất yêu thích.',
     N'/Content/images/places/xom-bong-song-cai.jpg',
     CAST('2026-12-16T08:00:00' AS DATETIME2));

-- Cập nhật thông tin & bài viết đầy đủ cho các địa điểm đã tồn tại
UPDATE p
SET p.CategoryId = c.CategoryId,
    p.Address = s.Address,
    p.Description = s.Description,
    p.ImageUrl = s.ImageUrl
FROM dbo.Places p
INNER JOIN @PlaceSeed s ON p.PlaceName = s.PlaceName
INNER JOIN dbo.Categories c ON c.CategoryName = s.CategoryName;

-- Thêm mới các địa điểm chưa có trong CSDL
INSERT INTO dbo.Places (CategoryId, PlaceName, Address, Description, ImageUrl, CreatedAt)
SELECT c.CategoryId, s.PlaceName, s.Address, s.Description, s.ImageUrl, s.CreatedAt
FROM @PlaceSeed s
INNER JOIN dbo.Categories c ON c.CategoryName = s.CategoryName
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Places p WHERE p.PlaceName = s.PlaceName
);
GO
