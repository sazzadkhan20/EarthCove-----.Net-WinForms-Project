using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class Hotel
    {
        // Properties
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public string HotelCityName { get; set; }
        public string HotelLocationDetails { get; set; }
        public string HotelDescription { get; set; }
        public int HotelRating { get; set; }
        public float HotelStartingPrice { get; set; }
        public int HotelTotalAvaialbeRooms { get; set; }
        public int HotelTotalBookedRooms { get; set; }

        // Constructor
        public Hotel(
            int hotelId,
            string hotelName,
            string hotelCityName,
            string hotelLocationDetails,
            string hotelDescription,
            int hotelRating,
            float hotelStartingPrice,
            int hotelTotalAvailableRooms,
            int hotelTotalBookedRooms)
        {
            HotelId = hotelId;
            HotelName = hotelName;
            HotelCityName = hotelCityName;
            HotelLocationDetails = hotelLocationDetails;
            HotelDescription = hotelDescription;
            HotelRating = hotelRating;
            HotelStartingPrice = hotelStartingPrice;
            HotelTotalAvaialbeRooms = hotelTotalAvailableRooms;
            HotelTotalBookedRooms = hotelTotalBookedRooms;
        }
    }
}
