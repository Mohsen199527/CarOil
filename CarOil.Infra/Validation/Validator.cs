using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CarOil.Infra.Validation
{
    public class Validator
    {
        public static bool DoesJsonIsValidate(string Path)
        {
            try
            {
                var _content = File.ReadAllText(Path);
                return !string.IsNullOrWhiteSpace(_content) && _content.Trim().StartsWith("[") && _content.Trim().EndsWith("]");
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool DoesJsonFileHaveObjects(string Path)
        {
            try
            {
                var _content = File.ReadAllText(Path);
                JsonDocument jsonDocument = JsonDocument.Parse(_content);
                return jsonDocument.RootElement.ValueKind == JsonValueKind.Array
                        && jsonDocument.RootElement.EnumerateArray().Any();
            }
            catch (Exception)
            {
                return false;
            }

        }

    }
}
