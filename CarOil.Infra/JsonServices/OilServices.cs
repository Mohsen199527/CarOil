using CarOil.Infra.Validation;
using CarOil.Logic;
using CarOil.Shared;
using System.Text.Json;

namespace CarOil.Infra.JsonServices
{
    public class OilServices : IRepositoryOil
    {
        private readonly string _path;
        private List<Oil> Oils { get; set; } = new List<Oil>();

        public OilServices(string path)
        {
            _path = path;
            if (!string.IsNullOrEmpty(_path))
            {
                if (!File.Exists(_path)) { File.WriteAllText(_path, "[\n]"); }
                LoadCarsFromFile();
            }
        }

        private void LoadCarsFromFile()
        {
            if (Validator.DoesJsonIsValidate(_path))
            {
                var jsonString = File.ReadAllText(_path);
                Oils = JsonSerializer.Deserialize<List<Oil>>(jsonString) ?? new List<Oil>();
            }
        }

        public bool Add(Oil oil)
        {
            try
            {
                oil.ID = Guid.NewGuid();
                var jsonObj = JsonSerializer.Serialize<Oil>(oil, new JsonSerializerOptions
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
                    Oils.Add(oil);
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

        public async Task AddAsync(Oil oil)
        {
            oil.ID = Guid.NewGuid();
            var jsonObj = JsonSerializer.Serialize<Oil>(oil, new JsonSerializerOptions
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
                Oils.Add(oil);
            }
        }

        public bool Delete(Oil oil)
        {
            try
            {
                Oils.Remove(Oils.SingleOrDefault(n => n.ID == oil.ID)!);
                var jsonObjs = JsonSerializer.Serialize(Oils, new JsonSerializerOptions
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

        public async Task DeleteAsync(Oil oil)
        {
            Oils.Remove(Oils.SingleOrDefault(n => n.ID == oil.ID)!);
            var jsonObjs = JsonSerializer.Serialize(Oils, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            await File.WriteAllTextAsync(_path, jsonObjs);
        }

        public ICollection<Oil> GetAll()
        {
            return Oils;
        }

        public async Task<ICollection<Oil>> GetAllAsync()
        {
            return await Task.Run<ICollection<Oil>>(() =>
            {
                return Oils;
            });
            //using (StreamReader sr = new StreamReader(_path))
            //{
            //    var jsonString = await sr.ReadToEndAsync();
            //    return JsonSerializer.Deserialize<ICollection<Oil>>(jsonString) ?? new Collection<Oil>();
            //}
        }

        public Oil Get(Guid ID)
        {
            try
            {
                if (Oils.Any(n => n.ID == ID))
                {
                    return Oils.SingleOrDefault(n => n.ID == ID)!;
                }
                return new Oil();
            }
            catch (Exception)
            {
                return new Oil();
            }
        }

        public async Task<Oil> GetAsync(Guid ID)
        {
            return await Task.Run(() =>
            {
                return Oils.SingleOrDefault(n => n.ID == ID) ?? new Oil();
            });
        }

        public bool Update(Oil oil)
        {
            try
            {
                if (Oils.Any(n => n.ID == oil.ID))
                {
                    Oil _oil = Oils.FirstOrDefault(n => n.ID == oil.ID)!;
                    _oil.Maker = oil.Maker;
                    _oil.Velocity = oil.Velocity;
                    _oil.Change = oil.Change;
                    _oil.BarCode = oil.BarCode;
                    var jsonObjs = JsonSerializer.Serialize(Oils, new JsonSerializerOptions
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

        public async Task UpdateAsync(Oil oil)
        {
            await Task.Run(() =>
            {
                if (Oils.Any(n => n.ID == oil.ID))
                {
                    Oil _oil = Oils.SingleOrDefault(n => n.ID == oil.ID)!;
                    _oil.Maker = oil.Maker;
                    _oil.Change = oil.Change;
                    _oil.Velocity = oil.Velocity;
                    _oil.BarCode = oil.BarCode;
                    var jsonObjs = JsonSerializer.Serialize(Oils, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(_path, jsonObjs);
                }
            });
        }

        public void UpdateCustomers(IEnumerable<Customer> customers, Oil oil)
        {
            var _customers = customers.GetEnumerator();
            while (_customers.MoveNext())
            {
                if (_customers.Current.CarDetails is not null)
                {  
                    foreach (var carDetail in _customers.Current.CarDetails)
                    {
                        if (carDetail.Oil!.ID == oil.ID)
                        {
                            carDetail.Oil = oil;
                        }
                    }
                }
            }
        }
    }
}
