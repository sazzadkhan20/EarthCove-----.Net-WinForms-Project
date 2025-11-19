using System;
using System.Collections.Generic;
using System.Drawing;

namespace EarthCove.Classes
{
    public class Transport
    {
        // Properties
        public int TransportId { get; set; }
        public string TransportName { get; set; }
        public string TransportType { get; set; }
        public string TransportDeparture { get; set; }
        public string TransportDestination { get; set; }
        public int TransportBusinessClassAvailableSeats { get; set; }
        public int TransportEconomyClassAvailableSeats { get; set; }
        public int TransportBusinessClassBookedSeats { get; set; }
        public int TransportEconomyClassBookedSeats { get; set; }
        public float TransportBusinessClassPrice { get; set; }
        public float TransportEconomyClassPrice { get; set; }
        public int TransportRouteInfo { get; set; }
        public float TransportBusinessClassIncreasingPrice { get; set; }
        public float TransportEconomyClassIncreasingPrice { get; set; }

        // Constructor
        public Transport(
            int transportId,
            string transportName,
            string transportType,
            string transportDeparture,
            string transportDestination,
            int transportBusinessClassAvailableSeats,
            int transportEconomyClassAvailableSeats,
            int transportBusinessClassBookedSeats,
            int transportEconomyClassBookedSeats,
            float transportBusinessClassPrice,
            float transportEconomyClassPrice,
            int transportrouteInfo)
        {
            TransportId = transportId;
            TransportName = transportName;
            TransportType = transportType;
            TransportDeparture = transportDeparture;
            TransportDestination = transportDestination;
            TransportBusinessClassAvailableSeats = transportBusinessClassAvailableSeats;
            TransportEconomyClassAvailableSeats = transportEconomyClassAvailableSeats;
            TransportBusinessClassBookedSeats = transportBusinessClassBookedSeats;
            TransportEconomyClassBookedSeats = transportEconomyClassBookedSeats;
            TransportBusinessClassPrice = transportBusinessClassPrice;
            TransportEconomyClassPrice = transportEconomyClassPrice;
            TransportRouteInfo = transportrouteInfo;
        }
        // Constructor
        public Transport(
            int transportId,
            string transportName,
            string transportType,
            string transportDeparture,
            string transportDestination,
            int transportBusinessClassAvailableSeats,
            int transportEconomyClassAvailableSeats,
            int transportBusinessClassBookedSeats,
            int transportEconomyClassBookedSeats,
            float transportBusinessClassPrice,
            float transportEconomyClassPrice,
            int transportrouteInfo,
            float transportBusinessClassIncreasingPrice,
            float transportEconomyClassIncreasingPrice)
        {
            TransportId = transportId;
            TransportName = transportName;
            TransportType = transportType;
            TransportDeparture = transportDeparture;
            TransportDestination = transportDestination;
            TransportBusinessClassAvailableSeats = transportBusinessClassAvailableSeats;
            TransportEconomyClassAvailableSeats = transportEconomyClassAvailableSeats;
            TransportBusinessClassBookedSeats = transportBusinessClassBookedSeats;
            TransportEconomyClassBookedSeats = transportEconomyClassBookedSeats;
            TransportBusinessClassPrice = transportBusinessClassPrice;
            TransportEconomyClassPrice = transportEconomyClassPrice;
            TransportRouteInfo = transportrouteInfo;
            TransportBusinessClassIncreasingPrice = transportBusinessClassIncreasingPrice;
            TransportEconomyClassIncreasingPrice = transportEconomyClassIncreasingPrice;
        }
    }
}
