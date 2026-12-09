-- ============================================================================
-- Script: 02_SeedData.sql
-- Dự án: Website Quảng bá Du lịch Nha Trang
-- Mô tả: Dữ liệu mẫu idempotent cho Users (1), Categories (5), Places (10)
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
    (N'Biển & Đảo',              N'Những bãi biển trong xanh và các hòn đảo nổi tiếng của vịnh Nha Trang.'),
    (N'Di tích & Văn hóa',       N'Công trình kiến trúc lịch sử, tâm linh và giá trị văn hóa đặc trưng.'),
    (N'Khu vui chơi & Giải trí', N'Tổ hợp vui chơi, giải trí, công viên nước và nghỉ dưỡng hiện đại.'),
    (N'Ẩm thực địa phương',      N'Điểm đến thưởng thức đặc sản, hải sản và không gian chợ truyền thống.'),
    (N'Thiên nhiên & Check-in',  N'Danh thắng thiên nhiên, góc ngắm cảnh và điểm chụp ảnh nổi bật.')
) AS v(CategoryName, Description)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Categories c WHERE c.CategoryName = v.CategoryName
);
GO

-- 3. Địa điểm du lịch Nha Trang (10 địa điểm thực tế)
INSERT INTO dbo.Places (CategoryId, PlaceName, Address, Description, ImageUrl, CreatedAt)
SELECT c.CategoryId, v.PlaceName, v.Address, v.Description, v.ImageUrl, v.CreatedAt
FROM (VALUES
    (N'Di tích & Văn hóa',
     N'Tháp Bà Ponagar',
     N'Đường 2 Tháng 4, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Quần thể kiến trúc Chăm Pa cổ kính nằm trên đồi Cù Lao bên bờ sông Cái, xây dựng từ thế kỷ VIII–XIII, là biểu tượng văn hóa – lịch sử nổi tiếng bậc nhất của Nha Trang.',
     N'https://placehold.co/800x500/0284c7/ffffff?text=Thap+Ba+Ponagar',
     CAST('2026-12-01T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Mun',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Khu bảo tồn biển đầu tiên của Việt Nam với làn nước trong vắt và hệ sinh thái san hô phong phú, lý tưởng cho hoạt động lặn biển và đi tàu đáy kính.',
     N'https://placehold.co/800x500/0369a1/ffffff?text=Dao+Hon+Mun',
     CAST('2026-12-02T08:00:00' AS DATETIME2)),

    (N'Khu vui chơi & Giải trí',
     N'VinWonders Nha Trang',
     N'Đảo Hòn Tre, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Tổ hợp công viên giải trí đẳng cấp trên đảo Hòn Tre với cáp treo vượt biển, công viên nước, khu trò chơi cảm giác mạnh và các show diễn thực cảnh.',
     N'https://placehold.co/800x500/0ea5e9/ffffff?text=VinWonders+Nha+Trang',
     CAST('2026-12-03T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Bãi biển Trần Phú',
     N'Đường Trần Phú, Lộc Thọ, Nha Trang, Khánh Hòa',
     N'Cung đường biển trung tâm sầm uất nhất thành phố Nha Trang với bờ cát trắng mịn trải dài, hàng dừa xanh mát và nhiều hoạt động thể thao biển.',
     N'https://placehold.co/800x500/0284c7/ffffff?text=Bai+Bien+Tran+Phu',
     CAST('2026-12-04T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Chùa Long Sơn',
     N'Số 22 Đường 23 Tháng 10, Phương Sơn, Nha Trang, Khánh Hòa',
     N'Ngôi cổ tự hơn 100 năm tuổi nằm dưới chân đồi Trại Thủy, nổi bật với tượng Kim Thân Phật Tổ trắng uy nghiêm hướng nhìn toàn cảnh thành phố.',
     N'https://placehold.co/800x500/0369a1/ffffff?text=Chua+Long+Son',
     CAST('2026-12-05T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Viện Hải dương học',
     N'Số 1 Cầu Đá, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Cơ sở nghiên cứu biển lâu đời lưu giữ hàng chục nghìn mẫu sinh vật biển quý hiếm, nổi bật với bộ xương cá voi khổng lồ và khu thủy cung sinh động.',
     N'https://placehold.co/800x500/0ea5e9/ffffff?text=Vien+Hai+Duong+Hoc',
     CAST('2026-12-06T08:00:00' AS DATETIME2)),

    (N'Thiên nhiên & Check-in',
     N'Hòn Chồng',
     N'Đường Phạm Văn Đồng, Vĩnh Phước, Nha Trang, Khánh Hòa',
     N'Quần thể khối đá tự nhiên xếp chồng kỳ thú vươn ra biển xanh, nơi du khách vừa ngắm vịnh Nha Trang vừa thưởng thức âm nhạc dân tộc truyền thống.',
     N'https://placehold.co/800x500/0284c7/ffffff?text=Hon+Chong',
     CAST('2026-12-07T08:00:00' AS DATETIME2)),

    (N'Biển & Đảo',
     N'Đảo Hòn Tằm',
     N'Vịnh Nha Trang, Vĩnh Nguyên, Nha Trang, Khánh Hòa',
     N'Hòn đảo nghỉ dưỡng yên bình nổi tiếng với bãi biển êm đềm, dịch vụ tắm bùn khoáng trên đảo và các hoạt động chèo kayak, dù bay.',
     N'https://placehold.co/800x500/0369a1/ffffff?text=Dao+Hon+Tam',
     CAST('2026-12-08T08:00:00' AS DATETIME2)),

    (N'Di tích & Văn hóa',
     N'Nhà thờ Đá Nha Trang',
     N'Số 1 Thái Nguyên, Phước Tân, Nha Trang, Khánh Hòa',
     N'Công trình kiến trúc Gothic cổ kính xây hoàn toàn bằng đá chẻ trên đỉnh đồi Hoàng Lân, là điểm tham quan văn hóa và chụp ảnh rất được yêu thích.',
     N'https://placehold.co/800x500/0ea5e9/ffffff?text=Nha+Tho+Da',
     CAST('2026-12-09T08:00:00' AS DATETIME2)),

    (N'Ẩm thực địa phương',
     N'Chợ Đầm Nha Trang',
     N'Đường Phan Bội Châu, Xương Huân, Nha Trang, Khánh Hòa',
     N'Khu chợ truyền thống mang biểu tượng kiến trúc hoa sen tại trung tâm thành phố, nơi hội tụ đặc sản nem nướng, bún chả cá, hải sản khô và quà lưu niệm.',
     N'https://placehold.co/800x500/0284c7/ffffff?text=Cho+Dam+Nha+Trang',
     CAST('2026-12-09T09:00:00' AS DATETIME2))
) AS v(CategoryName, PlaceName, Address, Description, ImageUrl, CreatedAt)
INNER JOIN dbo.Categories c ON c.CategoryName = v.CategoryName
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Places p WHERE p.PlaceName = v.PlaceName
);
GO
