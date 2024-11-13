using CarOil.Logic;
using CarOil.Shared;
using System.Collections.ObjectModel;
using System.Text.Json;
using CarOil.Infra.Validation;

namespace CarOil.Infra.JsonServices
{
    public class GuidnessServices : IRepositoryGuidness
    {
        private readonly string _path;
        private List<Guidness> Guidnesses { get; set; } = new List<Guidness>();

        public GuidnessServices(string path)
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
                Guidnesses = JsonSerializer.Deserialize<List<Guidness>>(jsonString) ?? new List<Guidness>();
            }
        }

        public bool Add(Guidness guidness)
        {
            try
            {
                guidness.ID = Guid.NewGuid();
                var jsonObj = JsonSerializer.Serialize<Guidness>(guidness, new JsonSerializerOptions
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
                    Guidnesses.Add(guidness);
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

        public async Task AddAsync(Guidness guidness)
        {
            guidness.ID = Guid.NewGuid();
            guidness.RegisterDate = DateTime.Now;
            var jsonObj = JsonSerializer.Serialize<Guidness>(guidness, new JsonSerializerOptions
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
                Guidnesses.Add(guidness);
            }
        }

        public bool Delete(Guidness guidness)
        {
            try
            {
                Guidnesses.Remove(Guidnesses.SingleOrDefault(n => n.ID == guidness.ID)!);
                var jsonObjs = JsonSerializer.Serialize(Guidnesses, new JsonSerializerOptions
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

        public async Task DeleteAsync(Guidness guidness)
        {
            Guidnesses.Remove(Guidnesses.SingleOrDefault(n => n.ID == guidness.ID)!);
            var jsonObjs = JsonSerializer.Serialize(Guidnesses, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            await File.WriteAllTextAsync(_path, jsonObjs);
        }

        public ICollection<Guidness> GetAll()
        {
            return Guidnesses;
            //var jsonString = File.ReadAllText(_path);
            //return JsonSerializer.Deserialize<ICollection<Guidness>>(jsonString) ?? new Collection<Guidness>();
        }

        public async Task<ICollection<Guidness>> GetAllAsync()
        {
            using (StreamReader sr = new StreamReader(_path))
            {
                var jsonString = await sr.ReadToEndAsync();
                return JsonSerializer.Deserialize<ICollection<Guidness>>(jsonString) ?? new Collection<Guidness>();
            }
        }

        public Guidness Get(Guid ID)
        {
            try
            {
                if (Guidnesses.Any(n => n.ID == ID))
                {
                    return Guidnesses.SingleOrDefault(n => n.ID == ID)!;
                }
                return new Guidness();
            }
            catch (Exception)
            {
                return new Guidness();
            }
        }

        public async Task<Guidness> GetAsync(Guid ID)
        {
            return await Task.Run(() =>
            {
                return Guidnesses.SingleOrDefault(n => n.ID == ID) ?? new Guidness();
            });
        }

        public bool Update(Guidness guidness)
        {
            try
            {
                if (Guidnesses.Any(n => n.ID == guidness.ID))
                {
                    Guidness _guidness = Guidnesses.FirstOrDefault(n => n.ID == guidness.ID)!;
                    _guidness.Notices = guidness.Notices;
                    _guidness.CurrentDistance = guidness.CurrentDistance;
                    _guidness.NextChange = guidness.NextChange;
                    _guidness.Oil = guidness.Oil;
                    _guidness.Car = guidness.Car;
                    _guidness.Customer = guidness.Customer;
                    _guidness.FilterReplace = guidness.FilterReplace;

                    var jsonObjs = JsonSerializer.Serialize(Guidnesses, new JsonSerializerOptions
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

        public async Task UpdateAsync(Guidness guidness)
        {
            await Task.Run(() =>
            {
                if (Guidnesses.Any(n => n.ID == guidness.ID))
                {
                    Guidness _guidness = Guidnesses.SingleOrDefault(n => n.ID == guidness.ID)!;
                    _guidness.Notices = guidness.Notices;
                    _guidness.CurrentDistance = guidness.CurrentDistance;
                    _guidness.NextChange = guidness.NextChange;
                    _guidness.Oil = guidness.Oil;
                    _guidness.Car = guidness.Car;
                    _guidness.Customer = guidness.Customer;
                    _guidness.FilterReplace = guidness.FilterReplace;
                    var jsonObjs = JsonSerializer.Serialize(Guidnesses, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(_path, jsonObjs);
                }
            });
        }

        public ICollection<Guidness> CustomerGuidness(Guid ID)
        {
            return Guidnesses.Where(n=> n.Customer!.ID == ID).ToList();
        }
    }
}
