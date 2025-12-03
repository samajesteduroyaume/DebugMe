using System;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;

namespace DebugMe.Core.Services
{
    public abstract class BaseService : IService
    {
        private bool _disposed = false;

        public virtual Task<bool> IsHealthyAsync()
        {
            return Task.FromResult(true);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Libérer les ressources managées ici
                }

                // Libérer les ressources non managées ici
                _disposed = true;
            }
        }

        ~BaseService()
        {
            Dispose(false);
        }
    }
}
