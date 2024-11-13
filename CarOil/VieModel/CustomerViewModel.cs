using CarOil;
using CarOil.Shared;
using System.ComponentModel;

public class CustomerViewModel : INotifyPropertyChanged
{
    private Guid _id;
    private string? _name;
    private string? _pnumber;
    private string? _barCode;
    private Car? _car;
    private Oil? _oil;
    private List<CarDetail>? _carDetails = new List<CarDetail>();
    private DateTime _registerDate;
    private double _currentdistance;
    private double _changein;
    private bool _filterreplace;
    private string? _notices;
    private string? _vin;

    public Guid ID
    {
        get { return _id; }
        set
        {
            if (_id != value)
            {
                _id = value;
                OnPropertyChanged(nameof(ID));
            }
        }
    }

    public string? Name
    {
        get { return _name; }
        set
        {
            if (_name != value)
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public string? Pnumber
    {
        get { return _pnumber; }
        set
        {
            if (_pnumber != value)
            {
                _pnumber = value;
                OnPropertyChanged(nameof(Pnumber));
            }
        }
    }

    public string? BarCode
    {
        get { return _barCode; }
        set
        {
            if (_barCode != value)
            {
                _barCode = value;
                OnPropertyChanged(nameof(BarCode));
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
                CalculateNextChangeDistance();
                OnPropertyChanged(nameof(Oil));
            }
        }
    }

    public List<CarDetail>? CarDetails
    {
        get { return _carDetails; }
        set
        {
            _carDetails = value;
            OnPropertyChanged(nameof(CarDetails));
        }
    }

    public DateTime RegisterDate
    {
        get { return _registerDate; }
        set
        {
            if (_registerDate != value)
            {
                _registerDate = value;
                OnPropertyChanged(nameof(RegisterDate));
            }
        }
    }

    private ICollection<Customer> _Customers = new List<Customer>();
    public ICollection<Customer> Customers
    {
        get
        {
            return _Customers;
        }
        set
        {
            _Customers = value;
            OnPropertyChanged(nameof(Customers));
        }
    }

    private ICollection<Guidness> _Guidnesses = new List<Guidness>();
    public ICollection<Guidness> Guidnesses
    {
        get
        {
            return _Guidnesses;
        }
        set
        {
            _Guidnesses = value;
            OnPropertyChanged(nameof(Guidnesses));
        }
    }

    public double CurrentDistance
    {
        get
        {
            return _currentdistance;
        }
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

    public double NextChange
    {
        get
        {
            return _changein;
        }
        set
        {
            if (_changein != value)
            {
                _changein = value;
                OnPropertyChanged(nameof(NextChange));
            }
        }
    }

    public bool FilterReplace
    {
        get
        {
            return _filterreplace;
        }
        set
        {
            if (_filterreplace != value)
            {
                _filterreplace = value;
                OnPropertyChanged(nameof(FilterReplace));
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

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public Task Save()
    {
        return MainServices.CustomerServices.AddAsync(new CarOil.Shared.Customer()
        {
            Name = this.Name,
            Pnumber = this.Pnumber,
            BarCode = this.BarCode,
            RegisterDate = this.RegisterDate,
            CarDetails = new List<CarDetail>() { new CarDetail(car: Car, oil: Oil, vin: VIN).IsNullCar()
                                                                                            .IsNullOil()
                                                                                            .IsNullVIN()
                                                                                            .GetID() }
        }.
        IsNullName().
        IsNullPhoneNumber().
        HasCarDetail().
        IsNullBarcode().
        IsDuplicate(Customers).
        GenerateID(ref this._id));
    }

    public void LoadRefreshSource()
    {
        Customers = MainServices.CustomerServices.GetAll();
    }

    public Task Update()
    {
        return MainServices.CustomerServices.UpdateAsync(new CarOil.Shared.Customer()
        {
            ID = this.ID,
            Name = this.Name,
            Pnumber = this.Pnumber,
            BarCode = this.BarCode,
            CarDetails = this.CarDetails,
            RegisterDate = this.RegisterDate
        }.
        IsNullName().
        IsNullPhoneNumber().
        HasCarDetail().
        IsNullBarcode().
        IsDuplicate(Customers));
    }

    public void LoadCustomer(object Customer)
    {
        if (Customer is not null)
        {
            var _customer = (Customer)Customer;
            ID = _customer.ID;
            Name = _customer.Name;
            Pnumber = _customer.Pnumber;
            BarCode = _customer.BarCode;
            CarDetails = _customer.CarDetails;
            RegisterDate = _customer.RegisterDate;
        }
    }

    public CustomerViewModel()
    {
        LoadCustomers();
    }

    public async void LoadCustomers()
    {
        if (MainServices.CustomerServices is not null)
        {
            Customers = await MainServices.CustomerServices.GetAllAsync();
        }
    }

    public void Clear()
    {
        ID = Guid.Empty;
        Name = string.Empty;
        Pnumber = string.Empty;
        BarCode = string.Empty;
        CarDetails = new List<CarDetail>();
        CurrentDistance = 0;
        NextChange = 0;
    }

    public void CustomerGuidness(object Customer)
    {
        if (MainServices.GuidnessServices is not null)
        {
            Guidnesses = MainServices.GuidnessServices.CustomerGuidness(((Customer)Customer).ID);
        }
    }

    public void GenerateBarCode()
    {
        string _rndBarcode = MainServices.RandomBarCode();
        this.BarCode = _rndBarcode + MainServices.CalculateEAN13CheckDigit(_rndBarcode ?? "");
    }

    public Task CreateGuidness()
    {
        if (CurrentDistance > 0 && NextChange > 0)
        {
            if (MainServices.GuidnessServices is not null)
            {
                return MainServices.GuidnessServices.AddAsync(new Guidness()
                {
                    Customer = new Customer()
                    {
                        ID = this.ID,
                        Name = this.Name,
                        Pnumber = this.Pnumber,
                        BarCode = this.BarCode,
                        CarDetails = new List<CarDetail>() { new CarDetail(car: Car, oil: Oil, vin: VIN).IsNullCar()
                                                                                                        .IsNullOil()
                                                                                                        .IsNullVIN()
                                                                                                        .GetID() },
                        RegisterDate = this.RegisterDate
                    },
                    Notices = Notices,
                    Car = Car,
                    Oil = Oil,
                    CurrentDistance = this.CurrentDistance,
                    NextChange = this.NextChange,
                    FilterReplace = this.FilterReplace,                   
                    BarCode = ReturnGeneratingBarCode()
                });
            }
        }
        return Task.CompletedTask;
    }

    private void CalculateNextChangeDistance() => NextChange = CurrentDistance + (Oil != null ? (Oil?.Change ?? 0) : 0);

    private string ReturnGeneratingBarCode()
    {
        string _rndBarcode = MainServices.RandomBarCode();
        return _rndBarcode + MainServices.CalculateEAN13CheckDigit(_rndBarcode ?? "");
    }

}
  