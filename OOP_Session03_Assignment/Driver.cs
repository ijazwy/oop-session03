using System;

namespace OOP_Session03_Assignment
{
    // Aggregation: a driver is an independent object. A delivery center only refers to one.
    public class Driver
    {
        private int _driverId;
        private string _fullName = string.Empty;
        private string _phoneNumber = string.Empty;

        public int DriverId
        {
            get { return _driverId; }
            set
            {
                if (value > 0)
                {
                    _driverId = value;
                }
            }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _fullName = value;
                }
            }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _phoneNumber = value;
                }
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            if (driverId <= 0)
                throw new ArgumentException("Driver id must be greater than zero");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number is required");

            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
