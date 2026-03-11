using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Tracing
{
    public sealed class CorrelationIdFactory : ICorrelationIdFactory
    {
        public string Create() => Guid.NewGuid().ToString("N");
    }
}
