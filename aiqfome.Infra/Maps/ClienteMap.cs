using aiqfome.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace aiqfome.Infra.Maps
{
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("CLIENTE")
                     .HasKey(c => c.Email);
            builder.Property(c => c.Email).HasColumnName("EMAIL").IsRequired();
            builder.Property(c => c.Nome).HasColumnName("NOME").IsRequired();
        }
    }
}
