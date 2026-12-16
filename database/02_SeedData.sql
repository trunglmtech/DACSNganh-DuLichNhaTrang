-- ============================================================================
-- Script: 02_SeedData.sql
-- Dự án: Website Quảng bá Du lịch Nha Trang
-- Mô tả: Dữ liệu mẫu idempotent cho Users (1), Categories (5), Places (11)
--        Sử dụng ảnh thật cục bộ tại /Content/images/places/ (không dùng placeholder)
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

-- 3. Địa điểm du lịch Nha Trang (11 địa điểm thực tế, ảnh lưu cục bộ)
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
     N'Quần thể kiến trúc Chăm Pa cổ kính tọa lạc trên đồi Cù Lao bên bờ sông Cái, được xây dựng từ thế kỷ VIII đến XIII bằng gạch nung tinh xảo. Không gian linh thiêng rợp bóng cây xanh cùng tầm nhìn hướng ra cửa biển tạo nên dấu ấn văn hóa – lịch sử tiêu biểu bậc nhất tại Nha Trang. Vào dịp lễ hội tháng Ba âm lịch hằng năm, nơi đây thu hút đông đảo du khách về chiêm bái và thưởng thức nghệ thuật múa Chăm truyền thống.',
     N'/Content/images/places/thap-ba-ponagar.png',
     CAST('2026-12-01T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Mun',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Khu bảo tồn biển đầu tiên của Việt Nam nổi tiếng với làn nước xanh trong vắt như pha lê và những vách đá đen tuyền độc đáo. Dưới lòng biển Hòn Mun là hệ sinh thái san hô và cá nhiệt đới đa dạng bậc nhất vịnh Nha Trang. Du khách có thể trải nghiệm lặn biển ngắm san hô, đi bộ dưới đáy biển hoặc ngồi tàu đáy kính khám phá thế giới đại dương rực rỡ.',
     N'/Content/images/places/dao-hon-mun.png',
     CAST('2026-12-02T08:00:00' AS DATETIME2)),

    (N'Khu vui chơi & Giải trí',
     N'VinWonders Nha Trang',
     N'Đảo Hòn Tre, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Tổ hợp công viên giải trí và nghỉ dưỡng quy mô quốc tế nằm trên đảo Hòn Tre thơ mộng giữa vịnh Nha Trang. Hành trình bắt đầu ấn tượng với tuyến cáp treo vượt biển ngắm toàn cảnh thành phố từ trên cao. Bên trong công viên quy tụ hàng trăm trò chơi cảm giác mạnh, công viên nước bãi biển, khu vườn thế giới và các show diễn thực cảnh Tata Show đặc sắc vào buổi tối.',
     N'/Content/images/places/vinwonders-nha-trang.png',
     CAST('2026-12-03T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Bãi biển Trần Phú',
     N'Đường Trần Phú, Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Cung đường biển trung tâm dài hơn 7 km ôm trọn bờ cát trắng mịn và làn nước biển xanh ngọc dịu êm suốt bốn mùa. Dọc theo đại lộ Trần Phú là hàng dừa rợp bóng, công viên ven biển thoáng đãng, nhà hàng hải sản và các quảng trường sôi động. Đây là nơi lý tưởng để dạo bộ đón bình minh, tắm biển buổi sáng và hòa mình vào nhịp sống về đêm của thành phố biển.',
     N'/Content/images/places/bai-bien-tran-phu.png',
     CAST('2026-12-04T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Chùa Long Sơn',
     N'Số 22 Đường 23 Tháng 10, Phương Sơn, Nha Trang, Khánh Hòa',
     N'Ngôi cổ tự hơn một trăm năm tuổi nằm dưới chân đồi Trại Thủy, là trung tâm Phật giáo lâu đời và thanh tịnh giữa lòng Nha Trang. Vượt qua gần 200 bậc tam cấp rợp bóng cây, du khách sẽ chiêm bái tượng Kim Thân Phật Tổ màu trắng uy nghiêm cao 24 mét trên đỉnh đồi. Từ sân tượng Phật, toàn cảnh thành phố Nha Trang và dải vịnh biển xanh mở ra khoáng đạt và yên bình.',
     N'/Content/images/places/chua-long-son.png',
     CAST('2026-12-05T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Viện Hải dương học',
     N'Số 1 Cầu Đá, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Cơ sở nghiên cứu biển ra đời từ năm 1922, lưu giữ hơn 20.000 mẫu vật của hàng nghìn loài sinh vật biển quý hiếm vùng Biển Đông. Điểm nhấn thu hút mọi lứa tuổi là khu thủy cung kính sống động và bộ xương cá voi lưng gù khổng lồ dài gần 18 mét. Kiến trúc Pháp cổ hài hòa giữa khuôn viên rợp bóng cây ven biển khiến nơi đây vừa giàu giá trị giáo dục vừa rất thích hợp để tham quan chụp ảnh.',
     N'/Content/images/places/vien-hai-duong-hoc.png',
     CAST('2026-12-06T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Hòn Chồng',
     N'Đường Phạm Văn Đồng, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Quần thể những khối đá hoa cương khổng lồ xếp chồng lên nhau một cách kỳ thú, vươn mình ra làn nước biển trong xanh dưới chân đồi La San. Không gian nơi đây mang vẻ đẹp giao hòa giữa tiếng sóng vỗ rì rào và cảnh sắc núi Cô Tiên nhìn từ xa. Du khách có thể dừng chân tại nhà cổ Hội quán vịnh Nha Trang để thưởng trà và lắng nghe hòa tấu nhạc cụ dân tộc.',
     N'/Content/images/places/hon-chong.png',
     CAST('2026-12-07T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Tằm',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Hòn đảo nghỉ dưỡng yên bình nổi tiếng với bãi cát trắng trải dài bên làn nước lặng sóng và chiếc cầu gỗ vươn ra biển đầy thơ mộng. Ngoài các hoạt động thể thao biển như chèo kayak, mô tô nước và dù bay, Hòn Tằm còn thu hút du khách với tổ hợp tắm bùn khoáng trên đảo lớn nhất Việt Nam. Không khí trong lành và dịch vụ chỉn chu khiến nơi đây phù hợp cho cả gia đình lẫn cặp đôi.',
     N'/Content/images/places/dao-hon-tam.png',
     CAST('2026-12-08T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Nhà thờ Đá Nha Trang',
     N'Số 1 Thái Nguyên, Phước Tân, Nha Trang, Khánh Hòa',
     N'Nhà thờ Chính tòa Kitô Vua được xây dựng hoàn toàn bằng đá chẻ theo phong cách kiến trúc Gothic cổ điển của phương Tây trên đỉnh đồi Hoàng Lân. Các vòm cuốn cao vút, ô cửa kính màu rực rỡ và tháp chuông đồng hồ uy nghi tạo nên vẻ đẹp trang nghiêm mà lãng mạn. Đây là điểm tham quan văn hóa quen thuộc và góc chụp ảnh kiến trúc nổi tiếng giữa trung tâm thành phố.',
     N'/Content/images/places/nha-tho-da.png',
     CAST('2026-12-09T08:00:00' AS DATETIME2)),

    (N'Ẩm thực địa phương',
     N'Chợ Đầm Nha Trang',
     N'Đường Phan Bội Châu, Xương Huân, Nha Trang, Khánh Hòa',
     N'Khu chợ truyền thống lâu đời mang dấu ấn kiến trúc hình hoa sen độc đáo, gắn liền với nhịp sống buôn bán sầm uất của người dân phố biển. Du khách đến đây có thể khám phá thiên đường ẩm thực địa phương với nem nướng Ninh Hòa, bún chả cá, bánh căn và các loại hải sản tươi ngon. Ngoài ra, chợ còn bày bán phong phú hải sản khô, yến sào và quà lưu niệm đặc trưng Khánh Hòa.',
     N'/Content/images/places/cho-dam.png',
     CAST('2026-12-09T09:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Vịnh Ninh Vân',
     N'Bán đảo Hòn Mèo, Ninh Vân, Ninh Hòa, Khánh Hòa',
     N'Vịnh biển biệt lập nằm trên bán đảo Hòn Mèo cách trung tâm Nha Trang khoảng 60 km, được bao bọc bởi những dãy núi đá xanh thẫm và rừng nhiệt đới nguyên sơ. Mặt nước vịnh êm ả màu ngọc bích cùng những khu nghỉ dưỡng bằng gỗ nép mình bên triền đá mang lại trải nghiệm thư giãn riêng tư đẳng cấp. Du khách có thể chèo kayak lúc bình minh, leo núi nhẹ và ngắm hoàng hôn yên tĩnh trên biển.',
     N'/Content/images/places/vinh-ninh-van.png',
     CAST('2026-12-10T08:00:00' AS DATETIME2));

-- Cập nhật mô tả chi tiết & ảnh thật cục bộ cho các địa điểm đã tồn tại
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
