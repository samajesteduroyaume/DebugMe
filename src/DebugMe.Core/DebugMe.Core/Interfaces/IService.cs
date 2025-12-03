using System;
using System.Threading.Tasks;

namespace DebugMe.Core.Interfaces
{
    public interface IService : IDisposable
    {
        Task<bool> IsHealthyAsync();
    }
}
