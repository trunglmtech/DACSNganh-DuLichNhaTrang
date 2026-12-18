-- ============================================================================
-- Script: 02_SeedData.sql
-- Dự án: Website Quảng bá Du lịch Nha Trang
-- Mô tả: Dữ liệu mẫu idempotent cho Users (1), Categories (5), Places (30)
--        Bám sát danh sách 30 địa điểm du lịch Nha Trang nổi tiếng trên Vinpearl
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
    (N'Di tích & Văn hóa',       N'Công trình kiến trúc Chăm Pa, Phật giáo, nhà ga cổ, làng nghề và di sản văn hóa đặc trưng của xứ Trầm Hương.'),
    (N'Khu vui chơi & Giải trí', N'Tổ hợp vui chơi giải trí hàng đầu, cáp treo vượt biển, nhà hát nghệ thuật và không gian trải nghiệm độc đáo.'),
    (N'Ẩm thực địa phương',      N'Điểm hẹn thưởng thức hải sản tươi ngon, chợ đêm nhộn nhịp và các quán cafe view biển đường Trần Phú.'),
    (N'Thiên nhiên & Check-in',  N'Danh thắng thiên nhiên kỳ thú, quảng trường biểu tượng, công viên biển và những góc ngắm vịnh ấn tượng.')
) AS v(CategoryName, Description)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Categories c WHERE c.CategoryName = v.CategoryName
);
GO

-- 3. Đúng 30 địa điểm du lịch Nha Trang theo danh sách Vinpearl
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
    -- 1. Viện Hải Dương học
    (N'Thiên nhiên & Check-in',
     N'Viện Hải Dương học',
     N'Số 1 Cầu Đá, phường Nha Trang, tỉnh Khánh Hòa',
     N'Được mệnh danh là "bảo tàng sống" của biển cả Việt Nam thành lập từ năm 1922, Viện Hải Dương học Nha Trang lưu giữ hơn 20.000 mẫu vật của hàng nghìn loài sinh vật biển quý hiếm.'
     + @NL +
     N'Trong khuôn viên kiến trúc Pháp cổ hài hòa bên bờ biển Cầu Đá, du khách có thể khám phá khu "thủy cung thu nhỏ" với cá mập, rùa biển, cá đuối, san hô sống cùng bộ xương cá voi lưng gù khổng lồ dài gần 18 mét.'
     + @NL +
     N'Ngoài các khu trưng bày đa dạng sinh học biển, nơi đây còn giới thiệu nhiều hiện vật lịch sử và tư liệu khoa học quý giá khẳng định chủ quyền biển đảo Hoàng Sa, Trường Sa của Việt Nam.'
     + @NL +
     N'Viện Hải Dương học là điểm tham quan giàu giá trị giáo dục và chụp ảnh phù hợp cho cả gia đình, học sinh lẫn du khách yêu thích khám phá thế giới đại dương.',
     N'/Content/images/places/vien-hai-duong-hoc.jpg',
     CAST('2026-12-30T10:00:00' AS DATETIME2)),

    -- 2. Công viên giải trí VinWonders Nha Trang
    (N'Khu vui chơi & Giải trí',
     N'Công viên giải trí VinWonders Nha Trang',
     N'Đảo Hòn Tre, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Tọa lạc trên đảo Hòn Tre thơ mộng, VinWonders Nha Trang là công viên giải trí kỷ lục hàng đầu Việt Nam kết nối với đất liền qua tuyến cáp treo vượt biển dài hơn 3.300 mét.'
     + @NL +
     N'Công viên sở hữu nhiều phân khu chủ đề hấp dẫn như Fairy Land với lâu đài cổ tích và đường trượt Zipline, Adventure Land cảm giác mạnh, Cung Điện Hải Vương kỳ ảo cùng Vịnh phao nổi và Công viên nước ngọt trên biển.'
     + @NL +
     N'Từ trên khoang cáp treo hay cabin Bánh xe bầu trời cao 120 mét, du khách được chiêm ngưỡng trọn vẹn toàn cảnh vịnh Nha Trang xanh biếc và đường bờ biển uốn lượn.'
     + @NL +
     N'Khi màn đêm buông xuống, chương trình nhạc nước sôi động và siêu show thực cảnh đa phương tiện Tata Show mang đến cái kết rực rỡ cho hành trình vui chơi trọn ngày trên đảo.',
     N'/Content/images/places/vinwonders-nha-trang.jpg',
     CAST('2026-12-29T10:00:00' AS DATETIME2)),

    -- 3. Tháp Bà Ponagar
    (N'Di tích & Văn hóa',
     N'Tháp Bà Ponagar',
     N'Đường 2 Tháng 4, đồi Cù Lao bên bờ sông Cái, Nha Trang, Khánh Hòa',
     N'Quần thể kiến trúc Chăm Pa cổ kính được khởi dựng từ thế kỷ VIII đến XIII trên ngọn đồi cao bên dòng sông Cái, là nơi tôn thờ Nữ thần Ponagar (Mẹ Xứ Sở).'
     + @NL +
     N'Công trình gây kinh ngạc bởi kỹ thuật xây dựng gạch nung đỏ khít mạch không lộ vữa, những đường nét phù điêu điêu khắc tinh xảo trên thân tháp chính cao gần 23 mét cùng khu tiền đình Mandapa bốn hàng cột bát giác.'
     + @NL +
     N'Trải qua hơn một thiên niên kỷ, Tháp Bà Ponagar vẫn giữ được nét uy nghiêm linh thiêng, hòa quyện sâu sắc giữa văn hóa Chăm Pa cổ đại và tín ngưỡng thờ Mẫu của người Việt Nam Trung Bộ.'
     + @NL +
     N'Ghé thăm nơi đây, du khách vừa chiêm bái cầu bình an, lắng nghe thuyết minh lịch sử vừa thưởng thức điệu múa truyền thống Chăm và ngắm cảnh tàu cá qua lại dưới cầu Xóm Bóng.',
     N'/Content/images/places/thap-ba-ponagar.jpg',
     CAST('2026-12-28T10:00:00' AS DATETIME2)),

    -- 4. Hòn Tằm Nha Trang
    (N'Biển & Đảo',
     N'Hòn Tằm Nha Trang',
     N'Giữa vịnh Nha Trang, cách trung tâm khoảng 7 km về phía Đông Nam, Khánh Hòa',
     N'Hòn Tằm là hòn đảo xanh rộng hơn 110 ha nằm giữa vịnh Nha Trang, nổi tiếng với bãi cát trắng mịn, làn nước biển trong xanh êm ả và chiếc cầu gỗ vươn ra biển đầy thơ mộng.'
     + @NL +
     N'Điểm nhấn đặc biệt thu hút đông đảo du khách tại đây chính là khu phức hợp tắm bùn khoáng trên đảo lớn nhất Việt Nam với thiết kế ruộng bậc thang hướng biển cùng hồ bơi vô cực.'
     + @NL +
     N'Nhờ nằm ở vùng biển lặng sóng quanh năm, Hòn Tằm đặc biệt thích hợp cho các hoạt động nghỉ dưỡng gia đình kết hợp thể thao dưới nước như chèo kayak, mô tô nước, dù kéo và đi bộ dưới đáy biển.'
     + @NL +
     N'Chỉ mất khoảng 15 phút đi cano từ đất liền, du khách đã có thể tận hưởng trọn ngày thư giãn giữa thiên nhiên trong lành và dịch vụ ẩm thực hải sản ven vịnh.',
     N'/Content/images/places/dao-hon-tam.jpg',
     CAST('2026-12-27T10:00:00' AS DATETIME2)),

    -- 5. Hòn Chồng
    (N'Thiên nhiên & Check-in',
     N'Hòn Chồng',
     N'Đường Phạm Văn Đồng, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Hòn Chồng là quần thể bãi đá hoa cương khổng lồ xếp chồng tự nhiên kỳ thú ngay sát bờ biển, gắn liền với khối đá mang dấu bàn tay năm ngón trong truyền thuyết dân gian.'
     + @NL +
     N'Từ vị trí mũi đá vươn mình ra vịnh Nha Trang, du khách có thể ngắm nhìn dãy núi Cô Tiên uốn lượn phía Bắc, bãi đá Hòn Vợ dịu dàng kế bên và lắng nghe tiếng sóng vỗ rì rào quanh năm.'
     + @NL +
     N'Nằm ngay trên đồi cao của khu danh thắng là Hội quán Vịnh Nha Trang mang kiến trúc nhà rường cổ truyền thống, nơi trưng bày ảnh nghệ thuật và biểu diễn hòa tấu nhạc cụ dân tộc.'
     + @NL +
     N'Đây là một trong những điểm ngắm bình minh, đón hoàng hôn và thưởng thức cà phê ven biển lãng mạn bậc nhất ngay gần trung tâm thành phố.',
     N'/Content/images/places/hon-chong.jpg',
     CAST('2026-12-26T10:00:00' AS DATETIME2)),

    -- 6. Đảo Khỉ Nha Trang
    (N'Biển & Đảo',
     N'Đảo Khỉ Nha Trang',
     N'Vịnh Nha Phu, xã Ninh Phú, thị xã Ninh Hòa, tỉnh Khánh Hòa',
     N'Tọa lạc giữa vịnh Nha Phu thanh bình, Đảo Khỉ (Hòn Lao) là điểm đến hoang sơ nổi tiếng nơi sinh sống tự nhiên của hơn 1.200 chú khỉ tinh nghịch thuộc nhiều loài khác nhau.'
     + @NL +
     N'Khi đặt chân lên đảo bằng tàu từ bến Đá Chồng, du khách được dạo bước dưới những tán rừng xanh mát, vui đùa cùng đàn khỉ dạn dĩ và xem các tiết mục xiếc, đua chó, thi khỉ bơi lội đầy sôi nổi.'
     + @NL +
     N'Bên cạnh khu rừng sinh thái, Đảo Khỉ còn sở hữu bãi biển cát trắng dịu êm, con đường hoa rực rỡ sắc màu và công trình công viên phao nổi ngoài trời thú vị.'
     + @NL +
     N'Du khách cũng có thể kết hợp tắm biển, chèo kayak, lặn ngắm san hô hoặc đua xe ProKart trong hành trình khám phá trọn ngày vịnh Nha Phu.',
     N'/Content/images/places/dao-khi.jpg',
     CAST('2026-12-25T10:00:00' AS DATETIME2)),

    -- 7. Hòn Miễu
    (N'Biển & Đảo',
     N'Hòn Miễu',
     N'Phường Vĩnh Nguyên, vịnh Nha Trang, tỉnh Khánh Hòa',
     N'Hòn Miễu là hòn đảo gần đất liền nhất trong vịnh Nha Trang, nổi bật với vẻ đẹp dân dã của làng chài Trí Nguyên, bãi Sỏi độc đáo và Bãi Tranh dài gần 500 mét.'
     + @NL +
     N'Điểm thu hút lạ mắt tại Bãi Tranh trên đảo Hòn Miễu là sự phân tách tự nhiên thành hai phần rõ rệt: một bên là bãi cát trắng mịn màng và bên kia là bãi sỏi tròn nhiều hình thù ôm lấy sóng biển.'
     + @NL +
     N'Ngoài Bãi Tranh, du khách ghé Hòn Miễu thường tham quan Thủy cung Trí Nguyên mang hình dáng chiếc tàu hóa thạch khổng lồ và trải nghiệm đi thuyền thúng thăm bè nuôi hải sản của ngư dân.'
     + @NL +
     N'Chỉ mất khoảng 10–15 phút đi tàu từ cảng, nơi đây mang lại nhiều trò chơi biển sôi động như mô tô nước, dù bay, kéo phao chuối và thưởng thức hải sản tươi sống ngay trên bè.',
     N'/Content/images/places/hon-mieu.jpg',
     CAST('2026-12-24T10:00:00' AS DATETIME2)),

    -- 8. Hòn Một
    (N'Biển & Đảo',
     N'Hòn Một',
     N'Giữa vịnh Nha Trang, cách cảng Cầu Đá khoảng 10 phút đi tàu, Khánh Hòa',
     N'Là hòn đảo nhỏ và mộc mạc bậc nhất trong vịnh Nha Trang, Hòn Một gây thương nhớ bởi nét bình dị của làng chài ven biển cùng những rạn san hô rực rỡ nằm ngay sát mặt nước.'
     + @NL +
     N'Bao quanh đảo là những ghềnh đá tự nhiên phủ rêu xanh, làn nước trong vắt đổi sắc từ xanh ngọc sang xanh thẫm và bầu không khí yên bình ít bị đô thị hóa.'
     + @NL +
     N'Nhờ rạn san hô phân bố nông và đa dạng sinh vật biển, du khách không cần biết lặn chuyên sâu vẫn có thể bơi ống thở hoặc đi thuyền thúng đáy kính ngắm thế giới dưới đáy đại dương.'
     + @NL +
     N'Sau giờ tắm biển và chơi mô tô nước, dù kéo, bạn có thể dừng chân thưởng thức hải sản tươi nướng ngay tại các quán nhỏ ven làng chài trên đảo.',
     N'/Content/images/places/hon-mot.jpg',
     CAST('2026-12-23T10:00:00' AS DATETIME2)),

    -- 9. Đảo Yến - Hòn Nội
    (N'Biển & Đảo',
     N'Đảo Yến - Hòn Nội',
     N'Vịnh Nha Trang, tỉnh Khánh Hòa (cách đất liền khoảng 25 km)',
     N'Đảo Yến - Hòn Nội nổi tiếng là nơi sinh sống tự nhiên của hàng vạn chim yến giữa vịnh Nha Trang, đồng thời sở hữu bãi tắm đôi độc đáo có dải cát trắng chia tách hai làn nước biển.'
     + @NL +
     N'Đặc sản cảnh quan hiếm có tại đây là hai dòng nước bên bãi tắm đôi thường có nhiệt độ chênh lệch nhẹ một bên ấm, một bên mát dưới bầu trời trong xanh cao vút.'
     + @NL +
     N'Từ bãi cát trắng, du khách có thể men theo bậc thang đá leo lên đỉnh núi Du Hạ cao khoảng 90 mét để thu trọn vào ống kính toàn cảnh bãi tắm đôi uốn cong tuyệt mỹ.'
     + @NL +
     N'Do được bảo tồn nghiêm ngặt, việc tham quan Đảo Yến - Hòn Nội chỉ thực hiện theo tour trong ngày từ tháng 3 đến tháng 9, giúp giữ nguyên vẹn môi trường sinh thái tự nhiên.',
     N'/Content/images/places/dao-yen-hon-noi.jpg',
     CAST('2026-12-22T10:00:00' AS DATETIME2)),

    -- 10. Chùa Long Sơn
    (N'Di tích & Văn hóa',
     N'Chùa Long Sơn',
     N'Số 22 Đường 23 Tháng 10, Phương Sơn, Nha Trang, Khánh Hòa',
     N'Chùa Long Sơn (chùa Phật Trắng) là ngôi cổ tự linh thiêng hơn một trăm năm tuổi nằm dưới chân đồi Trại Thủy, nổi bật với bức tượng Kim Thân Phật Tổ trắng uy nghiêm trên đỉnh đồi.'
     + @NL +
     N'Vượt qua gần 200 bậc tam cấp rợp bóng cây cổ thụ, du khách lần lượt chiêm bái tượng Phật nhập Niết Bàn dài 17 mét, tháp chuông Đại Hồng Chung nặng 1,5 tấn và đài sen tượng Phật cao tổng thể 24 mét.'
     + @NL +
     N'Kiến trúc chính điện chùa mang đậm dấu ấn Á Đông truyền thống với mái ngói cong chạm trổ rồng phượng tinh xảo và không gian sân vườn thanh tịnh.'
     + @NL +
     N'Đứng từ sân thượng tượng Phật Trắng trên đỉnh đồi, toàn cảnh thành phố Nha Trang, sông Cái và biển trời xanh biếc mở ra khoáng đạt, đem lại cảm giác thư thái an yên.',
     N'/Content/images/places/chua-long-son.jpg',
     CAST('2026-12-21T10:00:00' AS DATETIME2)),

    -- 11. Hang Heo
    (N'Thiên nhiên & Check-in',
     N'Hang Heo',
     N'Khu vực Lương Sơn – Vĩnh Lương, phía Bắc thành phố Nha Trang, Khánh Hòa',
     N'Hang Heo là điểm du lịch tự nhiên miễn phí mang vẻ đẹp hoang sơ độc đáo với những dải đá sẫm màu gai góc trải dài dọc theo triền sóng biển xanh ngắt.'
     + @NL +
     N'Nằm nép mình bên cung đường đèo biển thơ mộng hướng ra vịnh Nha Phu, những vách đá bị sóng biển bào mòn qua hàng trăm năm tạo thành các khe hốc và bậc đá xếp lớp đầy ấn tượng.'
     + @NL +
     N'Không có các công trình nhân tạo ồn ào, Hang Heo thu hút giới trẻ và những người yêu nhiếp ảnh tìm đến để tận hưởng làn gió biển tinh khiết và chụp ảnh nghệ thuật.'
     + @NL +
     N'Khoảnh khắc bình minh rực rỡ hoặc hoàng hôn nhuộm vàng trên nền đá đen và bọt sóng trắng xóa khiến nơi đây trở thành phông nền check-in đầy chất thơ.',
     N'/Content/images/places/hang-heo.jpg',
     CAST('2026-12-20T10:00:00' AS DATETIME2)),

    -- 12. Nhà hát Đó
    (N'Khu vui chơi & Giải trí',
     N'Nhà hát Đó',
     N'Khu vực Bãi Tiên, đường Phạm Văn Đồng, Vĩnh Hải, Nha Trang, Khánh Hòa',
     N'Nhà hát Đó là công trình kiến trúc nghệ thuật đương đại độc đáo cao khoảng 20 mét trên diện tích 2.500 m², lấy cảm hứng trực tiếp từ chiếc đó bắt cá truyền thống của người Việt.'
     + @NL +
     N'Vỏ công trình nổi bật với hệ khung đan xen tinh xảo vươn mình bên vịnh biển Bãi Tiên, trong khi khán phòng bên trong có quy mô hơn 500 chỗ ngồi đạt chuẩn biểu diễn quốc tế.'
     + @NL +
     N'Đây là nơi công diễn vở rối thực cảnh đa văn hóa "Rối Mơ" (Life Puppets) kết hợp giữa rối nước, rối cạn, rối dây và dàn nhạc khí truyền thống bản địa độc đáo.'
     + @NL +
     N'Cả vào ban ngày dưới nắng biển lẫn khi lên đèn rực rỡ ban đêm, quảng trường trước Nhà hát Đó luôn là tọa độ check-in kiến trúc ấn tượng bậc nhất tại Nha Trang.',
     N'/Content/images/places/nha-hat-do.jpg',
     CAST('2026-12-19T10:00:00' AS DATETIME2)),

    -- 13. Làng nghề Trường Sơn
    (N'Di tích & Văn hóa',
     N'Làng nghề Trường Sơn',
     N'Số 8 Trường Sơn, Vĩnh Trường, Nha Trang, Khánh Hòa',
     N'Làng nghề Trường Sơn là không gian xanh yên bình rộng gần 2 ha tái hiện sinh động hàng chục nghề thủ công truyền thống lâu đời của vùng đất Khánh Hòa và Nam Trung Bộ.'
     + @NL +
     N'Dạo bước dưới những giàn hoa và hàng cây xanh mát, du khách được tận mắt xem nghệ nhân làm gốm Lư Cấm, đan võng Nha Trang, chằm nón lá Diên Khánh, dệt chiếu và điêu khắc gỗ.'
     + @NL +
     N'Khu trưng bày của làng nghề còn quy tụ hàng trăm tác phẩm mỹ nghệ độc đáo như tranh cát, tranh thêu tay, tượng danh nhân bằng đất nung và nhiều mô hình kỷ lục Việt Nam.'
     + @NL +
     N'Đây là điểm dừng chân giàu giá trị văn hóa để vừa tìm hiểu bản sắc làng nghề địa phương, vừa chụp ảnh không gian xưa và tự tay trải nghiệm làm đồ thủ công.',
     N'/Content/images/places/lang-nghe-truong-son.jpg',
     CAST('2026-12-18T10:00:00' AS DATETIME2)),

    -- 14. Tháp Trầm Hương
    (N'Thiên nhiên & Check-in',
     N'Tháp Trầm Hương',
     N'Quảng trường 2/4, đường Trần Phú, Nha Trang, Khánh Hòa',
     N'Tọa lạc ngay trung tâm Quảng trường 2/4 bên bờ biển Trần Phú, Tháp Trầm Hương gồm 6 tầng kiến trúc cách điệu từ dáng hoa sen Việt Nam và hình ảnh cánh buồm hướng ra biển Đông.'
     + @NL +
     N'Công trình là biểu tượng văn hóa gắn liền với sản vật trầm hương và yến sào quý giá của tỉnh Khánh Hòa, đồng thời là không gian trưng bày hình ảnh nghệ thuật và sản phẩm địa phương.'
     + @NL +
     N'Sau đợt chỉnh trang khoác lên sắc trắng – vàng trang nhã, khu vực quanh tháp trở thành điểm hẹn cộng đồng sầm uất nhất vào mỗi buổi sáng sớm và chiều tối.'
     + @NL +
     N'Từ sân quảng trường dưới chân tháp, du khách có thể chụp ảnh lưu niệm cùng biểu tượng thành phố, tham dự các sự kiện lễ hội lớn và đi bộ sang Chợ đêm kế bên.',
     N'/Content/images/places/thap-tram-huong.jpg',
     CAST('2026-12-17T10:00:00' AS DATETIME2)),

    -- 15. Bãi biển Trần Phú
    (N'Biển & Đảo',
     N'Bãi biển Trần Phú',
     N'Trục đường Trần Phú, trung tâm thành phố Nha Trang, Khánh Hòa',
     N'Bãi biển Trần Phú là bãi biển công cộng miễn phí ngay trung tâm thành phố, nổi bật với hàng dừa xanh cao vút, dải cát trắng trải dài hơn 7 km và làn nước biển xanh ngắt.'
     + @NL +
     N'Chạy song song bên bãi cát là công viên bờ biển thoáng đãng, những con đường đi bộ lát đá, cụm tượng nghệ thuật ngoài trời cùng hệ thống khách sạn và nhà hàng hướng biển.'
     + @NL +
     N'Nhờ được vòng cung các đảo trong vịnh che chắn, sóng biển tại đây êm dịu quanh năm, phù hợp cho cả tắm biển buổi sáng, lướt sóng, chèo thuyền SUP và lặn ngắm gần bờ.'
     + @NL +
     N'Vào mỗi buổi tối, không khí dọc bãi biển trở nên sôi động và mát mẻ, là nơi người dân và du khách tản bộ hóng gió biển và hòa mình vào nhịp sống phố biển.',
     N'/Content/images/places/bai-bien-tran-phu.jpg',
     CAST('2026-12-16T10:00:00' AS DATETIME2)),

    -- 16. Chợ đêm Nha Trang
    (N'Ẩm thực địa phương',
     N'Chợ đêm Nha Trang',
     N'Khu Phố đi bộ Trần Phú – Hùng Vương, Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Chợ đêm Nha Trang là tuyến phố đi bộ, ẩm thực và mua sắm sầm uất nhất thành phố biển khi màn đêm buông xuống, thu hút đông đảo du khách dạo chơi mỗi tối.'
     + @NL +
     N'Dọc theo hai bên con phố rực rỡ ánh đèn vàng là hàng trăm gian hàng thiết kế theo nét chợ quê Việt, bày bán đủ loại đồ ăn vặt và đặc sản biển tươi ngon.'
     + @NL +
     N'Du khách có thể vừa tản bộ vừa thưởng thức kem cuộn mát lạnh, cá nướng, tôm hùm, các loại ốc biển hấp xào cho tới bánh tráng nướng và nước trái cây nhiệt đới.'
     + @NL +
     N'Bên cạnh ẩm thực, chợ đêm còn bày bán phong phú quần áo đi biển, đồ thủ công mỹ nghệ vỏ ốc, trang sức ngọc trai và quà lưu niệm đặc trưng Khánh Hòa.',
     N'/Content/images/places/cho-dem-nha-trang.jpg',
     CAST('2026-12-15T10:00:00' AS DATETIME2)),

    -- 17. Nhà thờ Đá
    (N'Di tích & Văn hóa',
     N'Nhà thờ Đá',
     N'Số 1 Thái Nguyên, đỉnh đồi Hoàng Lân, Nha Trang, Khánh Hòa',
     N'Nhà thờ Đá (Nhà thờ Chính tòa Kitô Vua) là công trình lịch sử gần một trăm năm tuổi mang đậm kiến trúc Gothic phương Tây cổ kính và nguy nga ngay giữa trung tâm thành phố.'
     + @NL +
     N'Được xây dựng từ năm 1928 đến 1933 bằng hàng nghìn khối đá lập thể chẻ tay, nhà thờ gây ấn tượng với tháp chuông gắn đồng hồ lớn, mái vòm nhọn cao vút và các ô cửa kính màu rực rỡ.'
     + @NL +
     N'Lối đi bậc thang đá cổ kính dẫn lên đồi Hoàng Lân tách biệt không gian trang nghiêm của thánh đường khỏi sự nhộn nhịp của nút giao thông ngã sáu bên dưới.'
     + @NL +
     N'Đây là một trong những điểm tham quan văn hóa – kiến trúc và chụp ảnh kỷ niệm biểu tượng mà bất kỳ du khách nào đến Nha Trang cũng mong muốn ghé qua.',
     N'/Content/images/places/nha-tho-da.jpg',
     CAST('2026-12-14T10:00:00' AS DATETIME2)),

    -- 18. Công viên Bạch Đằng
    (N'Thiên nhiên & Check-in',
     N'Công viên Bạch Đằng',
     N'Đường Trần Phú (khu vực tượng đài Trần Hưng Đạo), Nha Trang, Khánh Hòa',
     N'Công viên Bạch Đằng là không gian xanh rộng khoảng 8.000 m² nằm dọc theo bờ biển Trần Phú, được xây dựng vào thập niên 60–70 thế kỷ XX để tưởng nhớ anh hùng dân tộc Trần Hưng Đạo.'
     + @NL +
     N'Điểm nhấn trung tâm của công viên là bức tượng đài Đức Thánh Trần cao khoảng 10 mét uy nghiêm hướng mặt ra biển Đông, xung quanh là thảm cỏ xanh và những hàng cây cổ thụ rợp bóng.'
     + @NL +
     N'Nhờ vị trí giáp biển thoáng đãng, không khí trong lành và nhiều ghế đá nghỉ chân, công viên trở thành điểm hẹn quen thuộc để người dân và du khách tản bộ, tập thể dục và picnic nhẹ.'
     + @NL +
     N'Vào các buổi chiều cuối tuần, đây cũng là góc thư giãn yên bình để ngắm tàu thuyền qua lại trên vịnh và tận hưởng làn gió biển mát rượi.',
     N'/Content/images/places/cong-vien-bach-dang.jpg',
     CAST('2026-12-13T10:00:00' AS DATETIME2)),

    -- 19. Ga Nha Trang
    (N'Di tích & Văn hóa',
     N'Ga Nha Trang',
     N'Số 17 Thái Nguyên, Phước Tân, Nha Trang, Khánh Hòa',
     N'Khánh thành từ năm 1936 thời Pháp thuộc, Ga Nha Trang là một trong những nhà ga xe lửa cổ kính và đẹp bậc nhất Việt Nam với nét kiến trúc châu Âu hoài niệm.'
     + @NL +
     N'Tòa nhà chính gây ấn tượng ngay từ mặt tiền với hai gam màu nâu đỏ và kem đặc trưng, những ô cửa vòm cao cân xứng, đồng hồ tròn cổ điển và khuôn viên công viên Võ Văn Ký xanh mát phía trước.'
     + @NL +
     N'Trải qua gần chín thập kỷ vận hành tuyến đường sắt Bắc – Nam, nhà ga vẫn lưu giữ gần như nguyên vẹn dáng vẻ kiến trúc xưa cùng nhịp sống tấp nập của những chuyến tàu đến và đi.'
     + @NL +
     N'Không chỉ là đầu mối giao thông quan trọng, Ga Nha Trang còn là điểm check-in phong cách retro rất được các nhiếp ảnh gia và du khách trẻ yêu thích.',
     N'/Content/images/places/ga-nha-trang.jpg',
     CAST('2026-12-12T10:00:00' AS DATETIME2)),

    -- 20. Đảo Hòn Mun
    (N'Biển & Đảo',
     N'Đảo Hòn Mun',
     N'Vịnh Nha Trang, tỉnh Khánh Hòa',
     N'Đảo Hòn Mun là khu bảo tồn biển đầu tiên của Việt Nam, được Quỹ Bảo vệ Động vật Hoang dã Thế giới (WWF) đánh giá là khu vực có đa dạng sinh học biển bậc nhất cả nước.'
     + @NL +
     N'Sở dĩ đảo có tên Hòn Mun vì phía Đông Nam sở hữu những mỏm đá cao sừng sững màu đen tuyền như gỗ mun, tạo thành các vách đá và hang yến tự nhiên kỳ vĩ bên làn nước trong vắt.'
     + @NL +
     N'Dưới lòng biển quanh đảo là hơn 350 loài san hô cùng hàng nghìn loài cá sắc màu sinh sống ở tầng nước nông, cực kỳ thuận lợi cho hoạt động lặn biển và bơi ống thở.'
     + @NL +
     N'Ngoài lặn ngắm san hô và đi tàu đáy kính, du khách tham gia tour Hòn Mun còn được trải nghiệm không khí sôi động của bar nổi giữa biển.',
     N'/Content/images/places/dao-hon-mun.jpg',
     CAST('2026-12-11T10:00:00' AS DATETIME2)),

    -- 21. Bãi Trũ
    (N'Biển & Đảo',
     N'Bãi Trũ',
     N'Đảo Hòn Tre, vịnh Nha Trang, tỉnh Khánh Hòa',
     N'Nằm nép mình trên đảo Hòn Tre hướng mặt về phía thành phố Nha Trang, Bãi Trũ là một trong những bãi biển yên bình và trong xanh bậc nhất của vịnh biển.'
     + @NL +
     N'Nhờ được dãy núi trên đảo Hòn Tre che chắn gió lớn từ ngoài khơi, mặt nước tại Bãi Trũ êm ả và trong vắt đến mức du khách có thể nhìn rõ từng gợn cát mịn dưới đáy.'
     + @NL +
     N'Bên cạnh bãi cát trắng thoai thoải, khu vực Bãi Trũ còn có một làng chài nhỏ mộc mạc nằm dưới chân núi, mang đến không khí dung dị gần gũi khác hẳn nhịp sống đô thị.'
     + @NL +
     N'Du khách tới đây có thể thoải mái tắm biển, lặn ngắm san hô gần bờ, lướt sóng, dù lượn và thưởng thức hải sản tươi ngon do ngư dân làng chài chế biến.',
     N'/Content/images/places/bai-tru.jpg',
     CAST('2026-12-10T10:00:00' AS DATETIME2)),

    -- 22. Đầm Bấy
    (N'Biển & Đảo',
     N'Đầm Bấy',
     N'Phía Đông Nam đảo Hòn Tre, vịnh Nha Trang, Khánh Hòa',
     N'Đầm Bấy là một vịnh biển nhỏ hoang sơ nằm ở phía Đông Nam đảo Hòn Tre, nổi tiếng với bờ cát trắng mịn thoai thoải và làn nước xanh ngọc phẳng lặng như mặt hồ.'
     + @NL +
     N'Do được bao bọc bởi vòng cung núi đá vững chãi, vùng biển Đầm Bấy hầu như không có sóng lớn, nước biển nông và rất trong, cực kỳ lý tưởng cho việc bơi lội thư giãn.'
     + @NL +
     N'Vẻ đẹp tách biệt chưa bị thương mại hóa ồn ào giúp Đầm Bấy giữ trọn sắc xanh của núi rừng giao hòa cùng màu ngọc bích của biển cả.'
     + @NL +
     N'Đây là điểm dừng chân yêu thích trong các tour du thuyền và cano khám phá đảo để tắm biển, chụp ảnh phong cảnh và lặn ngắm san hô tự nhiên.',
     N'/Content/images/places/dam-bay.jpg',
     CAST('2026-12-09T10:00:00' AS DATETIME2)),

    -- 23. Khu du lịch Nha Trang Con Sẻ Tre
    (N'Khu vui chơi & Giải trí',
     N'Khu du lịch Nha Trang Con Sẻ Tre',
     N'Đảo Hòn Tre, vịnh Nha Trang, tỉnh Khánh Hòa',
     N'Khu du lịch Con Sẻ Tre nằm ở phía Nam đảo Hòn Tre, gây ấn tượng mạnh với phong cách kiến trúc làng quê Việt Nam mộc mạc khi toàn bộ nhà cửa, cầu tre và nội thất đều làm bằng tre.'
     + @NL +
     N'Ngay cả những chi tiết nhỏ trong công trình cũng được ghép nối khéo léo bằng chốt tre truyền thống (con sẻ), tạo nên một không gian nghỉ dưỡng dân dã giữa biển khơi.'
     + @NL +
     N'Đến Con Sẻ Tre, du khách được tận hưởng bãi biển xanh trong, tham gia lặn ngắm san hô, câu cá giải trí, chèo thuyền và cắm trại qua đêm trên đảo.'
     + @NL +
     N'Vào buổi tối, không gian đốt lửa trại và tiệc nướng BBQ hải sản trên lò đá đặc trưng mang lại những giây phút quây quần ấm áp bên tiếng sóng biển.',
     N'/Content/images/places/con-se-tre.jpg',
     CAST('2026-12-08T10:00:00' AS DATETIME2)),

    -- 24. Đảo Bình Lập
    (N'Biển & Đảo',
     N'Đảo Bình Lập',
     N'Xã Cam Lập, vịnh Cam Ranh, tỉnh Khánh Hòa',
     N'Đảo Bình Lập (bán đảo Bình Lập) nằm trong khu vực Tứ Bình nổi tiếng của vịnh Cam Ranh, mang vẻ đẹp dung dị, nguyên sơ và yên bình tách biệt khỏi sự ồn ào phố thị.'
     + @NL +
     N'Nơi đây quy tụ nhiều bãi biển tuyệt đẹp như Bãi Bình Châu, Bãi Lao với bờ cát trắng mịn, làn nước trong xanh nhìn thấu đáy và những rạn san hô ven bờ.'
     + @NL +
     N'Dọc theo các bãi biển là những khu nghỉ dưỡng nhỏ xinh bằng gỗ, võng lưới trên mặt biển và xích đu hướng ra đại dương tạo nên khung cảnh thơ mộng.'
     + @NL +
     N'Du khách đến Bình Lập có thể tắm biển suốt cả ngày, lặn ngắm san hô, thưởng thức tôm hùm Cam Ranh và ngắm khoảnh khắc hoàng hôn tĩnh lặng trên vịnh.',
     N'/Content/images/places/dao-binh-lap.jpg',
     CAST('2026-12-07T10:00:00' AS DATETIME2)),

    -- 25. Bãi Dài
    (N'Biển & Đảo',
     N'Bãi Dài',
     N'Cách trung tâm Nha Trang khoảng 20 km, thuộc vịnh Cam Ranh, Khánh Hòa',
     N'Là một trong 4 bãi biển đẹp nhất vịnh Cam Ranh, Bãi Dài sở hữu đường bờ biển xanh ngắt kéo dài hàng chục cây số cùng những đồi cát trắng tinh khôi còn giữ nguyên nét hoang sơ.'
     + @NL +
     N'Bãi biển tại đây có độ dốc thoai thoải, thủy triều rút tạo thành khoảng sân cát rộng mênh mông phẳng lì như tấm gương soi bầu trời xanh thẳm.'
     + @NL +
     N'Dọc theo cung đường đèo Cù Hin nối liền Nha Trang với Bãi Dài, du khách có thể dừng chân ngắm nhìn toàn cảnh vịnh biển và những ghềnh đá hùng vĩ từ trên cao.'
     + @NL +
     N'Ngoài tắm biển và check-in đồi cát, Bãi Dài còn sôi động với nhiều môn thể thao dưới nước trẻ trung như lướt ván, mô tô nước, dù bay và thưởng thức hải sản làng chài.',
     N'/Content/images/places/bai-dai.jpg',
     CAST('2026-12-06T10:00:00' AS DATETIME2)),

    -- 26. Bãi biển Dốc Lết
    (N'Biển & Đảo',
     N'Bãi biển Dốc Lết',
     N'Phường Ninh Hải, thị xã Ninh Hòa, tỉnh Khánh Hòa',
     N'Bãi biển Dốc Lết gây ấn tượng đặc biệt với những đồi cát trắng cao thoai thoải, bờ cát mịn màng trải dài gần 10 km cùng hàng phi lao xanh rì rào chắn gió.'
     + @NL +
     N'Tên gọi độc đáo Dốc Lết gắn với trải nghiệm ngày xưa khi du khách phải vượt qua những cồn cát cao trước khi bất ngờ mở ra mặt biển xanh như ngọc trước mắt.'
     + @NL +
     N'Nước biển Dốc Lết nổi tiếng nông, sóng rất êm và trong veo quanh năm, mang lại không gian tắm biển an toàn tuyệt đối cho gia đình có trẻ nhỏ và người thích nghỉ dưỡng yên tĩnh.'
     + @NL +
     N'Sau giờ bơi lội hoặc chèo thuyền dọc bãi, du khách có thể ghé ngay các quán ven bờ thưởng thức ghẹ xanh, ốc hương, mực lá tươi rói mới đánh bắt trong ngày.',
     N'/Content/images/places/bai-bien-doc-let.jpg',
     CAST('2026-12-05T10:00:00' AS DATETIME2)),

    -- 27. Đảo Điệp Sơn
    (N'Biển & Đảo',
     N'Đảo Điệp Sơn',
     N'Vịnh Vân Phong, huyện Vạn Ninh, tỉnh Khánh Hòa',
     N'Nằm trong vùng biển vịnh Vân Phong, quần đảo Điệp Sơn gồm 3 hòn đảo nhỏ là Hòn Bịp, Hòn Giữa và Hòn Đuốc, nối liền nhau bởi con đường cát trắng đi bộ giữa biển dài gần 1 km.'
     + @NL +
     N'Mỗi khi thủy triều rút vào ban ngày, dải cát uốn lượn hiện lên rõ nét giữa hai làn nước biển xanh trong tạo nên khung cảnh kỳ thú duy nhất tại Việt Nam.'
     + @NL +
     N'Bước đi trên con đường giữa lòng đại dương, du khách có thể nhìn thấy những đàn cá nhỏ tung tăng bơi lội ngay hai bên mép nước mát lạnh.'
     + @NL +
     N'Ngoài check-in con đường xuyên biển, hành trình tại Điệp Sơn còn hấp dẫn với hoạt động chèo thuyền kayak, tắm biển hoang sơ và khám phá đời sống mộc mạc của ngư dân làng chài.',
     N'/Content/images/places/dao-diep-son.jpg',
     CAST('2026-12-04T10:00:00' AS DATETIME2)),

    -- 28. Vịnh Vân Phong
    (N'Biển & Đảo',
     N'Vịnh Vân Phong',
     N'Huyện Vạn Ninh, phía Bắc tỉnh Khánh Hòa',
     N'Vịnh Vân Phong là vịnh biển tự nhiên hoang sơ rộng lớn sở hữu sự kết hợp hài hòa giữa núi non, đảo nhỏ bao bọc và khí hậu ôn hòa dễ chịu quanh năm.'
     + @NL +
     N'Nhờ địa thế được bán đảo Hòn Gốm và hàng chục đảo lớn nhỏ che chắn, mặt vịnh luôn xanh thẫm, êm ả với nhiều bãi cát trắng nguyên sơ như Sơn Đừng, Xuân Đừng và Đầm Môn.'
     + @NL +
     N'Không chỉ nổi tiếng với điểm cực Đông Mũi Đôi trên đất liền Việt Nam, vùng vịnh còn lưu giữ những rạn san hô đẹp và các làng chài nuôi tôm hùm lồng bè bình yên.'
     + @NL +
     N'Nơi đây là thiên đường lý tưởng cho các hoạt động ngoài trời như lướt ván, lướt sóng, chèo kayak, lặn ngắm san hô và cắm trại đón bình minh sớm nhất cả nước.',
     N'/Content/images/places/vinh-van-phong.jpg',
     CAST('2026-12-03T10:00:00' AS DATETIME2)),

    -- 29. Vịnh Ninh Vân
    (N'Biển & Đảo',
     N'Vịnh Ninh Vân',
     N'Cách trung tâm Nha Trang khoảng 60 km, bán đảo Hòn Mèo, Ninh Hòa, Khánh Hòa',
     N'Vịnh Ninh Vân nằm biệt lập trên bán đảo Hòn Mèo, được ví như thiên đường nghỉ dưỡng yên bình với bãi biển tự nhiên trải dài và cây cối xanh mát bốn mùa.'
     + @NL +
     N'Do tách biệt khỏi nhịp sống đô thị ồn ào và chủ yếu tiếp cận bằng tàu hoặc cano cao tốc, mặt nước vịnh luôn trong xanh phẳng lặng, giữ trọn vẹn vẻ đẹp hoang sơ tinh khiết.'
     + @NL +
     N'Các khu nghỉ dưỡng bằng gỗ nép mình bên triền đá hoa cương tại đây được thiết kế thân thiện thiên nhiên, mang lại không gian riêng tư đẳng cấp bên sóng biển.'
     + @NL +
     N'Du khách tới Ninh Vân đặc biệt yêu thích trải nghiệm tắm biển sớm, lặn ngắm rạn san hô ngay ven bờ, chèo kayak và ngắm hoàng hôn buông xuống trên mặt vịnh tĩnh lặng.',
     N'/Content/images/places/vinh-ninh-van.jpg',
     CAST('2026-12-02T10:00:00' AS DATETIME2)),

    -- 30. Các quán cafe view đẹp đường Trần Phú
    (N'Ẩm thực địa phương',
     N'Các quán cafe view đẹp đường Trần Phú',
     N'Dọc đại lộ Trần Phú (26–74 Trần Phú), trung tâm thành phố Nha Trang, Khánh Hòa',
     N'Trục đường biển Trần Phú quy tụ loạt quán cafe và bistro view biển nổi tiếng bậc nhất Nha Trang, gồm Runam Bistro, Cà phê Sailing Club, Ana Beach House Cafe và Toastina Cafe.'
     + @NL +
     N'Runam Bistro (32–34 Trần Phú, mở cửa 7h–23h) mang phong cách châu Âu sang trọng với khoảng sân ngoài trời nhìn thẳng ra biển; trong khi Sailing Club (72–74 Trần Phú, 7h–2h sáng) gây ấn tượng bằng bãi cát riêng, kiến trúc nan tre mái lá tranh và ánh đèn vàng lung linh về đêm.'
     + @NL +
     N'Nếu yêu thích sắc trắng – xanh dương trang nhã và thực đơn ngắm hoàng hôn phong phú, du khách có thể ghé Ana Beach House Cafe (khuôn viên Evason Ana Mandara, 6h–22h) dọc bờ biển.'
     + @NL +
     N'Còn Toastina Cafe (26–28 Trần Phú, ngay tầng trệt khách sạn Sheraton, 7h–22h) lại chinh phục thực khách bằng hương vị cà phê Ý đậm đà cùng các loại bánh ngọt tinh tế.',
     N'/Content/images/places/cafe-tran-phu.jpg',
     CAST('2026-12-01T10:00:00' AS DATETIME2));

-- Xóa các địa điểm cũ không nằm trong danh sách 30 điểm Vinpearl để CSDL khớp 100%
DELETE FROM dbo.Places
WHERE PlaceName NOT IN (SELECT PlaceName FROM @PlaceSeed);

-- Cập nhật thông tin, bài viết 4 đoạn & ảnh thật cục bộ cho các địa điểm đã tồn tại
UPDATE p
SET p.CategoryId  = c.CategoryId,
    p.Address     = s.Address,
    p.Description = s.Description,
    p.ImageUrl    = s.ImageUrl,
    p.CreatedAt   = s.CreatedAt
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
