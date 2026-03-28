using Maintra.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maintra.DataAccess.Configurations
{
    public class TechnicianConfiguration : IEntityTypeConfiguration<Technician>
    {
        public void Configure(EntityTypeBuilder<Technician> builder)
        {
            builder.HasMany(c => c.Reviews)
                   .WithOne(r => r.technician)
                   .HasForeignKey(r => r.TechnicianId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}



//using Maintra.Models;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Maintra.DataAccess.Configurations
//{
//    public class TechnicianConfiguration : IEntityTypeConfiguration<Technician>
//    {
//        public void Configure(EntityTypeBuilder<Technician> builder)
//        {
//            builder.HasOne(t => t.ApplicationUser)
//                   .WithOne(u => u.Technician)
//                   .HasForeignKey<Technician>(t => t.ApplicationUserId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasOne(t => t.Service)
//                   .WithMany()
//                   .HasForeignKey(t => t.ServiceId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasOne(t => t.TechnicianProfile)
//                   .WithOne(p => p.Technician)
//                   .HasForeignKey<TechnicianProfile>(p => p.TechnicianId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasMany(t => t.TechnicianServices)
//                   .WithOne(ts => ts.Technician)
//                   .HasForeignKey(ts => ts.TechnicianId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasMany(t => t.TechnicianCoverageAreas)
//                   .WithOne(tca => tca.Technician)
//                   .HasForeignKey(tca => tca.TechnicianId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasMany(t => t.TechnicianGalleries)
//                   .WithOne(tg => tg.Technician)
//                   .HasForeignKey(tg => tg.TechnicianId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasMany(t => t.TechnicianSocialLinks)
//                   .WithOne(tsl => tsl.Technician)
//                   .HasForeignKey(tsl => tsl.TechnicianId)
//                   .OnDelete(DeleteBehavior.Restrict);

//            builder.HasMany(t => t.UserFavorites)
//                   .WithOne(uf => uf.Technician)
//                   .HasForeignKey(uf => uf.TechnicianId)
//                   .OnDelete(DeleteBehavior.Restrict);



//            builder.HasIndex(t => t.NationalId)
//                   .IsUnique();

//            builder.HasIndex(t => t.ApplicationUserId)
//                   .IsUnique();

//            builder.HasIndex(t => t.IsActive);
//            builder.HasIndex(t => t.IsVerified);
//            builder.HasIndex(t => t.City);
//        }
//    }
//}

