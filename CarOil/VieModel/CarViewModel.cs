using CarOil.Shared;
using System.ComponentModel;

namespace CarOil.VieModel
{
    public class CarViewModel:INotifyPropertyChanged
    {
        private Guid _id = Guid.Empty;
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

        private string? _maker = string.Empty;
        public string? Maker
        {
            get { return _maker; }
            set
            {
                if (_maker != value)
                {
                    _maker = value;
                    OnPropertyChanged(nameof(Maker));
                }
            }
        }

        private string? _model = string.Empty;
        public string? Model
        {
            get { return _model; }
            set
            {
                if (_model != value)
                {
                    _model = value;
                    OnPropertyChanged(nameof(Model));
                }
            }
        }

        private string? _motor = string.Empty;
        public string? Motor
        {
            get { return _motor; }
            set
            {
                if (_motor != value)
                {
                    _motor = value;
                    OnPropertyChanged(nameof(Motor));
                }
            }
        }


        private string? _recommendedViscosity = string.Empty;
        public string? RecommendedViscosity
        {
            get { return _recommendedViscosity; }
            set
            {
                if (_recommendedViscosity != value)
                {
                    _recommendedViscosity = value;
                    OnPropertyChanged(nameof(RecommendedViscosity));
                }
            }
        }

        private ICollection<Car> _Cars = new List<Car>();
        public ICollection<Car> Cars
        {
            get
            {
                return _Cars;
            }
            set
            {
                _Cars = value;
                OnPropertyChanged(nameof(Cars));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Task Save()
        {
            return MainServices.CarServices.AddAsync(new Car()
            {
                ID = this.ID,
                Maker = this.Maker,
                Model = this.Model,
                Motor = this.Motor,
                RecommandedVescosity = this.RecommendedViscosity
            }.IsNullMaker().
            IsNullModel().
            IsNullMotor().
            IsDuplicate(Cars));
        }

        public Task Update()
        {
            return MainServices.CarServices.UpdateAsync(new Car()
            {
                ID = this.ID,
                Maker = this.Maker,
                Model = this.Model,
                Motor = this.Motor,
                RecommandedVescosity = this.RecommendedViscosity
            }.IsNullMaker().
            IsNullModel().
            IsNullMotor().
            IsDuplicate(Cars));
        }

        public void Delete()
        {
            MainServices.CarServices.DeleteAsync(new Car()
            {
                ID = this.ID,
                Maker = this.Maker,
                Model = this.Model,
                Motor = this.Motor,
                RecommandedVescosity = this.RecommendedViscosity
            });
        }

        public void LoadCar(Object Car)
        {
            if (Car is not null)
            {
                var _car = (Car)Car;
                ID = _car.ID;
                Maker = _car.Maker;
                Model = _car.Model;
                Motor = _car.Motor;
                RecommendedViscosity = _car.RecommandedVescosity;
            }
        }

        public CarViewModel()
        {
            LoadRefreshSource();
        }

        public void Clear()
        {
            ID = Guid.Empty;
            Maker = string.Empty;
            Model = string.Empty;
            Motor = string.Empty;
            RecommendedViscosity = string.Empty;
        }

        public void LoadRefreshSource()
        {
            Cars = MainServices.CarServices.GetAll();
        }

        public async void UpdateCustomers()
        {
            MainServices.CarServices.UpdateCustomers(MainServices.CustomerServices.GetAll(), new Car()
            {
                ID = this.ID,
                Maker = this.Maker,
                Model = this.Model,
                Motor = this.Motor,
                RecommandedVescosity = this.RecommendedViscosity,
            });
            await MainServices.CustomerServices.UpdateAllAsync();
        }
    }
}
