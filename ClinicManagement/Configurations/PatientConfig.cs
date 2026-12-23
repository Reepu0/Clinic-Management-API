using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations
{
    public class PatientConfig : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p => p.FullName).IsRequired().HasMaxLength(100);
           
            builder.Property(p => p.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(p => p.Phone).IsUnique();
            
            builder.Property(p => p.Email).IsRequired().HasMaxLength(100);
            
            builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(10);

        }
    }
}
