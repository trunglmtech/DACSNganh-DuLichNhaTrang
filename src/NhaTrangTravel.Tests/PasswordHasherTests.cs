using Microsoft.VisualStudio.TestTools.UnitTesting;
using NhaTrangTravel.Security;

namespace NhaTrangTravel.Tests
{
    [TestClass]
    public class PasswordHasherTests
    {
        [TestMethod]
        public void HashAndVerify_ValidAndInvalidPasswords_WorkAsExpected()
        {
            string hash1 = PasswordHasher.Hash("MatKhau@2026");
            string hash2 = PasswordHasher.Hash("MatKhau@2026");

            // Mỗi lần băm sinh salt khác nhau
            Assert.AreNotEqual(hash1, hash2);

            Assert.IsTrue(PasswordHasher.Verify("MatKhau@2026", hash1));
            Assert.IsTrue(PasswordHasher.Verify("MatKhau@2026", hash2));
            Assert.IsFalse(PasswordHasher.Verify("SaiMatKhau", hash1));
            Assert.IsFalse(PasswordHasher.Verify("", hash1));
            Assert.IsFalse(PasswordHasher.Verify("MatKhau@2026", "chuoi-khong-hop-le"));
            Assert.IsFalse(PasswordHasher.Verify(null, hash1));
            Assert.IsFalse(PasswordHasher.Verify("MatKhau@2026", null));
        }

        [TestMethod]
        public void Verify_SeededAdminPasswordHash_MatchesAdmin123()
        {
            // Chuỗi hash của tài khoản admin trong database/02_SeedData.sql
            const string seededHash = "10000.0mISPvvzZkgk99NJMGDUSQ==.Jy/ok7BBqNukQIgujLgXGqhwzeptopRF2EUsKmtI4iw=";

            Assert.IsTrue(PasswordHasher.Verify("Admin@123", seededHash));
            Assert.IsFalse(PasswordHasher.Verify("admin123", seededHash));
        }
    }
}
