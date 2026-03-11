using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Tracing
{
    public interface ICorrelationIdFactory
    {
        string Create();
    }
}
