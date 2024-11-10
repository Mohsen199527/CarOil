using CarOil.Logic;
using CarOil.Shared;
using System.Text.Json;
using CarOil.Infra.Validation;
using System.Collections.ObjectModel;

namespace CarOil.Infra.JsonServices
{
    public class CarServices : IRepositoryCar
    {
        private readonly string _path;
        private List<Car> Cars { get; set; } = new List<Car>();

        public CarServices(string path)
        {
            _path = path;
            if (!string.IsNullOrEmpty(_path))
            {
                if (!File.Exists(_path)) { File.WriteAllText(_path,"[\n]"); }
                LoadCarsFromFile();
            }
        }

        private void LoadCarsFromFile()
        {
            if (Validator.DoesJsonIsValidate(_path))
            {
                var jsonString = File.ReadAllText(_path);
                Cars = JsonSerializer.Deserialize<List<Car>>(jsonString) ?? new List<Car>();
            }
        }

        public bool Add(Car car)
        {
            try
            {
                car.ID = Guid.NewGuid();
                var jsonObj = JsonSerializer.Serialize<Car>(car, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                string content = File.ReadAllText(_path);
                if (Validator.DoesJsonIsValidate(_path))
                {
                    if (Validator.DoesJsonFileHaveObjects(_path))
                    {
                        string insertedContent = content.Insert(content.LastIndexOf("]"), $",\n{jsonObj}");
                        File.WriteAllText(_path, $"{insertedContent}");
                    }
                    else
                    {
                        string insertedContent = content.Insert(content.LastIndexOf("]"), $"{jsonObj}");
                        File.WriteAllText(_path, $"{insertedContent}");
                    }
                    Cars.Add(car);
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

        public async Task AddAsync(Car car)
        {
                car.ID = Guid.NewGuid();
                var jsonObj = JsonSerializer.Serialize<Car>(car, new JsonSerializerOptions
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
                    Cars.Add(car);
                }
        }


        public bool Delete(Car car)
        {
            try
            {
                Cars.Remove(Cars.SingleOrDefault(n => n.ID == car.ID)!);
                var jsonObjs = JsonSerializer.Serialize(Cars, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(_path, jsonObjs);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task DeleteAsync(Car car)
        {
            Cars.Remove(Cars.SingleOrDefault(n => n.ID == car.ID)!);
            var jsonObjs = JsonSerializer.Serialize(Cars, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            await File.WriteAllTextAsync(_path, jsonObjs);
        }

        public ICollection<Car> GetAll()
        {
            return Cars;
        }

        public async Task<ICollection<Car>> GetAllAsync()
        {
          return await Task.Run< ICollection<Car>>(() =>
            {
                return Cars;
            });
            //using (StreamReader sr = new StreamReader(_path))
            //{
            //    var jsonString = await sr.ReadToEndAsync();
            //    return JsonSerializer.Deserialize<ICollection<Car>>(jsonString) ?? new Collection<Car>();
            //}
        }

        public Car Get(Guid ID)
        {
            try
            {
                if (Cars.Any(n => n.ID == ID))
                {
                    return Cars.SingleOrDefault(n => n.ID == ID)!;
                }
                return new Car();
            }
            catch (Exception)
            {
                return new Car();
            }
        }

        public async Task<Car> GetAsync(Guid ID)
        {
            return await Task.Run(() =>
            {
                return Cars.SingleOrDefault(n => n.ID == ID) ?? new Car();
            });
        }

        public bool Update(Car car)
        {
            try
            {
                if (Cars.Any(n => n.ID == car.ID))
                {
                    Car _car = Cars.FirstOrDefault(n => n.ID == car.ID)!;
                    _car.Maker = car.Maker;
                    _car.Model = car.Model;
                    _car.Motor = car.Motor;

                    var jsonObjs = JsonSerializer.Serialize(Cars, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(_path, jsonObjs);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task UpdateAsync(Car car)
        {
            await Task.Run(() =>
            {
                if (Cars.Any(n => n.ID == car.ID))
                {
                    Car _car = Cars.SingleOrDefault(n => n.ID == car.ID)!;
                    _car.Maker = car.Maker;
                    _car.Model = car.Model;
                    _car.Motor = car.Motor;
                    var jsonObjs = JsonSerializer.Serialize(Cars, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(_path, jsonObjs);
                }
            });
        }

        public void UpdateCustomers(IEnumerable<Customer> customers, Car car)
        {
            customers
                .Where(_ => _.Car!.ID == car.ID).ToList()
                .ForEach(cust =>
                {
                    cust.Car = car;
                });
        }
    }
}
