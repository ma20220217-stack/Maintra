using Maintra.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maintra.DataAccess.Configurations
{
    public class ProviderConfiguration : IEntityTypeConfiguration<Provider>
    {
        public void Configure(EntityTypeBuilder<Provider> builder)
        {
            builder.HasMany(c => c.Reviews)
                   .WithOne(r => r.provider)
                   .HasForeignKey(r => r.ProviderId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}