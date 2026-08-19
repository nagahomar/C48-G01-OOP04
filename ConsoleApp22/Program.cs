namespace ConsoleApp22;
{
    interface ITrackable
    {
        string GetTrackingStatus();
    }

    interface IInsurable
    {
        decimal CalculateInsurance();
    }

    abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private string destination;

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Tracking code cannot be empty.");

                trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Description cannot be empty.");

                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    throw new Exception("Weight must be greater than zero.");

                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value < 0)
                    throw new Exception("Delivery fee cannot be negative.");

                deliveryFee = value;
            }
        }

        public string Destination
        {
            get { return destination; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Destination cannot be empty.");

                destination = value;
            }
        }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();
    }

    class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public override decimal EstimatedCost
        {
            get
            {
                return (Weight * 10) + DeliveryFee;
            }
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Estimated Cost: " + EstimatedCost.ToString("0.00") + " EGP");
        }
    }

    class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; set; }

        public override decimal EstimatedCost
        {
            get
            {
                return (Weight * 10) + DeliveryFee + ExtraFee;
            }
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Extra Fee     : " + ExtraFee.ToString("0.00") + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost.ToString("0.00") + " EGP");
        }
    }

    class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry { get; set; }

        public override decimal EstimatedCost
        {
            get
            {
                return (Weight * 10) + DeliveryFee;
            }
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code        : " + TrackingCode);
            Console.WriteLine("Destination Country  : " + DestinationCountry);
            Console.WriteLine("Estimated Cost       : " + EstimatedCost.ToString("0.00") + " EGP");
        }
    }

    class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine("Insurance Cost: " + shipment.CalculateInsurance().ToString("0.00") + " EGP");
        }
    }

    class DeliveryCenter
    {
        private List<Shipment> shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine();
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            foreach (Shipment shipment in shipments)
            {
                ITrackable trackable = shipment;
                Console.WriteLine(trackable.GetTrackingStatus());
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            StandardShipment standard = new StandardShipment();

            standard.TrackingCode = "SH001";
            standard.Description = "Laptop";
            standard.Weight = 5;
            standard.DeliveryFee = 45;

            ExpressShipment express = new ExpressShipment();

            express.TrackingCode = "SH002";
            express.Description = "Mobile Phone";
            express.Weight = 5;
            express.DeliveryFee = 20;
            express.ExtraFee = 30;

            InternationalShipment international = new InternationalShipment();

            international.TrackingCode = "SH003";
            international.Description = "Computer Parts";
            international.Weight = 10;
            international.DeliveryFee = 160;
            international.DestinationCountry = "Germany";

            DeliveryCenter center = new DeliveryCenter();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            center.PrintAllShipments();

            center.PrintTrackingStatuses();

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            DeliveryReport report = new DeliveryReport();

            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable Array");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("IInsurable Array");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    "Insurance: " +
                    shipment.CalculateInsurance().ToString("0.00") +
                    " EGP");
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("==========================================");
        }
    }
}
