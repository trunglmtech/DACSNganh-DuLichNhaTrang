using System;
using System.Collections.Generic;
using NhaTrangTravel.Models;

namespace NhaTrangTravel.Algorithms
{
    /// <summary>
    /// Lớp tự cài đặt 3 thuật toán cốt lõi (Tìm kiếm tuyến tính, Tìm kiếm nhị phân, MergeSort)
    /// theo môn Cấu trúc dữ liệu và giải thuật.
    /// </summary>
    public static class PlaceAlgorithms
    {
        /// <summary>
        /// 1. Tìm kiếm tuyến tính địa điểm theo từ khóa (khớp một phần tên hoặc địa chỉ, không phân biệt hoa/thường).
        /// Độ phức tạp thời gian: O(n).
        /// </summary>
        public static List<Place> LinearSearchByKeyword(IList<Place> places, string keyword)
        {
            var results = new List<Place>();
            if (places == null || places.Count == 0)
            {
                return results;
            }

            string normalized = keyword == null ? string.Empty : keyword.Trim();
            if (normalized.Length == 0)
            {
                for (int i = 0; i < places.Count; i++)
                {
                    if (places[i] != null)
                    {
                        results.Add(places[i]);
                    }
                }
                return results;
            }

            for (int i = 0; i < places.Count; i++)
            {
                Place place = places[i];
                if (place == null)
                {
                    continue;
                }

                bool matchName = !string.IsNullOrEmpty(place.PlaceName) &&
                                 place.PlaceName.IndexOf(normalized, StringComparison.CurrentCultureIgnoreCase) >= 0;
                bool matchAddress = !string.IsNullOrEmpty(place.Address) &&
                                    place.Address.IndexOf(normalized, StringComparison.CurrentCultureIgnoreCase) >= 0;

                if (matchName || matchAddress)
                {
                    results.Add(place);
                }
            }

            return results;
        }

        /// <summary>
        /// 2. Tìm kiếm nhị phân theo mã PlaceId trên danh sách đã sắp xếp tăng dần theo PlaceId.
        /// Độ phức tạp thời gian: O(log n), không gian phụ: O(1).
        /// </summary>
        public static Place BinarySearchById(IList<Place> sortedPlaces, int targetPlaceId)
        {
            if (sortedPlaces == null || sortedPlaces.Count == 0)
            {
                return null;
            }

            int left = 0;
            int right = sortedPlaces.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                Place midPlace = sortedPlaces[mid];
                if (midPlace == null)
                {
                    return null;
                }

                if (midPlace.PlaceId == targetPlaceId)
                {
                    return midPlace;
                }

                if (midPlace.PlaceId < targetPlaceId)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return null;
        }

        /// <summary>
        /// 3. Sắp xếp trộn (MergeSort) danh sách địa điểm theo tiêu chí comparison truyền vào.
        /// Độ phức tạp thời gian: O(n log n) mọi trường hợp, đảm bảo tính ổn định (Stable Sort).
        /// </summary>
        public static List<Place> MergeSort(IList<Place> places, Comparison<Place> comparison)
        {
            if (comparison == null)
            {
                throw new ArgumentNullException(nameof(comparison));
            }

            if (places == null || places.Count == 0)
            {
                return new List<Place>();
            }

            var items = new Place[places.Count];
            for (int i = 0; i < places.Count; i++)
            {
                items[i] = places[i];
            }

            if (items.Length > 1)
            {
                var buffer = new Place[items.Length];
                MergeSortRange(items, buffer, 0, items.Length - 1, comparison);
            }

            return new List<Place>(items);
        }

        private static void MergeSortRange(Place[] items, Place[] buffer, int left, int right, Comparison<Place> comparison)
        {
            if (left >= right)
            {
                return;
            }

            int mid = left + (right - left) / 2;
            MergeSortRange(items, buffer, left, mid, comparison);
            MergeSortRange(items, buffer, mid + 1, right, comparison);
            Merge(items, buffer, left, mid, right, comparison);
        }

        private static void Merge(Place[] items, Place[] buffer, int left, int mid, int right, Comparison<Place> comparison)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                // Dùng <= 0 để giữ nguyên thứ tự tương đối của các phần tử bằng nhau (Stable Sort).
                if (comparison(items[i], items[j]) <= 0)
                {
                    buffer[k++] = items[i++];
                }
                else
                {
                    buffer[k++] = items[j++];
                }
            }

            while (i <= mid)
            {
                buffer[k++] = items[i++];
            }

            while (j <= right)
            {
                buffer[k++] = items[j++];
            }

            for (int idx = left; idx <= right; idx++)
            {
                items[idx] = buffer[idx];
            }
        }
    }
}
