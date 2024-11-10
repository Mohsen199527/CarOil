using CarOil.Shared;
using System.ComponentModel;
namespace CarOil.VieModel
{
    public class OilViewModel : INotifyPropertyChanged 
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

        private string? _BarCode = string.Empty;
        public string? BarCode
        {
            get { return _BarCode; }
            set
            {
                if (_BarCode != value)
                {
                    _BarCode = value;
                    OnPropertyChanged(nameof(BarCode));
                }
            }
        }

        private string? _velocity = string.Empty;
        public string? Velocity
        {
            get { return _velocity; }
            set
            {
                if (_velocity != value)
                {
                    _velocity = value;
                    OnPropertyChanged(nameof(Velocity));
                }
            }
        }

        private double _change;
        public double Change
        {
            get { return _change; }
            set
            {
                if (_change != value)
                {
                    _change = value;
                    OnPropertyChanged(nameof(Change));
                }
            }
        }

        private ICollection<Oil> _oils = new List<Oil>();
        public ICollection<Oil> Oils
        {
            get
            {
                return _oils;
            }
            set
            {
                _oils = value;
                OnPropertyChanged(nameof(Oils));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Task Save()
        {
           return MainServices.OilServices.AddAsync(new Oil()
            {
                ID = this.ID,
                Maker = this.Maker,
                Velocity = this.Velocity,
                Change = this.Change,
                BarCode = this.BarCode,
            }.IsNullMaker().
            IsNullVelocity().
            IsDuplicate(Oils));
        }

        public Task Update()
        {
            return MainServices.OilServices.UpdateAsync(new Oil()
            {
                ID = this.ID,
                Maker = this.Maker,
                Velocity = this.Velocity,
                Change = this.Change,
                BarCode = this.BarCode,
            }.IsNullMaker().
            IsNullVelocity().
            IsDuplicate(Oils));
        }

        public void LoadOil(Object oil)
        {
            if(oil is not null)
            {
                var _oil = (Oil)oil;
                ID = _oil.ID;
                Maker = _oil.Maker;
                Velocity = _oil.Velocity;
                Change = _oil.Change;
                BarCode = _oil.BarCode;
            }
        }

        public OilViewModel()
        {
            Oils = MainServices.OilServices.GetAll().ToList();
        }

        public void Clear()
        {
            ID = Guid.Empty;
            Maker = string.Empty;
            Velocity = string.Empty;
            Change = 0;
            BarCode = string.Empty;
        }

        public void LoadRefreshSource()
        {
            Oils = MainServices.OilServices.GetAll();
        }

        public async void UpdateCustomers()
        {
            MainServices.OilServices.UpdateCustomers(MainServices.CustomerServices.GetAll(),new Oil()
            {
                ID = this.ID,
                Maker = this.Maker,
                Velocity = this.Velocity,
                Change = this.Change,
                BarCode = this.BarCode,
            });
            await MainServices.CustomerServices.UpdateAllAsync();
        }


    }

}
