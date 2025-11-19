using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class RoomDetails
    {
        // Properties
        public int RoomId { get; set; }
        public string RoomDetailsInfo { get; set; }
        public int NumberOfRooms { get; set; }
        public int NumberOfBookedRooms { get; set; }
        public string RoomBedType { get; set; }
        public float RoomPrice { get; set; }
        public int RoomCapacity { get; set; }
        public string OtherFacilities { get; set; }

        public float RoomRefundableIncreasingPrice { get; set; }
        public float RoomNonRefundableIncreasingPrice { get; set; }

        // Constructor 1
        public RoomDetails(string roomDetailsInfo, int numberOfRooms, string roomBedType, float roomPrice, int roomCapacity, string otherFacilities)
        {
            RoomDetailsInfo = roomDetailsInfo;
            NumberOfRooms = numberOfRooms;
            RoomBedType = roomBedType;
            RoomPrice = roomPrice;
            RoomCapacity = roomCapacity;
            OtherFacilities = otherFacilities;
        }

        // Constructor 2
        public RoomDetails(int roomId,string roomDetailsInfo, int numberOfRooms,int numberOfBookedRooms, string roomBedType, float roomPrice, int roomCapacity, string otherFacilities,float roomRefundableIncreasingPrice,float roomNonefundableIncreasingPrice)
        {
            RoomId = roomId;
            RoomDetailsInfo = roomDetailsInfo;
            NumberOfRooms = numberOfRooms;
            NumberOfBookedRooms = numberOfBookedRooms;
            RoomBedType = roomBedType;
            RoomPrice = roomPrice;
            RoomCapacity = roomCapacity;
            OtherFacilities = otherFacilities;
            RoomRefundableIncreasingPrice = roomRefundableIncreasingPrice;
            RoomNonRefundableIncreasingPrice = roomNonefundableIncreasingPrice;
        }
    }
}
