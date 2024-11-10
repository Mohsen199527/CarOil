using CarOil.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarOil.Logic
{
    public interface IGuidnessService : IUserCase<Guidness>
    {
        ICollection<Guidness> CustomerGuidness(Guid ID);
    }
}
