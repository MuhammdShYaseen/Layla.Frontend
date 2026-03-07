using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layla.App.Core.Interfaces.Firebase
{
    public interface IDeviceTokenRegistrationManager
    {
        Task RegisterAsync(CancellationToken ct);

        Task RefreshAsync(CancellationToken ct);
    }
}
