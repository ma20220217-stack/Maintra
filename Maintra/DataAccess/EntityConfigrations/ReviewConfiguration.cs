using Maintra.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maintra.DataAccess.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasOne(r => r.Request)
                   .WithOne(req => req.Review)
                   .HasForeignKey<Review>(r => r.RequestId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}