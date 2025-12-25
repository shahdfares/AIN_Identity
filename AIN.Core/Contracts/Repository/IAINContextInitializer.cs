using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Contracts.Repository
{
    public interface IAINContextInitializer
    {
        Task UpdateDatabaseAsync();

        Task SeedAsync();
    }
}
