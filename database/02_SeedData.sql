-- ============================================================================
-- Script: 02_SeedData.sql
-- Dự án: Website Quảng bá Du lịch Nha Trang
-- Mô tả: Dữ liệu mẫu idempotent cho Users (1), Categories (5), Places (11)
--        Sử dụng ảnh chụp thực tế lưu cục bộ tại /Content/images/places/*.jpg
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
    (N'Biển & Đảo',              N'Những bãi biển cát trắng mịn, vịnh hoang sơ và các hòn đảo xanh ngọc nổi tiếng của vịnh Nha Trang.'),
    (N'Di tích & Văn hóa',       N'Công trình kiến trúc Chăm Pa, Phật giáo và di sản văn hóa – lịch sử đặc trưng của xứ Trầm Hương.'),
    (N'Khu vui chơi & Giải trí', N'Tổ hợp vui chơi giải trí hàng đầu, cáp treo vượt biển, công viên nước và không gian nghỉ dưỡng hiện đại.'),
    (N'Ẩm thực địa phương',      N'Điểm hẹn thưởng thức hải sản tươi ngon, nem nướng, bún chả cá và nét sinh hoạt chợ truyền thống.'),
    (N'Thiên nhiên & Check-in',  N'Danh thắng thiên nhiên kỳ thú, điểm nghiên cứu biển và những góc ngắm vịnh Nha Trang ấn tượng.')
) AS v(CategoryName, Description)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Categories c WHERE c.CategoryName = v.CategoryName
);
GO

-- 3. Địa điểm du lịch Nha Trang (11 địa điểm thực tế, bài viết chi tiết nhiều đoạn)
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
     N'Khu di tích gây ấn tượng bởi kỹ thuật xây dựng bằng gạch nung đỏ khít mạch không lộ vữa, hệ thống phù điêu điêu khắc tinh xảo trên thân tháp chính cao gần 23 mét cùng khu Mandapa bốn hàng cột bát giác hướng ra cửa biển.'
     + @NL +
     N'Đến Tháp Bà Ponagar, du khách không chỉ chiêm ngưỡng di sản kiến trúc nghìn năm mà còn được hòa mình vào không gian tâm linh thanh tịnh, nghe thuyết minh lịch sử vương quốc Chăm Pa và thưởng thức điệu múa truyền thống Chăm ngay tại sân tháp.',
     N'/Content/images/places/thap-ba-ponagar.jpg',
     CAST('2026-12-01T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Mun',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Khu bảo tồn biển đầu tiên của Việt Nam nằm ở phía Đông Nam vịnh Nha Trang, nổi tiếng với làn nước xanh trong vắt và những vách đá đen tuyền độc đáo.'
     + @NL +
     N'Nhờ sự giao thoa của dòng hải lưu nóng và lạnh, vùng biển quanh Hòn Mun sở hữu hơn 350 loài san hô rực rỡ cùng hàng nghìn loài cá biển, hải quỳ sống gần mặt nước tạo nên hệ sinh thái đại dương phong phú bậc nhất cả nước.'
     + @NL +
     N'Hòn Mun là điểm đến không thể thiếu trong hành trình khám phá vịnh Nha Trang với các hoạt động lặn biển có bình dưỡng khí, bơi ngắm san hô bằng ống thở, đi tàu đáy kính và chèo thuyền thúng khám phá hang đá ven đảo.',
     N'/Content/images/places/dao-hon-mun.jpg',
     CAST('2026-12-02T08:00:00' AS DATETIME2)),

    (N'Khu vui chơi & Giải trí',
     N'VinWonders Nha Trang',
     N'Đảo Hòn Tre, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Tổ hợp công viên giải trí và nghỉ dưỡng quy mô quốc tế trên đảo Hòn Tre, kết nối với đất liền bằng tuyến cáp treo vượt biển ngoạn mục giữa vịnh Nha Trang.'
     + @NL +
     N'Công viên được chia thành nhiều phân khu chủ đề hấp dẫn như Fairy Land với lâu đài cổ tích và đường trượt Zipline dài kỷ lục, Tropical Paradise công viên nước bãi biển, World Garden quy tụ thực vật năm châu cùng Thủy cung Sea World.'
     + @NL +
     N'Vào buổi chiều tối, du khách có thể ngắm toàn cảnh vịnh biển từ Bánh xe bầu trời cao 120 mét, dùng bữa tại khu ẩm thực ven biển và thưởng thức màn trình diễn thực cảnh đa phương tiện Tata Show hoành tráng.',
     N'/Content/images/places/vinwonders-nha-trang.jpg',
     CAST('2026-12-03T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Bãi biển Trần Phú',
     N'Đường Trần Phú, Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Cung đường biển trung tâm dài hơn 7 km uốn cong mềm mại ôm trọn bờ cát trắng mịn và làn nước xanh ngọc dịu êm suốt bốn mùa của thành phố Nha Trang.'
     + @NL +
     N'Chạy dọc theo đại lộ Trần Phú là dải công viên ven biển rợp bóng dừa, những tác phẩm điêu khắc nghệ thuật ngoài trời, khu quảng trường 2/4 sôi động và chuỗi khách sạn, nhà hàng hướng biển.'
     + @NL +
     N'Từ sáng sớm tinh mơ đến đêm muộn, bãi biển luôn tràn đầy sức sống với hoạt động tắm biển đón bình minh, chạy bộ ven bờ, chơi dù bay, mô tô nước và các chương trình lễ hội đường phố vào cuối tuần.',
     N'/Content/images/places/bai-bien-tran-phu.jpg',
     CAST('2026-12-04T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Chùa Long Sơn',
     N'Số 22 Đường 23 Tháng 10, Phương Sơn, Nha Trang, Khánh Hòa',
     N'Ngôi cổ tự hơn một trăm năm tuổi nằm dưới chân đồi Trại Thủy, là trung tâm Phật giáo lâu đời, trang nghiêm và giàu giá trị văn hóa của tỉnh Khánh Hòa.'
     + @NL +
     N'Sau khi tham quan chính điện mang kiến trúc Á Đông truyền thống, du khách bước lên gần 200 bậc tam cấp rợp bóng cây xanh, đi ngang qua tượng Phật nằm dài 17 mét và tháp chuông Đại Hồng Chung nặng 1.500 kg.'
     + @NL +
     N'Trên đỉnh đồi là tượng Kim Thân Phật Tổ màu trắng cao 24 mét tọa trên đài sen nhìn xuống toàn cảnh phố biển Nha Trang, mang lại cảm giác bình yên và góc ngắm thành phố rộng mở tuyệt đẹp.',
     N'/Content/images/places/chua-long-son.jpg',
     CAST('2026-12-05T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Viện Hải dương học',
     N'Số 1 Cầu Đá, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Cơ sở nghiên cứu khoa học biển lâu đời nhất Việt Nam thành lập từ năm 1922, lưu giữ hơn 20.000 mẫu vật của hàng nghìn loài sinh vật vùng Biển Đông.'
     + @NL +
     N'Khu bảo tàng nổi bật với tòa nhà kiến trúc Pháp cổ hài hòa bên bờ biển Cầu Đá, khu thủy cung ngoài trời và trong nhà nuôi dưỡng cá mập, rùa biển, san hô sống cùng bộ xương cá voi lưng gù khổng lồ dài gần 18 mét.'
     + @NL +
     N'Không chỉ là điểm tham quan check-in giàu giá trị giáo dục dành cho gia đình và học sinh, bảo tàng còn giới thiệu lịch sử chủ quyền biển đảo Hoàng Sa – Trường Sa qua các tư liệu trưng bày quý giá.',
     N'/Content/images/places/vien-hai-duong-hoc.jpg',
     CAST('2026-12-06T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Hòn Chồng',
     N'Đường Phạm Văn Đồng, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Quần thể những khối đá hoa cương khổng lồ xếp chồng tự nhiên lên nhau bên bờ biển phía Bắc thành phố, tạo thành mũi đá kỳ thú vươn ra vịnh Nha Trang.'
     + @NL +
     N'Gắn liền với truyền thuyết dân gian về dấu bàn tay năm ngón hằn sâu trên tảng đá lớn hướng ra biển khơi, khu danh thắng còn có bãi đá Hòn Vợ dịu dàng nằm nép mình bên cạnh và tầm nhìn thẳng sang núi Cô Tiên.'
     + @NL +
     N'Tại đây, du khách có thể dạo bước trên các ghềnh đá đón gió biển mát rượi, chụp ảnh lúc bình minh hoặc dừng chân tại Hội quán Vịnh Nha Trang để thưởng trà và nghe hòa tấu nhạc cụ dân tộc.',
     N'/Content/images/places/hon-chong.jpg',
     CAST('2026-12-07T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Tằm',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Hòn đảo nghỉ dưỡng xanh mát nằm cách đất liền khoảng 7 km về phía Đông Nam, nổi tiếng với bãi cát trắng mịn, mặt biển êm ả và chiếc cầu gỗ vươn ra biển đầy thơ mộng.'
     + @NL +
     N'Điểm nhấn đặc biệt của Hòn Tằm là khu phức hợp tắm bùn khoáng trên đảo lớn nhất Việt Nam được thiết kế theo mô hình ruộng bậc thang hướng biển cùng hồ bơi vô cực và thác khoáng nóng thư giãn.'
     + @NL +
     N'Ngoài nghỉ dưỡng và chăm sóc sức khỏe, du khách có thể tham gia chèo kayak, lái mô tô nước, bay dù lượn hoặc đi bộ dưới đáy biển tại khu vực cầu cảng sôi động của đảo.',
     N'/Content/images/places/dao-hon-tam.jpg',
     CAST('2026-12-08T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Nhà thờ Đá Nha Trang',
     N'Số 1 Thái Nguyên, Phước Tân, Nha Trang, Khánh Hòa',
     N'Nhà thờ Chính tòa Kitô Vua tọa lạc trên đỉnh đồi Hoàng Lân giữa trung tâm thành phố, được xây dựng từ năm 1928 đến 1933 hoàn toàn bằng đá chẻ theo phong cách Gothic phương Tây.'
     + @NL +
     N'Công trình gây ấn tượng mạnh với những khối đá lập thể xếp chồng vững chãi, vòm cuốn nhọn cao vút, tháp chuông gắn chiếc đồng hồ lớn nhìn về bốn hướng và các ô cửa kính màu phản chiếu ánh nắng lung linh.'
     + @NL +
     N'Không gian tĩnh lặng trên đồi cao cùng lối dẫn bậc thang đá cổ kính khiến Nhà thờ Đá trở thành điểm tham quan văn hóa, kiến trúc và chụp ảnh kỷ niệm yêu thích của du khách khi ghé Nha Trang.',
     N'/Content/images/places/nha-tho-da.jpg',
     CAST('2026-12-09T08:00:00' AS DATETIME2)),

    (N'Ẩm thực địa phương',
     N'Chợ Đầm Nha Trang',
     N'Đường Phan Bội Châu, Xương Huân, Nha Trang, Khánh Hòa',
     N'Ngôi chợ truyền thống nổi tiếng bậc nhất phố biển với công trình chợ tròn kiến trúc mái xếp hình hoa sen độc đáo nằm ngay khu vực trung tâm.'
     + @NL +
     N'Bên trong và khu vực xung quanh chợ tập trung hàng trăm gian hàng từ hải sản tươi sống, mực một nắng, chả cá thu, yến sào Khánh Hòa cho đến quần áo, đồ thủ công mỹ nghệ làm từ vỏ ốc biển.'
     + @NL +
     N'Ghé Chợ Đầm vào buổi sáng là dịp tuyệt vời để cảm nhận nhịp sống địa phương nhộn nhịp và thưởng thức trọn vẹn ẩm thực Nha Trang như bún chả cá, bánh canh hẹ, nem nướng Ninh Hòa và chè dân dã.',
     N'/Content/images/places/cho-dam.jpg',
     CAST('2026-12-09T09:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Vịnh Ninh Vân',
     N'Bán đảo Hòn Mèo, Ninh Vân, Ninh Hòa, Khánh Hòa',
     N'Vịnh biển biệt lập nằm trên bán đảo Hòn Mèo cách trung tâm Nha Trang khoảng 60 km, được bao bọc bởi những dãy núi đá hoa cương xanh thẫm và rừng nguyên sinh yên bình.'
     + @NL +
     N'Nhờ địa thế tách biệt chỉ tiếp cận thuận tiện bằng cano hoặc tàu gỗ cao tốc, Vịnh Ninh Vân giữ trọn nét hoang sơ với làn nước xanh ngọc bích phẳng lặng và những triền đá xếp tầng bên bãi cát mịn.'
     + @NL +
     N'Đây là điểm dừng chân lý tưởng cho du khách tìm kiếm sự riêng tư với các khu nghỉ dưỡng gỗ thân thiện thiên nhiên, trải nghiệm chèo kayak lúc bình minh, lặn ngắm san hô ven bờ và ngắm hoàng hôn tĩnh lặng.',
     N'/Content/images/places/vinh-ninh-van.jpg',
     CAST('2026-12-10T08:00:00' AS DATETIME2));

-- Cập nhật mô tả chi tiết & ảnh chụp thực tế cho các địa điểm đã tồn tại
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
