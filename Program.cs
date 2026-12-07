namespace RouteAssignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            #region Q1
            //A)

            //A class copies the reference, supports inheritence, it's data is stored in the heap and used for large applications

            //A struct copies the value, doesn't support inheritence, data stored in stack and used for simple small data
            #endregion

            #region b)
            //Class can be utilized in creating large components and thanks to the inheritence it supports, 
            //a lot of methods can reused in other classes without needing to rewrite the code
            #endregion

            #region Question 2
            //    public class Shipment
            //{
            //    public string TrackingCode { get; set; }
            //}
            //public class ExpressShipment: Shipment
            //{
            //    public decimal ExtraFee { get; set;}
            //}

            // the parent class is (Shipment)
            //the child class is (ExpressShipment)
            //Shipment is inherited by (ExpressShipment)
            //inheritance is better because it allows for a code to be reused in child classes rather than copying it
            #endregion
            #endregion

            #region Part 2
            // 1 + 2: create the delivery center and read its name
            Console.Write("Enter your Delivery Center Name: ");
            string CenterName = Console.ReadLine() ?? "";
            DeliveryCenter d1 = new DeliveryCenter(CenterName);

            // 3 + 6: StandardShipment
            {
                Console.WriteLine("\nEnter Standard Shipment Information");
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine()!);
                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);
                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);
                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

                StandardShipment StandardShipment = new StandardShipment(trackingCode, description, weight,
                    deliveryFee, address);
                // 7: add to the center
                bool added = d1.AddShipment(StandardShipment);
                Console.WriteLine(added ? "Shipment Added Successfully." : "DeliveryCenter is Full");
            }

            // 4 + 6: ExpressShipment
            {
                Console.WriteLine("\nEnter Express Shipment Information");
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine()!);
                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);
                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);
                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Console.Write("Extra Fee: ");
                decimal ExtraFee = decimal.Parse(Console.ReadLine()!);

                ExpressShipment ExpressShipment = new ExpressShipment(trackingCode, description, weight,
                    deliveryFee, address, ExtraFee);
                bool added = d1.AddShipment(ExpressShipment);
                Console.WriteLine(added ? "Shipment Added Successfully." : "DeliveryCenter is Full");
            }

            // 5 + 6: InternationalShipment
            {
                Console.WriteLine("\nEnter International Shipment Information");
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine()!);
                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);
                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);
                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Console.Write("Destination Country: ");
                string Country = Console.ReadLine() ?? "";
                Console.Write("Customs Fee: ");
                decimal CustomsFee = decimal.Parse(Console.ReadLine()!);

                InternationalShipment internationalShipment = new InternationalShipment(trackingCode, description, weight,
                    deliveryFee, address, CustomsFee, Country);
                bool added = d1.AddShipment(internationalShipment);
                Console.WriteLine(added ? "Shipment Added Successfully." : "DeliveryCenter is Full");
            }

            // 8: print all shipments
            Console.WriteLine($"\n===== Shipments in {d1.CenterName} =====");
            d1.PrintAllShipments();

            // 9: search using the tracking code indexer
            Console.WriteLine("\n===== Search =====");
            Console.Write("Enter a tracking code to search for: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment found = d1[searchCode];
            if (found != null)
                Console.WriteLine(found.PrintShipment());
            else
                Console.WriteLine("Shipment not found.");

            // 10: remove one shipment using its tracking code
            Console.WriteLine("\n===== Remove =====");
            Console.Write("Enter a tracking code to remove: ");
            string removeCode = Console.ReadLine() ?? "";
            if (d1.RemoveShipment(removeCode))
                Console.WriteLine("Shipment removed.");
            else
                Console.WriteLine("Shipment not found, nothing removed.");

            // 11: print the remaining shipments
            Console.WriteLine($"\n===== Remaining shipments in {d1.CenterName} =====");
            d1.PrintAllShipments();
            #endregion
        }

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;
            public DeliveryAddress(string City, string Street, int BuildingNumber)
            {
                this.City = City;
                this.Street = Street;
                this.BuildingNumber = BuildingNumber;
            }
            public string GetFullAddress()
            {
                return $"{City},{Street},{BuildingNumber}";
            }
        }
        public class Shipment
        {
            // valid defaults, so an invalid constructor argument keeps a valid value
            private string TrackingCode = "UNKNOWN";
            private string Description = "Unknown";
            protected decimal Weight = 1;
            protected decimal DeliveryFee = 50;
            DeliveryAddress Destination;

            public string trackingCode
            {
                get
                {
                    return TrackingCode;
                }
                init
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        TrackingCode = value;
                    }
                }
            }
            public string description
            {
                get
                {
                    return Description;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        Description = value;
                }
            }
            public decimal weight
            {
                get
                {
                    return Weight;
                }
                set
                {
                    if (value > 0)
                    {
                        Weight = value;
                    }
                }
            }
            public decimal deliveryFee
            {
                get
                {
                    return DeliveryFee;
                }
                private set
                {
                    if (value > 0)
                    {
                        DeliveryFee = value;
                    }
                }
            }
            public DeliveryAddress destination
            {
                get
                {
                    return Destination;
                }
                set
                {
                    Destination = value;
                }
            }
            // property (as the assignment requires) and virtual so children can override it
            public virtual decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5);
                }
            }
            public Shipment(string TrackingCode)
            {
                this.trackingCode = TrackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;
                Destination = new DeliveryAddress("Cairo", "Taha Hussein", 3);
            }
            public Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
            {
                // go through the properties so the validation rules apply
                this.trackingCode = TrackingCode;
                this.description = Description;
                this.weight = Weight;
                this.deliveryFee = DeliveryFee;
                this.Destination = Destination;
            }
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }
            public virtual string PrintShipment()
            {
                return $"Tracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight}KG\n" +
                $"Delivery Fee: {DeliveryFee}\nDestination: {Destination.GetFullAddress()}\nEstimatedCost: {EstimatedCost}\n";
            }
        }
        public class StandardShipment : Shipment
        {
            public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {

            }
        }
        public class ExpressShipment : Shipment
        {
            private decimal ExtraFee;
            public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
                this.extraFee = ExtraFee;
            }
            public decimal extraFee
            {
                get
                {
                    return ExtraFee;
                }
                set
                {
                    if (value >= 0)
                    {
                        ExtraFee = value;
                    }
                }
            }
            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + Weight * 5 + ExtraFee;
                }
            }
            public override string PrintShipment()
            {
                return base.PrintShipment() + $"Extra Fee: {ExtraFee}\n";
            }
        }
        public class InternationalShipment : Shipment
        {
            private string DestinationCountry = "Unknown";
            private decimal CustomsFee;

            public string destinationCountry
            {
                get
                {
                    return DestinationCountry;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        DestinationCountry = value;
                    }
                }
            }
            public decimal customsFee
            {
                get
                {
                    return CustomsFee;
                }
                set
                {
                    if (value >= 0)
                    {
                        CustomsFee = value;
                    }
                }
            }
            public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
                decimal CustomsFee, string DestinationCountry) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
                this.destinationCountry = DestinationCountry;
                this.customsFee = CustomsFee;
            }
            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + Weight * 5 + CustomsFee;
                }
            }
            public override string PrintShipment()
            {
                return base.PrintShipment() + $"Destination Country: {DestinationCountry}\nCustoms Fee: {CustomsFee}\n";
            }
        }
        public class DeliveryCenter
        {
            public int size = 20;
            public string CenterName;
            private Shipment[] shipments;

            public DeliveryCenter(string CenterName)
            {
                this.CenterName = CenterName;
                shipments = new Shipment[size];
            }
            public Shipment this[int index]
            {
                get
                {
                    if (shipments != null && index < shipments.Length && index >= 0)
                    {
                        return shipments[index];
                    }
                    else
                    {
                        return default;
                    }
                }
                set
                {
                    if (shipments != null && index < shipments.Length && index >= 0)
                    {
                        shipments[index] = value;
                    }
                }
            }
            public Shipment this[string TrackingCode]
            {
                get
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        // empty slots are null, so check before touching trackingCode
                        if (shipments[i] != null && TrackingCode == shipments[i].trackingCode)
                        {
                            return shipments[i];
                        }
                    }
                    return null;
                }
            }
            public bool AddShipment(Shipment shipment)
            {
                if (shipments == null)
                    return false;
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] == null)
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }
                return false;
            }
            public bool RemoveShipment(string TrackingCode)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].trackingCode == TrackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }
                return false;
            }
            public void PrintAllShipments()
            {
                bool any = false;
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null)
                    {
                        Console.WriteLine(shipments[i].PrintShipment());
                        any = true;
                    }
                }
                if (!any)
                    Console.WriteLine("(no shipments)");
            }
        }
    }
}