using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01.Structs
{
    internal struct DeliveryCenter
    {
        #region Fields

        private Shipment[] shipments;
        private int full;

        #endregion

        #region Constructors

        public DeliveryCenter()
        {
            shipments=new Shipment[10];
            full = 0;
        }

        #endregion

        #region indexers

        public Shipment this[int position]
        {
            get
            {
       
                    if (position >= 0 && position < shipments.Length) 
                        return shipments[position];
                    else
                        return default;
              
            }
            set
            {
                if (position >= 0 && position < shipments.Length)
                    shipments[position] = value;
            }
        } 

        public Shipment this[string trackingCode]
        {
            get
            {
                for(int i=0;i<shipments.Length;i++)
                        if (string.Equals(shipments[i].TrackingCode,trackingCode,StringComparison.OrdinalIgnoreCase))
                            return shipments[i];
                return default;
                
            }

        }

        #endregion

        #region Methods

            public bool AddShipment(Shipment shipment)
            {
                if (full < 10)
                {
                    shipments[full] = shipment;
                    full++;
                    return true;
                }
                return false;

            }

        #endregion
    }
}
