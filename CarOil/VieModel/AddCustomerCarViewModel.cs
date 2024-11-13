using CarOil.Shared;
using System.ComponentModel;

namespace CarOil.VieModel
{
    public class AddCustomerCarViewModel : INotifyPropertyChanged
    {
        private string? _vin;
        private Car? _car;
        private Oil? _oil;

        private Guid _customerID;
        public string? VIN
        {
            get
            {
                return _vin;
            }
            set
            {
                if (_vin != value)
                {
                    _vin = value;
                    OnPropertyChanged(nameof(VIN));
                }
            }
        }

        public Car? Car
        {
            get { return _car; }
            set
            {
                if (_car != value)
                {
                    _car = value;
                    OnPropertyChanged(nameof(Car));
                }
            }
        }

        public Oil? Oil
        {
            get { return _oil; }
            set
            {
                if (_oil != value)
                {
                    _oil = value;
                    OnPropertyChanged(nameof(Oil));
                }
            }
        }

        public void LoadCustomerID(Guid customerID) => _customerID = customerID;

        public async Task AddCarToCustomer()
        {
            if (MainServices.CustomerServices is not null && MainServices.CustomerViewModel is not null)
            {
                var _car = new CarDetail(car: Car,
                    oil: Oil,
                    vin: VIN)
                    .IsNullCar()
                    .IsNullOil()
                    .IsNullVIN()
                    .IsVINDuplicate(MainServices.CustomerViewModel.Customers)
                    .GetID();
                await MainServices.CustomerServices.AddCarAsync(_customerID,_car);              
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
