using CarOil.Infra.Validation;
using CarOil.Logic;
using CarOil.Shared;
using Microsoft.VisualBasic;
using System.Text.Json;
namespace CarOil.Infra.JsonServices
{
    public class CustomerServices : IRepositoryCustomer
    {
        private readonly string _path;
        private List<Customer> Customers { get; set; } = new List<Customer>();

        public CustomerServices(string Path)
        {
            _path = Path;
            if (!string.IsNullOrEmpty(_path))
            {
                if (!File.Exists(_path)) { File.WriteAllText(_path, "[\n]"); }
                LoadCustomersFromFile();
            }
        }

        private void LoadCustomersFromFile()
        {
                if (Validator.DoesJsonIsValidate(_path)) 
                {
                    var jsonString = File.ReadAllText(_path);
                    Customers = JsonSerializer.Deserialize<List<Customer>>(jsonString) ?? new List<Customer>();              
                }
        }

        public bool Add(Customer customer)
        {
            try
            {
                if (customer.ID == Guid.Empty)
                {
                    customer.ID = Guid.NewGuid();
                }
                customer.RegisterDate = DateTime.Now;
                var _jsonObj = JsonSerializer.Serialize<Customer>(customer, new JsonSerializerOptions { 
                    WriteIndented = true ,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                string _content = File.ReadAllText(_path);
                if (Validator.DoesJsonIsValidate(_path))
                {
                    if (Validator.DoesJsonFileHaveObjects(_path))
                    {
                        string _insertedContent = _content.Insert(_content.LastIndexOf("]"), $",\n{_jsonObj}");
                        File.WriteAllText(_path, $"{_insertedContent}");
                    }
                    else
                    {
                        string _insertedContent = _content.Insert(_content.LastIndexOf("]"), $"{_jsonObj}");
                        File.WriteAllText(_path, $"{_insertedContent}");
                    }
                    Customers.Add(customer);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task AddAsync(Customer customer)
        {
            if (customer.ID == Guid.Empty)
            {
                customer.ID = Guid.NewGuid();
            }
            customer.RegisterDate = DateAndTime.Now;
            var jsonObj = JsonSerializer.Serialize<Customer>(customer, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            string content = await File.ReadAllTextAsync(_path);
            if (Validator.DoesJsonIsValidate(_path))
            {
                if (Validator.DoesJsonFileHaveObjects(_path))
                {
                    string insertedContent = content.Insert(content.LastIndexOf("]"), $",\n{jsonObj}");
                    await File.WriteAllTextAsync(_path, $"{insertedContent}");
                }
                else
                {
                    string insertedContent = content.Insert(content.LastIndexOf("]"), $"{jsonObj}");
                    await File.WriteAllTextAsync(_path, $"{insertedContent}");
                }
                Customers.Add(customer);
            }
        }

        public bool Delete(Customer customer)
        {
            try
            {
                Customers.Remove(Customers.SingleOrDefault(n=> n.ID == customer.ID)!);
                var _JsonObjs = JsonSerializer.Serialize(Customers, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(_path, _JsonObjs);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task DeleteAsync(Customer customer)
        {
            Customers.Remove(Customers.SingleOrDefault(n => n.ID == customer.ID)!);
            var _JsonObjs = JsonSerializer.Serialize(Customers, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            await File.WriteAllTextAsync(_JsonObjs, _JsonObjs);
        }

        public ICollection<Customer> GetAll()
        {
            return Customers;
        }

        public async Task<ICollection<Customer>> GetAllAsync()
        {
            return await Task.Run<ICollection<Customer>>(() =>
            {
                return Customers;
            });
        }

        public Customer Get(Guid ID)
        {
            try
            {
                if (Customers.Any(n=> n.ID == ID))
                {
                    return Customers.SingleOrDefault(n => n.ID == ID)!;
                }
                return new Customer();
            }
            catch (Exception)
            {
                return new Customer();
            }
        }

        public async Task<Customer> GetAsync(Guid ID)
        {
            return await Task.Run(()=>{
                return Customers.SingleOrDefault(n => n.ID == ID) ?? new Customer();
            });   
        }

        public bool Update(Customer customer)
        {
            try
            {
                if (Customers.Any(n=>n.ID == customer.ID))
                {
                    Customer _cust = Customers.FirstOrDefault(n => n.ID == customer.ID)!;
                    _cust.Pnumber = customer.Pnumber;
                    _cust.Name = customer.Name;
                    _cust.BarCode = customer.BarCode;
                    _cust.CarDetails = customer.CarDetails;
                    var _JsonObjs = JsonSerializer.Serialize(Customers, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(_path, _JsonObjs);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task UpdateAsync(Customer customer)
        {
            await Task.Run(() => {
                if (Customers.Any(n => n.ID == customer.ID))
                {
                    Customer _cust = Customers.SingleOrDefault(n => n.ID == customer.ID)!;
                    _cust.Pnumber = customer.Pnumber;
                    _cust.Name = customer.Name;
                    _cust.BarCode = customer.BarCode;
                    _cust.CarDetails = customer.CarDetails;
                    var _JsonObjs = JsonSerializer.Serialize(Customers, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(_path, _JsonObjs);
                }
            });
        }

        public void UpdateAll()
        {
            string _jsonString = JsonSerializer.Serialize(Customers, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            File.WriteAllText(_path, _jsonString);
        }

        public async Task UpdateAllAsync()
        {
            await Task.Run(() =>
            {
                string _jsonString = JsonSerializer.Serialize(Customers, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(_path, _jsonString);
            });
        }

        public async Task AddCarAsync(Guid id, CarDetail carDetail)
        {
            await Task.Run(() =>
            {
                var _customer = Customers.FirstOrDefault(_ => _.ID == id);
                _customer?.CarDetails?.Add(carDetail);            
            });
        }

        public void AddCar(Guid id, CarDetail carDetail)
        {
            var _customer = Customers.FirstOrDefault(_ => _.ID == id);
            _customer?.CarDetails?.ToList().Add(carDetail);
        }
    }
}
