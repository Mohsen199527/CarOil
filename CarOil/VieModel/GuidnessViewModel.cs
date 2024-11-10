using CarOil.Infra.JsonServices;
using CarOil.Logic;
using CarOil.Shared;
using DevExpress.XtraRichEdit.Layout;
using System.ComponentModel;

namespace CarOil.VieModel
{
    public class GuidnessViewModel : INotifyPropertyChanged
    {

        private ICollection<Guidness> _Guidnesss = new List<Guidness>();
        public ICollection<Guidness> Guidnesss
        {
            get
            {
                return _Guidnesss;
            }
            set
            {
                _Guidnesss = value;
                OnPropertyChanged(nameof(Guidnesss));
            }
        }

        private Customer _Customer = new Customer();
        public Customer Customer 
        { get
            {
                return _Customer;
            }
            set 
            {
                if (value != _Customer)
                {
                    _Customer = value;
                    OnPropertyChanged(nameof(Customer));
                }
            } 
        }

        private Guid _ID = Guid.Empty;
        public Guid ID
        {
            get
            {
                return _ID;
            }
            set
            {
                if (value != _ID)
                {
                    _ID = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        private Oil _Oil = new Oil();
        public Oil Oil
        {
            get
            {
                return _Oil;
            }
            set
            {
                if (value != _Oil)
                {
                    _Oil = value;
                    CalculateNextChangeDistance();
                    OnPropertyChanged(nameof(Oil));
                }
            }
        }

        private double _CurrentDistance = 0;
        public double CurrentDistance
        {
            get
            {
                return _CurrentDistance;
            }
            set
            {
                if (value != _CurrentDistance)
                {
                    _CurrentDistance = value;
                    CalculateNextChangeDistance();
                    OnPropertyChanged(nameof(CurrentDistance));
                }
            }
        }

        private double _NextChange = 0;
        public double NextChange
        {
            get
            {
                return _NextChange;
            }
            set
            {
                if (value != _NextChange)
                {
                    _NextChange = value;
                    OnPropertyChanged(nameof(NextChange));
                }
            }
        }

        private bool _FilterReplace = false;
        public bool FilterReplace
        {
            get
            {
                return _FilterReplace;
            }
            set
            {
                if (value != _FilterReplace)
                {
                    _FilterReplace = value;
                    OnPropertyChanged(nameof(FilterReplace));
                }
            }
        }

        private string _Notation = string.Empty;
        public string Notation
        {
            get
            {
                return _Notation;
            }
            set
            {
                if (value != _Notation)
                {
                    _Notation = value;
                    OnPropertyChanged(nameof(Notation));
                }
            }
        }

        private string _BarCode = string.Empty;
        public string BarCode
        {
            get
            {
                return _BarCode;
            }
            set
            {
                if (value != _BarCode)
                {
                    _BarCode = value;
                    OnPropertyChanged(nameof(Notation));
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
            return MainServices.GuidnessServices.AddAsync(new CarOil.Shared.Guidness()
            {
                ID = this.ID,
                Customer = this.Customer??new Customer(),
                Oil = this.Oil??new Oil(),
                CurrentDistance = this.CurrentDistance,
                NextChange = this.NextChange,
                FilterReplace = this.FilterReplace,
                Notation = this.Notation,
                BarCode = GenerateBarCode()
            }.IsNullCustomer().
            IsNullOil());
        }

        public void LoadRefreshSource()
        {
            Guidnesss = MainServices.GuidnessServices.GetAll();
        }

        private void CalculateNextChangeDistance()
        {
            NextChange = CurrentDistance + (Oil != null ? Oil.Change : 0);
        }
        public Task Update()
        {
            return MainServices.GuidnessServices.UpdateAsync(new CarOil.Shared.Guidness()
            {
                ID = this.ID,
                Customer = this.Customer??new Customer(),
                Oil = this.Oil??new Oil(),
                CurrentDistance = this.CurrentDistance,
                NextChange = this.NextChange,
                FilterReplace = this.FilterReplace,
                Notation = this.Notation,
                BarCode = this.BarCode
            }.IsNullCustomer().
            IsNullOil());
        }

        public void LoadGuidness(Object Guidness)
        {
            if(Guidness is not null)
            {
                var _Guidness = (Guidness)Guidness;
                ID = _Guidness.ID;
                Customer = _Guidness.Customer??new Customer();
                Oil = _Guidness.Oil ?? new Oil();
                CurrentDistance = _Guidness.CurrentDistance;
                NextChange = _Guidness.NextChange;
                FilterReplace = _Guidness.FilterReplace;
                Notation = _Guidness.Notation??"";
                BarCode = _Guidness.BarCode??"";
            }
        }

        public void Clear()
        {
            ID = Guid.Empty;
            Customer =  new Customer();
            Oil = new Oil();
            CurrentDistance = 0;
            NextChange = 0;
            FilterReplace = false;
            Notation = "";
        }

        public string GenerateBarCode()
        {
            string _rndBarcode = MainServices.RandomBarCode();
            return _rndBarcode + MainServices.CalculateEAN13CheckDigit(_rndBarcode ?? "");
        }
        public GuidnessViewModel()
        {
            LoadGuidnesss();
        }

        public async void LoadGuidnesss()
        {
            this.Guidnesss = await MainServices.GuidnessServices.GetAllAsync();
        }

    }
}
