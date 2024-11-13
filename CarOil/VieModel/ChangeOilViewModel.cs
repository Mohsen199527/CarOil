using CarOil.Shared;
using System.ComponentModel;

namespace CarOil.VieModel
{
    internal class ChangeOilViewModel : INotifyPropertyChanged
    {

        private double _currentdistance = 0;
        private double _nextchange = 0;
        private Customer? _customer;
        private string? _pnumber = string.Empty;
        private DateTime? _registerdate;
        private bool _filterreplace;
        private Oil? _oil;
        private Car? _car;
        private Guid _id;
        private string? _notices;
        private string? _vin;

        public Guid ID
        {
            get
            {
                return _id;
            }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public Customer? Customer
        {
            get { return _customer; }
            set
            {
                if (_customer != value)
                {
                    _customer = value;
                    CalculateNextChangeDistance();
                    OnPropertyChanged(nameof(Customer));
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
                    CalculateNextChangeDistance();
                    OnPropertyChanged(nameof(Oil));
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
                    Oil = CarDetails.FirstOrDefault(n => n.Car?.ID == _car?.ID)?.Oil ?? new();
                    OnPropertyChanged(nameof(Car));
                }
            }
        }

        public bool FilterReplace
        {
            get { return _filterreplace; }
            set
            {
                if (_filterreplace != value)
                {
                    _filterreplace = value;
                    OnPropertyChanged(nameof(FilterReplace));
                }
            }
        }

        public double NextChange
        {
            get { return _nextchange; }
            set
            {
                if (_nextchange != value)
                {
                    _nextchange = value;
                    OnPropertyChanged(nameof(_nextchange));
                }
            }
        }

        public double CurrentDistance
        {
            get { return _currentdistance; }
            set
            {
                if (_currentdistance != value)
                {
                    _currentdistance = value;
                    CalculateNextChangeDistance();
                    OnPropertyChanged(nameof(CurrentDistance));
                }
            }
        }

        public string? Notices
        {
            get
            {
                return _notices;
            }
            set
            {
                if (_notices != value)
                {
                    _notices = value;
                    OnPropertyChanged(nameof(Notices));
                }
            }
        }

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

        public string? CustomerName { get => Customer!.Name; }
        public string? PhoneNumber { get => Customer!.Pnumber; }
        public string? CarName { get => Car!.FullName; }
        public string? BarCode { get => Customer!.BarCode; }
        public IEnumerable<CarDetail> CarDetails { get => Customer?.CarDetails ?? new List<CarDetail>(); }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Task Save()
        {
            return MainServices.GuidnessServices.AddAsync(new CarOil.Shared.Guidness()
            {
                Customer = this.Customer ?? new Customer(),
                Car = this.Car,
                Oil = this.Oil,
                CurrentDistance = this.CurrentDistance,
                NextChange = this.NextChange,
                FilterReplace = this.FilterReplace,
                Notices = this.Notices,
                BarCode = GenerateBarCode(),
            }.
            IsNullCustomer().
            IsNullCar().
            IsNullOil() );
        }

        public Task Update()
        {
            return MainServices.GuidnessServices.UpdateAsync(new CarOil.Shared.Guidness()
            {
                ID = ID,
                Customer = this.Customer ?? new Customer(),
                Car = Car,
                Oil = Oil,
                CurrentDistance = this.CurrentDistance,
                NextChange = this.NextChange,
                FilterReplace = this.FilterReplace,
                Notices = this.Notices,
                BarCode = GenerateBarCode(),
            }.
            IsNullCustomer().
            IsNullCar().
            IsNullOil());
        }

        private void CalculateNextChangeDistance() => NextChange = CurrentDistance + (Oil != null ? Oil.Change : 0);

        public void LoadCustomer(Object customer)
        {
            var _customer = (Customer)customer;
            Customer = _customer ?? new Customer();
        }
        public void LoadGuidness(Object guidness)
        {
            var _guidness = (Guidness)guidness;
            ID = _guidness.ID;
            Customer = _guidness.Customer ?? new Customer();
            Oil = _guidness.Oil ?? new Oil();
            Car = _guidness.Car ?? new Car();
            CurrentDistance = _guidness.CurrentDistance;
            NextChange = _guidness.NextChange;
            FilterReplace = _guidness.FilterReplace;
        }

        public void Clear()
        {
            Oil = new Oil();
            Car = new Car();
            CurrentDistance = 0;
            VIN = string.Empty;
            NextChange = 0;
            FilterReplace = false;
        }

        public string GenerateBarCode()
        {
            string _rndBarcode = MainServices.RandomBarCode();
            return _rndBarcode + MainServices.CalculateEAN13CheckDigit(_rndBarcode ?? "");
        }

        public async void UpdateOil(Oil oil)
        {
            var _oil = Customer?.CarDetails?.FirstOrDefault(n=> n.Oil?.ID ==  oil.ID)?.Oil;
            if (_oil is not null)
            {
                _oil = oil;
                await MainServices.CustomerServices?.UpdateAsync(Customer);
            }
        }

         

    }
}
