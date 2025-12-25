using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trendyol.DocumentManagement.Domain.Abstractions
{
    public interface IClock
    {
        DateTime Now { get; }
    }
}
