using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class Package
    {
        // Properties
        public int PackageID { get; private set; }
        public string PackageName { get; private set; }
        public string PackageLocation { get; private set; }
        public string PackageDuration { get; private set; }
        public string PackageDescription { get; private set; }
        public int PackageCapacity { get; private set; }
        public float PackagePerPersonCost { get; private set; }

        // Constructor
        public Package(int packageID, string packageName, string packageLocation, string packageDuration, string packageDescription, int packageCapacity, float packagePerPersonCost)
        {
            PackageID = packageID;
            PackageName = packageName;
            PackageLocation = packageLocation;
            PackageDuration = packageDuration;
            PackageDescription = packageDescription;
            PackageCapacity = packageCapacity;
            PackagePerPersonCost = packagePerPersonCost;
        }
        // Method to update package cost
        public void UpdateCost(float newCost)
        {
            if (newCost > 0)
                PackagePerPersonCost = newCost;
            else
                throw new ArgumentException("Cost must be greater than zero.");
        }
    }
}
