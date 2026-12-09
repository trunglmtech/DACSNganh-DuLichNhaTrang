using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NhaTrangTravel.Algorithms;
using NhaTrangTravel.Models;

namespace NhaTrangTravel.Tests
{
    [TestClass]
    public class PlaceAlgorithmsTests
    {
        public TestContext TestContext { get; set; }

        private static List<Place> CreateSamplePlaces()
        {
            DateTime baseTime = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);
            return new List<Place>
            {
                new Place { PlaceId = 1, PlaceName = "Tháp Bà Ponagar", Address = "Đường 2 Tháng 4, Vĩnh Phước, Nha Trang", CreatedAt = baseTime.AddDays(1) },
                new Place { PlaceId = 2, PlaceName = "Đảo Hòn Mun", Address = "Vịnh Nha Trang, Vĩnh Nguyên", CreatedAt = baseTime.AddDays(3) },
                new Place { PlaceId = 3, PlaceName = "VinWonders Nha Trang", Address = "Đảo Hòn Tre, Vĩnh Nguyên", CreatedAt = baseTime.AddDays(2) },
                new Place { PlaceId = 4, PlaceName = "Bãi biển Trần Phú", Address = "Đường Trần Phú, Lộc Thọ", CreatedAt = baseTime.AddDays(4) },
                new Place { PlaceId = 5, PlaceName = "Chùa Long Sơn", Address = "Số 22 Đường 23 Tháng 10, Phương Sơn", CreatedAt = baseTime.AddDays(2) }
            };
        }

        private static List<Place> GenerateSyntheticPlaces(int count)
        {
            var random = new Random(42);
            var list = new List<Place>(count);
            DateTime baseTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            for (int i = 1; i <= count; i++)
            {
                list.Add(new Place
                {
                    PlaceId = i,
                    CategoryId = (i % 5) + 1,
                    PlaceName = $"Địa điểm Nha Trang {random.Next(1000, 9999)} #{i}",
                    Address = i % 10 == 0 ? "Đường Trần Phú, Nha Trang" : $"Phường {(i % 12) + 1}, Nha Trang",
                    Description = "Mô tả địa điểm du lịch mẫu.",
                    CreatedAt = baseTime.AddMinutes(random.Next(0, 50000))
                });
            }

            return list;
        }

        [TestMethod]
        public void LinearSearchByKeyword_MatchesLinqWhere_AcrossNormalAndEdgeCases()
        {
            List<Place> sample = CreateSamplePlaces();

            // 1. Từ khóa khớp trong tên và địa chỉ (không phân biệt hoa/thường)
            string[] keywords = { "nha trang", "VĨNH NGUYÊN", "ponagar", "không tồn tại", "", "   " };
            foreach (string keyword in keywords)
            {
                List<Place> custom = PlaceAlgorithms.LinearSearchByKeyword(sample, keyword);

                string trimmed = keyword.Trim();
                List<Place> linq = string.IsNullOrEmpty(trimmed)
                    ? sample.ToList()
                    : sample.Where(p =>
                        (!string.IsNullOrEmpty(p.PlaceName) && p.PlaceName.IndexOf(trimmed, StringComparison.CurrentCultureIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(p.Address) && p.Address.IndexOf(trimmed, StringComparison.CurrentCultureIgnoreCase) >= 0))
                        .ToList();

                CollectionAssert.AreEqual(
                    linq.Select(p => p.PlaceId).ToList(),
                    custom.Select(p => p.PlaceId).ToList(),
                    $"Sai lệch kết quả tìm kiếm với từ khóa '{keyword}'.");
            }

            // 2. Danh sách rỗng & null
            Assert.AreEqual(0, PlaceAlgorithms.LinearSearchByKeyword(new List<Place>(), "Nha Trang").Count);
            Assert.AreEqual(0, PlaceAlgorithms.LinearSearchByKeyword(null, "Nha Trang").Count);
        }

        [TestMethod]
        public void BinarySearchById_MatchesArrayBinarySearch_AcrossBoundaryCases()
        {
            List<Place> sorted = CreateSamplePlaces();
            int[] ids = sorted.Select(p => p.PlaceId).ToArray();

            int[] targets = { 1, 3, 5, 0, 99 };
            foreach (int targetId in targets)
            {
                Place customResult = PlaceAlgorithms.BinarySearchById(sorted, targetId);
                int arrayIdx = Array.BinarySearch(ids, targetId);
                Place expected = arrayIdx >= 0 ? sorted[arrayIdx] : null;

                Assert.AreEqual(expected?.PlaceId, customResult?.PlaceId, $"Sai lệch BinarySearch với ID = {targetId}");
            }

            // Danh sách 1 phần tử
            var single = new List<Place> { new Place { PlaceId = 7, PlaceName = "Hòn Chồng" } };
            Assert.AreEqual(7, PlaceAlgorithms.BinarySearchById(single, 7)?.PlaceId);
            Assert.IsNull(PlaceAlgorithms.BinarySearchById(single, 8));

            // Danh sách rỗng & null
            Assert.IsNull(PlaceAlgorithms.BinarySearchById(new List<Place>(), 1));
            Assert.IsNull(PlaceAlgorithms.BinarySearchById(null, 1));
        }

        [TestMethod]
        public void MergeSort_MatchesLinqOrderBy_AndPreservesStability()
        {
            List<Place> sample = CreateSamplePlaces();

            // Sắp xếp theo tên tăng dần
            List<Place> customByName = PlaceAlgorithms.MergeSort(
                sample,
                (a, b) => string.Compare(a.PlaceName, b.PlaceName, StringComparison.CurrentCulture));
            List<Place> linqByName = sample
                .OrderBy(p => p.PlaceName, StringComparer.CurrentCulture)
                .ToList();

            CollectionAssert.AreEqual(
                linqByName.Select(p => p.PlaceId).ToList(),
                customByName.Select(p => p.PlaceId).ToList());

            // Kiểm tra tính ổn định (Stable Sort): PlaceId 3 và 5 có cùng CreatedAt -> giữ nguyên thứ tự 3 trước 5
            List<Place> customByDate = PlaceAlgorithms.MergeSort(
                sample,
                (a, b) => a.CreatedAt.CompareTo(b.CreatedAt));
            List<Place> linqByDate = sample
                .OrderBy(p => p.CreatedAt)
                .ToList();

            CollectionAssert.AreEqual(
                linqByDate.Select(p => p.PlaceId).ToList(),
                customByDate.Select(p => p.PlaceId).ToList());

            // Trường hợp biên: rỗng và 1 phần tử
            Assert.AreEqual(0, PlaceAlgorithms.MergeSort(new List<Place>(), (a, b) => a.PlaceId.CompareTo(b.PlaceId)).Count);
            List<Place> single = PlaceAlgorithms.MergeSort(
                new List<Place> { sample[0] },
                (a, b) => a.PlaceId.CompareTo(b.PlaceId));
            Assert.AreEqual(1, single.Count);
            Assert.AreEqual(sample[0].PlaceId, single[0].PlaceId);
        }

        [TestMethod]
        public void Benchmark_CompareCustomAlgorithmsWithDotNetLibrary()
        {
            int[] sizes = { 100, 1000, 10000 };

            foreach (int n in sizes)
            {
                List<Place> dataset = GenerateSyntheticPlaces(n);
                int[] sortedIds = dataset.Select(p => p.PlaceId).ToArray();
                int targetId = n - 1;

                // 1. LinearSearch vs LINQ Where
                var sw = Stopwatch.StartNew();
                List<Place> customSearch = PlaceAlgorithms.LinearSearchByKeyword(dataset, "Trần Phú");
                sw.Stop();
                double customSearchMs = sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                List<Place> linqSearch = dataset
                    .Where(p => p.PlaceName.IndexOf("Trần Phú", StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                                p.Address.IndexOf("Trần Phú", StringComparison.CurrentCultureIgnoreCase) >= 0)
                    .ToList();
                sw.Stop();
                double linqSearchMs = sw.Elapsed.TotalMilliseconds;
                Assert.AreEqual(linqSearch.Count, customSearch.Count);

                // 2. BinarySearch vs Array.BinarySearch
                sw.Restart();
                Place customBinary = PlaceAlgorithms.BinarySearchById(dataset, targetId);
                sw.Stop();
                double customBinaryMs = sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                int netBinaryIdx = Array.BinarySearch(sortedIds, targetId);
                sw.Stop();
                double netBinaryMs = sw.Elapsed.TotalMilliseconds;
                Assert.AreEqual(sortedIds[netBinaryIdx], customBinary.PlaceId);

                // 3. MergeSort vs LINQ OrderBy
                sw.Restart();
                List<Place> customSort = PlaceAlgorithms.MergeSort(
                    dataset,
                    (a, b) => string.Compare(a.PlaceName, b.PlaceName, StringComparison.Ordinal));
                sw.Stop();
                double customSortMs = sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                List<Place> linqSort = dataset.OrderBy(p => p.PlaceName, StringComparer.Ordinal).ToList();
                sw.Stop();
                double linqSortMs = sw.Elapsed.TotalMilliseconds;
                Assert.AreEqual(linqSort[0].PlaceId, customSort[0].PlaceId);
                Assert.AreEqual(linqSort[n - 1].PlaceId, customSort[n - 1].PlaceId);

                TestContext.WriteLine(
                    $"[n={n}] LinearSearch: {customSearchMs:F4} ms vs LINQ: {linqSearchMs:F4} ms | " +
                    $"BinarySearch: {customBinaryMs:F4} ms vs Array.BinarySearch: {netBinaryMs:F4} ms | " +
                    $"MergeSort: {customSortMs:F4} ms vs LINQ OrderBy: {linqSortMs:F4} ms");
            }
        }
    }
}
