using CarOil.Infra.JsonServices;
using CarOil.Logic;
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
        private Guid _id;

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

        public string? CustomerName { get => Customer!.Name; }
        public string? PhoneNumber { get => Customer!.Pnumber; }
        public string? CarName { get => Customer!.Car!.FullName; }
        public string? BarCode { get => Customer!.BarCode; }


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
                CurrentDistance = this.CurrentDistance,
                NextChange = this.NextChange,
                FilterReplace = this.FilterReplace,
                BarCode = GenerateBarCode(),
            }.IsNullCustomer() );
        }

        public Task Update()
        {
            return MainServices.GuidnessServices.UpdateAsync(new CarOil.Shared.Guidness()
            {
                ID = ID,
                Customer = this.Customer ?? new Customer(),
                CurrentDistance = this.CurrentDistance,
                NextChange = this.NextChange,
                FilterReplace = this.FilterReplace,
                BarCode = GenerateBarCode(),
            }.IsNullCustomer());
        }

        private void CalculateNextChangeDistance()
        {
            NextChange = CurrentDistance + (Customer!.Oil != null ? Customer.Oil.Change : 0);
        }

        public void LoadCustomer(Object customer)
        {
            var _customer = (Customer)customer;
            Customer = _customer ?? new Customer();
            Oil = _customer!.Oil ?? new Oil();
            CurrentDistance = 0;
            NextChange = 0;
            FilterReplace = false;
        }
        public void LoadGuidness(Object guidness)
        {
            var _guidness = (Guidness)guidness;
            ID = _guidness.ID;
            Customer = _guidness.Customer ?? new Customer();
            Oil = _guidness.Customer!.Oil ?? new Oil();
            CurrentDistance = _guidness.CurrentDistance;
            NextChange = _guidness.NextChange;
            FilterReplace = _guidness.FilterReplace;
        }

        public void Clear()
        {
            CurrentDistance = 0;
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
            if (Customer?.Oil?.GetHashCode() != oil?.GetHashCode() && oil != null)
            {
                Customer!.Oil = oil;
                await MainServices.CustomerServices.UpdateAsync(Customer);
            }
        }

    }
}
