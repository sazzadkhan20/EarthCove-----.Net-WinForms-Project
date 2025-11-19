using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class Queries
    {
        public string serviceProviderEmail = "Select SP_Password from ServiceProviderDetails where SP_Email = @Email";
        //Transport Query--
        public string transportIdsForServiceProviderId = "Select T_ID from ProviderAndTransport where SP_ID = @Id";
        public string transportDetails = "Select * from TransportDetails where T_ID = @tId";
        public string serviceProviderIDAndType = "Select SP_ID,SP_Type from ServiceProviderDetails where SP_Email = @Email";
        public string serviceProviderProfile = "Select * From ServiceProviderDetails Where SP_ID = @ServiceID";
        public string addNewTransport = "Insert into TransportDetails (T_ID,T_Name,T_Type,T_Departure,T_Destination,T_BusinessClassPrice,T_BusinessClassAvailableSeats," +
                                        "T_EconomyClassPrice,T_EconomyClassAvailableSeats,T_RouteInfo)" +
                                        " Values (@tid,@tname,@ttype,@tdep,@tdes,@tbusp,@tbusaseats,@tecop,@tecoaseats,@tri)";
        public string providerIdAndTransportId = "Insert into ProviderAndTransport (SP_ID,T_ID) Values (@spid,@tid)";
        public string updateTransportName = "Update TransportDetails set T_Name = @value where T_ID = @tid";
        public string updateTransportDeparture = "Update TransportDetails set T_Departure = @value where T_ID = @tid";
        public string updateTransportDestination = "Update TransportDetails set T_Destination = @value where T_ID = @tid";
        public string updateTransportBusinessClassSeats = "Update TransportDetails set T_BusinessClassAvailableSeats = @value where T_ID = @tid";
        public string updateTransportEconomyClassSeats = "Update TransportDetails set T_EconomyClassAvailableSeats = @value where T_ID = @tid";
        public string updateTransportBusinessClassPrice = "Update TransportDetails set T_BusinessClassPrice = @value where T_ID = @tid";
        public string updateTransportEconomyClassPrice = "Update TransportDetails set T_EconomyClassPrice = @value where T_ID = @tid";
        public string updateTransportRouteInfo = "Update TransportDetails set T_RouteInfo = @value where T_ID = @tid";
        public string updateTransportBusinessClassIncreasingPrice = "Update TransportDetails set T_BusinessClassIncreasingPrice = @value where T_ID = @tid";
        public string updateTransportEconomyClassIncreasingPrice = "Update TransportDetails set T_EconomyClassIncreasingPrice = @value where T_ID = @tid";

        //Hotel Query
        public string addNewHotel = "Insert into HotelDetails (H_ID,H_Name,H_CityName,H_LocationDetails,H_Description,H_Images," +
                                    "H_StartingPrice,H_TotalAvailableRooms) Values (@hid,@hname,@hcname,@hlocdetails,@hdescription," +
                                    "@himages,@hstartingprice,@htotalarooms)";
        public string addNewRoomForHotel = "Insert into HotelAndRoomDetails (H_ID,R_Details,NumberOfAvailableRooms,R_BedType,R_Price,R_Capacity," +
                                           "R_OtherFacilities,R_Images) Values (@hid,@rdeatils,@numofarooms,@rbedtype,@rprice,@rcapacity,@rotherfacilities,@rimages)";
        public string providerIdAndHotelId = "Insert into ProviderAndHotel (SP_ID,H_ID) Values (@spid,@hid)";
        public string hotelIdsForServiceProviderId = "Select H_ID from ProviderAndHotel where SP_ID = @Id";
        public string hotelDetails = "Select * from HotelDetails where H_ID = @hId";
        public string roomDetails = "Select * from HotelAndRoomDetails where H_ID = @hId";
        public string updateHotelStartingPrice = "Update HotelDetails set H_StartingPrice = @value where H_ID = @hId";
        public string updateHotelAvailableRooms = "Update HotelDetails set H_TotalAvailableRooms = @value where H_ID = @hId";
        public string updateHotelName = "Update HotelDetails set H_Name = @value where H_ID = @hId";
        public string updateHotelCityName = "Update HotelDetails set H_CityName = @value where H_ID = @hId";
        public string updateHotelLocation = "Update HotelDetails set H_LocationDetails = @value where H_ID = @hId";
        public string updateHotelDescription = "Update HotelDetails set H_Description = @value where H_ID = @hId";
        public string updateHotelRoomDetails = "Update HotelAndRoomDetails set R_Details = @value where R_ID = @hId";
        public string updateHotelRoomBedType = "Update HotelAndRoomDetails set R_BedType = @value where R_ID = @hId";
        public string updateHotelRoomPrice = "Update HotelAndRoomDetails set R_Price = @value where R_ID = @hId";
        public string updateHotelRoomCapacity = "Update HotelAndRoomDetails set R_Capacity = @value where R_ID = @hId";
        public string updateHotelRoomOtherFacilities = "Update HotelAndRoomDetails set R_OtherFacilities = @value where R_ID = @hId";
        public string updateHotelNumOfRooms = "Update HotelAndRoomDetails set NumberOfAvailableRooms = @value where R_ID = @hId";
        public string deleteHotelRoom = "Delete from HotelAndRoomDetails where R_Id = @id";
        public string hotelNameAndLocation = "Select H_CityName,H_Name from HotelDetails";
        public string hotelDetailsInfo1 = "Select * from HotelDetails where H_Name = @value";
        public string hotelDetailsInfo2 = "Select * from HotelDetails where H_CityName = @value";

        //Management query
        public string managementPassword = "Select M_Password from ManagementDetails where M_Email = @Email";
        public string ListOfProviders = "Select * From ServiceProviderDetails Where M_ID = @id";
        public string ListOfPackages = "Select * From PackageDetails Where M_ID = @id";
        public string ListOfUsers = "Select * From UserDetails Where M_ID = @id";
        public string adminInfo = "Select * From ManagementDetails where M_ID = @id";
        public string adminId = "Select M_ID From ManagementDetails where M_Email = @Email";

        //User Query
        public string userPassword = "Select U_Password from UserDetails where U_Email = @Email";
        public string userPasswordChange = "Update UserDetails Set U_Password = @val WHERE U_Email = @Email";
        public string signInUser = "Insert into UserDetails (U_Email,U_Password,U_Mobile) Values (@email,@pass,@mobile)";
    }
}
