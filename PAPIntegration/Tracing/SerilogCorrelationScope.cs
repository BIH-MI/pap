using Serilog;
using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPIntegration.Tracing
{
    public static class SerilogCorrelationScope
    {
        public static IDisposable Begin(string correlationId)
        {
            return LogContext.PushProperty("CorrelationId", correlationId);
        }

        public static IDisposable Begin(
            string correlationId, 
            string? externalRequestId = null,
            Guid? tenantId = null)
        {
            var d1 = LogContext.PushProperty("CorrelationId", correlationId);
            var d2 = LogContext.PushProperty("ExternalRequestId", externalRequestId ?? string.Empty);
            var d3 = LogContext.PushProperty("TenantId", tenantId?.ToString() ?? string.Empty);

            return new CompositeDisposable(d1, d2, d3);
        }

        private sealed class CompositeDisposable : IDisposable
        {
            private readonly IDisposable[] _items;

            public CompositeDisposable(params IDisposable[] items)
            {
                _items = items;
            }

            public void Dispose()
            {
                foreach (var disposable in _items.Reverse())
                {
                    disposable.Dispose();
                }
            }
        }
    }
}
