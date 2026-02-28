
namespace Layla.App.Core.Enums
{
    public class ApartmentEnums
    {
        #region Enums
        public enum Amenities
        {
            ShellAndCore,
            Basic,
            Standard,
            Good,
            Luxury,
            SuperLuxury,
            FullyFitted,
        }
        public enum ApartmentView
        {
            SeaView,
            MountainView,
            CityView,
            GardenView,
            StreetView,
            PanoramicView,
            DualAspect,
            CornerView,
            None
        }
        public enum BuildingType
        {
            Apartment,
            Villa,                  // فيلا
            Townhouse,              // تاون هاوس
            TwinHouse,              // منزل ثنائي
            DetachedHouse,          // منزل منفصل
            SemiDetachedHouse,      // منزل شبه منفصل
            Duplex,                 // دوبلكس
            Triplex,                // تريبلوكس
            Penthouse,              // بنتهاوس
            Palace,                 // قصر
            Farmhouse,              // مزرعة
            Chalet,                 // شاليه
        }
        #endregion
    }
}
