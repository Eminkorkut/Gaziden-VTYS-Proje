using System;
using System.Collections.Generic;
using System.IO;

namespace Gaziden_VTYS_Proje.Models
{
    public sealed class CreateListingDbCommand
    {
        public int ModelId { get; set; }
        public int CategoryId { get; set; }
        public int DistrictId { get; set; }
        public string TrimLevel { get; set; }
        public short ModelYear { get; set; }
        public int Mileage { get; set; }
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public string BodyType { get; set; }
        public string Color { get; set; }
        public string VehicleCondition { get; set; }
        public int? EngineDisplacementCc { get; set; }
        public int? EnginePowerHp { get; set; }
        public string DriveType { get; set; }
        public bool? HasHeavyDamageRecord { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool? IsExchangeAvailable { get; set; }
        public bool? HasWarranty { get; set; }
        public byte[][] ImageData { get; set; }
        public string[] ImageFileNames { get; set; }
        public string[] ImageMimeTypes { get; set; }
        public short[] ImageDisplayOrders { get; set; }

        public string Validate()
        {
            string baseError = ValidateCommonFields(
                ModelId,
                CategoryId,
                DistrictId,
                ModelYear,
                Mileage,
                FuelType,
                Transmission,
                BodyType,
                Color,
                VehicleCondition,
                EngineDisplacementCc,
                EnginePowerHp,
                Title,
                Description,
                Price);
            if (baseError != null)
            {
                return baseError;
            }

            return ListingImageValidator.ValidateParallelArrays(ImageData, ImageFileNames, ImageMimeTypes, ImageDisplayOrders);
        }

        internal static string ValidateCommonFields(
            int modelId,
            int categoryId,
            int districtId,
            short modelYear,
            int mileage,
            string fuelType,
            string transmission,
            string bodyType,
            string color,
            string vehicleCondition,
            int? engineDisplacementCc,
            int? enginePowerHp,
            string title,
            string description,
            decimal price)
        {
            if (categoryId <= 0) return "Lütfen geçerli bir taşıt kategorisi seçin.";
            if (modelId <= 0) return "Lütfen geçerli bir marka ve model seçin.";
            if (districtId <= 0) return "Lütfen geçerli bir şehir ve ilçe seçin.";
            if (modelYear < 1950 || modelYear > DateTime.Today.Year) return "Model yılı 1950 ile güncel yıl arasında olmalıdır.";
            if (mileage < 0 || mileage > 2000000) return "Kilometre değeri 0 ile 2.000.000 arasında olmalıdır.";
            if (string.IsNullOrWhiteSpace(fuelType)) return "Lütfen yakıt tipini seçin.";
            if (string.IsNullOrWhiteSpace(transmission)) return "Lütfen vites tipini seçin.";
            if (string.IsNullOrWhiteSpace(bodyType)) return "Lütfen kasa tipini seçin.";
            if (string.IsNullOrWhiteSpace(color)) return "Lütfen araç rengini seçin.";
            if (string.IsNullOrWhiteSpace(vehicleCondition)) return "Lütfen araç durumunu seçin.";

            bool isElectric = string.Equals(fuelType.Trim(), "Elektrik", StringComparison.OrdinalIgnoreCase);
            if (!isElectric && engineDisplacementCc.HasValue && (engineDisplacementCc.Value < 600 || engineDisplacementCc.Value > 8000))
            {
                return "Motor hacmi belirtildiyse 600 ile 8.000 cc arasında olmalıdır.";
            }

            if (enginePowerHp.HasValue && (enginePowerHp.Value < 40 || enginePowerHp.Value > 1500))
            {
                return "Motor gücü belirtildiyse 40 ile 1.500 HP arasında olmalıdır.";
            }

            string cleanTitle = (title ?? string.Empty).Trim();
            if (cleanTitle.Length < 10 || cleanTitle.Length > 150) return "İlan başlığı 10 ile 150 karakter arasında olmalıdır.";

            string cleanDesc = (description ?? string.Empty).Trim();
            if (cleanDesc.Length < 20 || cleanDesc.Length > 5000) return "İlan açıklaması 20 ile 5.000 karakter arasında olmalıdır.";

            if (price <= 0m || price > 100000000m) return "İlan fiyatı 0 TL'den büyük ve en fazla 100.000.000 TL olmalıdır.";

            return null;
        }
    }

    public sealed class UpdateListingDbCommand
    {
        public int ListingId { get; set; }
        public DateTimeOffset? ExpectedUpdatedAt { get; set; }
        public bool CheckConcurrency { get; set; }
        public int ModelId { get; set; }
        public int CategoryId { get; set; }
        public int DistrictId { get; set; }
        public string TrimLevel { get; set; }
        public short ModelYear { get; set; }
        public int Mileage { get; set; }
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public string BodyType { get; set; }
        public string Color { get; set; }
        public string VehicleCondition { get; set; }
        public int? EngineDisplacementCc { get; set; }
        public int? EnginePowerHp { get; set; }
        public string DriveType { get; set; }
        public bool? HasHeavyDamageRecord { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool? IsExchangeAvailable { get; set; }
        public bool? HasWarranty { get; set; }
        public bool ReplaceImages { get; set; }
        public byte[][] ImageData { get; set; }
        public string[] ImageFileNames { get; set; }
        public string[] ImageMimeTypes { get; set; }
        public short[] ImageDisplayOrders { get; set; }

        public UpdateListingDbCommand()
        {
            CheckConcurrency = true;
        }

        public string Validate()
        {
            if (ListingId <= 0)
            {
                return "Geçersiz ilan kimliği.";
            }

            string baseError = CreateListingDbCommand.ValidateCommonFields(
                ModelId,
                CategoryId,
                DistrictId,
                ModelYear,
                Mileage,
                FuelType,
                Transmission,
                BodyType,
                Color,
                VehicleCondition,
                EngineDisplacementCc,
                EnginePowerHp,
                Title,
                Description,
                Price);
            if (baseError != null)
            {
                return baseError;
            }

            if (ReplaceImages)
            {
                return ListingImageValidator.ValidateParallelArrays(ImageData, ImageFileNames, ImageMimeTypes, ImageDisplayOrders);
            }

            return null;
        }
    }

    public sealed class CreateListingDbResult
    {
        public int ListingId { get; set; }
        public int VehicleId { get; set; }
    }

    public sealed class ListingMutationResult
    {
        public bool IsSuccess { get; set; }
        public bool IsConcurrencyConflict { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public string ErrorMessage { get; set; }
        public int CreatedListingId { get; set; }
        public int CreatedVehicleId { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }

    public sealed class MyListingsReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public string PartialWarning { get; set; }
        public List<ListingPreviewModel> Listings { get; set; }
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InactiveCount { get; set; }
        public int SoldCount { get; set; }

        public MyListingsReadResult()
        {
            Listings = new List<ListingPreviewModel>();
        }

        public void DisposeOwnedImages()
        {
            if (Listings == null)
            {
                return;
            }

            for (int i = 0; i < Listings.Count; i++)
            {
                if (Listings[i] != null && Listings[i].CoverImage != null)
                {
                    Listings[i].CoverImage.Dispose();
                    Listings[i].CoverImage = null;
                }
            }
        }
    }

    public sealed class ListingForEditReadResult
    {
        public bool IsSuccess { get; set; }
        public bool NotFoundOrForbidden { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public ListingDetailModel Detail { get; set; }
        public List<ListingBinaryImage> OriginalImages { get; set; }

        public ListingForEditReadResult()
        {
            OriginalImages = new List<ListingBinaryImage>();
        }
    }

    /// <summary>
    /// İlan fotoğrafları için ikili imza (JPEG/PNG), boyut, dosya adı ve paralel dizi doğrulayıcısı.
    /// </summary>
    public static class ListingImageValidator
    {
        public const int MinPhotos = 1;
        public const int MaxPhotos = 10;
        public const long MaxImageBytes = 10L * 1024L * 1024L; // 10 MiB = 10485760 byte
        public const int MaxImagePixelDimension = 12000;

        public const string MimeJpeg = "image/jpeg";
        public const string MimePng = "image/png";

        /// <summary>
        /// Ham bayt dizisinin JPEG (FF D8 FF) veya PNG (89 50 4E 47 0D 0A 1A 0A) imzasını doğrular.
        /// Geçersizse null döner.
        /// </summary>
        public static string DetectMimeTypeBySignature(byte[] data)
        {
            if (data == null || data.Length < 4)
            {
                return null;
            }

            // JPEG SOI + marker: FF D8 FF
            if (data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
            {
                return MimeJpeg;
            }

            // PNG signature: 89 50 4E 47 0D 0A 1A 0A
            if (data.Length >= 8 &&
                data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47 &&
                data[4] == 0x0D && data[5] == 0x0A && data[6] == 0x1A && data[7] == 0x0A)
            {
                return MimePng;
            }

            return null;
        }

        public static string SanitizeFileName(string rawFileName, int fallbackOrder)
        {
            string name = string.IsNullOrWhiteSpace(rawFileName)
                ? string.Empty
                : Path.GetFileName(rawFileName.Trim());

            if (string.IsNullOrWhiteSpace(name))
            {
                name = "photo_" + fallbackOrder + ".jpg";
            }

            if (name.Length > 255)
            {
                name = name.Substring(0, 255);
            }

            return name;
        }

        /// <summary>
        /// Taslaktaki fotoğraf listesini kapak fotoğrafı display_order=1 olacak şekilde
        /// Stored Procedure için 4 paralel diziye dönüştürür.
        /// </summary>
        public static string BuildParallelArraysFromDraft(
            IList<ListingDraftPhotoItem> photos,
            out byte[][] imageData,
            out string[] fileNames,
            out string[] mimeTypes,
            out short[] displayOrders)
        {
            imageData = null;
            fileNames = null;
            mimeTypes = null;
            displayOrders = null;

            if (photos == null || photos.Count < MinPhotos || photos.Count > MaxPhotos)
            {
                return "İlan en az 1, en fazla 10 fotoğraf içermelidir.";
            }

            // Kapak fotoğrafını ilk sıraya (display_order = 1) yerleştir, diğerlerinin göreli sırasını koru
            List<ListingDraftPhotoItem> ordered = new List<ListingDraftPhotoItem>(photos.Count);
            ListingDraftPhotoItem cover = null;
            for (int i = 0; i < photos.Count; i++)
            {
                if (photos[i] != null && photos[i].IsCover && cover == null)
                {
                    cover = photos[i];
                }
            }

            if (cover == null)
            {
                cover = photos[0];
            }

            ordered.Add(cover);
            for (int i = 0; i < photos.Count; i++)
            {
                if (!object.ReferenceEquals(photos[i], cover))
                {
                    ordered.Add(photos[i]);
                }
            }

            int count = ordered.Count;
            byte[][] dataArr = new byte[count][];
            string[] nameArr = new string[count];
            string[] mimeArr = new string[count];
            short[] orderArr = new short[count];

            for (int i = 0; i < count; i++)
            {
                ListingDraftPhotoItem item = ordered[i];
                if (item == null || item.RawBytes == null || item.RawBytes.Length == 0)
                {
                    return "Fotoğraf ikili verisi eksik. Lütfen fotoğrafı tekrar seçin.";
                }

                if (item.RawBytes.Length > MaxImageBytes)
                {
                    return "Her fotoğraf en fazla 10 MiB boyutunda olmalıdır.";
                }

                string detectedMime = DetectMimeTypeBySignature(item.RawBytes);
                if (detectedMime == null)
                {
                    return "Yalnızca geçerli JPEG veya PNG biçimindeki fotoğraflar yüklenebilir.";
                }

                dataArr[i] = item.RawBytes;
                nameArr[i] = SanitizeFileName(item.FileName, i + 1);
                mimeArr[i] = detectedMime;
                orderArr[i] = (short)(i + 1);
            }

            string arrError = ValidateParallelArrays(dataArr, nameArr, mimeArr, orderArr);
            if (arrError != null)
            {
                return arrError;
            }

            imageData = dataArr;
            fileNames = nameArr;
            mimeTypes = mimeArr;
            displayOrders = orderArr;
            return null;
        }

        public static string ValidateParallelArrays(
            byte[][] imageData,
            string[] fileNames,
            string[] mimeTypes,
            short[] displayOrders)
        {
            if (imageData == null || imageData.Length < MinPhotos || imageData.Length > MaxPhotos)
            {
                return "İlan en az 1, en fazla 10 fotoğraf içermelidir.";
            }

            int count = imageData.Length;
            if (fileNames == null || fileNames.Length != count ||
                mimeTypes == null || mimeTypes.Length != count ||
                displayOrders == null || displayOrders.Length != count)
            {
                return "Fotoğraf parametre dizilerinin uzunlukları eşit olmalıdır.";
            }

            bool hasCover = false;
            HashSet<short> seenOrders = new HashSet<short>();

            for (int i = 0; i < count; i++)
            {
                byte[] bytes = imageData[i];
                if (bytes == null || bytes.Length == 0 || bytes.Length > MaxImageBytes)
                {
                    return "Her fotoğraf 0 bayttan büyük ve en fazla 10 MiB olmalıdır.";
                }

                string detectedMime = DetectMimeTypeBySignature(bytes);
                if (detectedMime == null)
                {
                    return "Fotoğraf içeriği geçerli JPEG veya PNG imzası taşımıyor.";
                }

                string mime = (mimeTypes[i] ?? string.Empty).Trim();
                if (!string.Equals(mime, MimeJpeg, StringComparison.Ordinal) &&
                    !string.Equals(mime, MimePng, StringComparison.Ordinal))
                {
                    return "Desteklenmeyen fotoğraf MIME tipi (yalnızca image/jpeg veya image/png).";
                }

                if (string.IsNullOrWhiteSpace(fileNames[i]) || fileNames[i].Length > 255)
                {
                    return "Fotoğraf dosya adı geçersiz.";
                }

                short order = displayOrders[i];
                if (order < 1 || order > MaxPhotos || !seenOrders.Add(order))
                {
                    return "Fotoğraf sıra numaraları 1 ile 10 arasında ve benzersiz olmalıdır.";
                }

                if (order == 1)
                {
                    hasCover = true;
                }
            }

            if (!hasCover)
            {
                return "Fotoğraflar arasında display_order = 1 olan kapak fotoğrafı bulunmalıdır.";
            }

            return null;
        }
    }
}
