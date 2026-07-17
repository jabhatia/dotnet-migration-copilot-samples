using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Services;

namespace ContosoUniversity.Data
{
    public static class SchoolContextFactory
    {
        public static SchoolContext Create()
        {
            // Retrieve connection string from Azure Key Vault using Managed Identity
            var connectionString = KeyVaultService.GetSecret("DefaultConnection");
            var optionsBuilder = new DbContextOptionsBuilder<SchoolContext>();
            optionsBuilder.UseSqlServer(connectionString);
            
            return new SchoolContext(optionsBuilder.Options);
        }
    }
}
