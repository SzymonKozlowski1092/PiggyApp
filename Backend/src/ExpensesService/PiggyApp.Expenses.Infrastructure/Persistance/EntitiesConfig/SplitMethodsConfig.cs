using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PiggyApp.Expenses.Domain.Constants;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects.SplitMethod;

namespace PiggyApp.Expenses.Infrastructure.Persistance.EntitiesConfig
{
    internal sealed class SplitMethodsConfig : IEntityTypeConfiguration<SplitMethod>
    {
        private readonly static SplitMethod[] _splitMethods = new[]
        {
            SplitMethod.Create(SplitMethodConstants.EqualId, SplitMethodConstants.EqualName, true).Value!,
            SplitMethod.Create(SplitMethodConstants.WeightedId, SplitMethodConstants.WeightedName, false).Value!,
            SplitMethod.Create(SplitMethodConstants.ExactId, SplitMethodConstants.ExactName, false).Value!,
            SplitMethod.Create(SplitMethodConstants.PercentageId, SplitMethodConstants.PercentageName, false).Value!,
        };

        public void Configure(EntityTypeBuilder<SplitMethod> builder)
        {
            builder.ToTable("SplitMethod");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .HasConversion(
                    name => name.Value,
                    value => SplitMethodName.Create(value).Value!)
                .HasColumnName("Name")
                .HasMaxLength(SplitMethodName.MaxLength)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.HasData(_splitMethods);
        }
    }
}
