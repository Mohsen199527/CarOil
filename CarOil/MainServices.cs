using CarOil.Infra.JsonServices;
using CarOil.Logic;
using CarOil.Shared;
using CarOil.VieModel;

namespace CarOil
{
    public class MainServices
    {

        public static string CustomerFilePath { get; set; } = $"{Properties.Settings.Default.Path}\\Customers.json";
        public static string CarFilePath { get; set; } = $"{Properties.Settings.Default.Path}\\Cars.json";
        public static string OilFilePath { get; set; } = $"{Properties.Settings.Default.Path}\\Oils.json";
        public static string GuidnessFilePath { get; set; } = $"{Properties.Settings.Default.Path}\\Guidness.json";

        public static CarService? CarServices;
        public static GuidnessService? GuidnessServices;
        public static OilService? OilServices;
        public static CustomerService? CustomerServices;
        
        public static CarViewModel? CarViewModel { get; set; } 
        public static CustomerViewModel? CustomerViewModel { get; set; }
        public static OilViewModel? OilViewModel { get; set; }     
        public static GuidnessViewModel? GuidnessViewModel { get; set; } 
        public static SettingsViewModel? SettingsViewModel { get; set; }

        public static Customer? Customer { get; set; }

        //public static Dictionary<int, Action> Actions { get; set; } = new Dictionary<int, Action>();
        public static Form? MainForm { get; set; }

        public static string RandomBarCode()
        {
            return new Random().Next(10000, 1000000).ToString().PadLeft(6) + new Random().Next(100000, 1000000).ToString().PadLeft(6);
        }

        public static char CalculateEAN13CheckDigit(string data)
        {
            if (data.Length == 12)
            {
                int sum = 0;
                for (int i = 0; i < data.Length; i++)
                {
                    int digit = 0;
                    int.TryParse(data[i].ToString(), out digit);
                    sum += i % 2 == 0 ? digit : digit * 3;
                }
                int checkDigit = (10 - (sum % 10)) % 10;

                return (char)('0' + checkDigit);
            }
            return new char();
        }


        public static void InitPath()
        {
            if (string.IsNullOrWhiteSpace(Properties.Settings.Default.Path))
            {
                Properties.Settings.Default.Path = AppDomain.CurrentDomain.BaseDirectory.Substring(0, AppDomain.CurrentDomain.BaseDirectory.Length-1);
                Properties.Settings.Default.Save();
            }
        }

        public static void InitViewModels()
        {
            CarViewModel = new CarViewModel();
            GuidnessViewModel = new GuidnessViewModel();
            OilViewModel = new OilViewModel();
            CustomerViewModel = new CustomerViewModel();
        }

        public static void InitServices()
        {
            CarServices = new CarService(new CarServices(CarFilePath));
            GuidnessServices = new GuidnessService(new GuidnessServices(GuidnessFilePath));
            OilServices = new OilService(new OilServices(OilFilePath));
            CustomerServices = new CustomerService(new CustomerServices(CustomerFilePath));
        }

        public static void InitModels()
        {
            Customer = new();
        }



        public enum ActionName
        {
            LookupCar_Customer = 1,
            LookupCustomer_Guidness = 2,
        }

    }
}
