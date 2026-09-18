using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.Expense;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;
using PiggyApp.Expenses.Domain.ValueObjects.SplitMethod;
using PiggyApp.Expenses.Infrastructure.Persistance;
using Xunit;

namespace PiggyApp.Expenses.Infrastructure.Tests;

public sealed class ValueObjectMappingTests
{
    public static TheoryData<Type, string, Type> PersistedProperties => new()
    {
        { typeof(Expense), nameof(Expense.OriginalCurrencyCode), typeof(CurrencyCode) },
        { typeof(Expense), nameof(Expense.ThreadCurrencyCode), typeof(CurrencyCode) },
        { typeof(Settlement), nameof(Settlement.ThreadCurrencyCode), typeof(CurrencyCode) },
        { typeof(Expense), nameof(Expense.FxRateOriginalToThread), typeof(FxRate) },
        { typeof(ExpenseItem), nameof(ExpenseItem.Quantity), typeof(Quantity) },
        { typeof(ExpenseItemAllocation), nameof(ExpenseItemAllocation.SplitWeight), typeof(SplitWeight) },
        { typeof(Expense), nameof(Expense.Name), typeof(ExpenseName) },
        { typeof(ExpenseItem), nameof(ExpenseItem.Name), typeof(ExpenseItemName) },
        { typeof(ExpenseEvent), nameof(ExpenseEvent.Code), typeof(ExpenseEventCode) },
        { typeof(ExpenseEvent), nameof(ExpenseEvent.Name), typeof(ExpenseEventName) },
        { typeof(ExpenseEvent), nameof(ExpenseEvent.Description), typeof(ExpenseEventDescryption) },
        { typeof(SplitMethod), nameof(SplitMethod.Name), typeof(SplitMethodName) }
    };

    [Theory]
    [MemberData(nameof(PersistedProperties))]
    public void PersistedValueObject_PreservesScalarColumnAndRoundTrips(
        Type entityType, string propertyName, Type valueObjectType)
    {
        using var context = NewContext();
        var entity = context.Model.FindEntityType(entityType);
        Assert.NotNull(entity);
        var property = entity.FindProperty(propertyName);
        Assert.NotNull(property);

        AssertMapping(property, Cases[valueObjectType], isNullable: false);
    }

    [Fact]
    public void Conventions_ApplyToNewPropertiesWithoutPropertySpecificConversionsOrFacets()
    {
        using var context = NewContext(withProbeProperties: true);
        var expense = context.Model.FindEntityType(typeof(Expense));
        Assert.NotNull(expense);

        foreach (var mapping in Cases.Values)
        {
            var property = expense.FindProperty(ProbeName(mapping.ValueObjectType));
            Assert.NotNull(property);

            Assert.True(property.IsShadowProperty());
            AssertMapping(property, mapping, isNullable: true);
            var converter = property.GetTypeMapping().Converter!;
            Assert.Null(converter.ConvertToProvider(null));
            Assert.Null(converter.ConvertFromProvider(null));
        }
    }

    [Fact]
    public void EveryPersistedValueObject_IsMappedAsAScalarProperty()
    {
        using var context = NewContext();
        var discoveredTypes = new HashSet<Type>();

        foreach (var entity in context.Model.GetEntityTypes())
        {
            Assert.DoesNotContain(entity.ClrType, Cases.Keys);

            foreach (var clrProperty in entity.ClrType.GetProperties().Where(property =>
                         property.PropertyType.Namespace?.Contains(".Domain.ValueObjects", StringComparison.Ordinal) == true))
            {
                Assert.True(Cases.ContainsKey(clrProperty.PropertyType),
                    $"Missing mapping coverage for {entity.ClrType.Name}.{clrProperty.Name}.");
                var property = entity.FindProperty(clrProperty.Name);
                Assert.NotNull(property);
                Assert.NotNull(property.GetTypeMapping().Converter);
                discoveredTypes.Add(clrProperty.PropertyType);
            }
        }

        Assert.True(discoveredTypes.SetEquals(Cases.Keys));
    }

    private static void AssertMapping(IProperty property, MappingCase mapping, bool isNullable)
    {
        var converter = property.GetTypeMapping().Converter;
        Assert.NotNull(converter);

        Assert.Equal(mapping.ValueObjectType, property.ClrType);
        Assert.Equal(isNullable, property.IsNullable);
        Assert.Equal(mapping.ColumnType, property.GetColumnType());
        Assert.Equal(mapping.Precision, property.GetPrecision());
        Assert.Equal(mapping.Scale, property.GetScale());
        Assert.Equal(mapping.MaxLength, property.GetMaxLength());
        Assert.Equal(mapping.ProviderType, converter.ProviderClrType);

        var stored = converter.ConvertToProvider(mapping.ValueObject);
        Assert.NotNull(stored);
        Assert.Equal(mapping.ProviderType, stored.GetType());
        Assert.Equal(mapping.ScalarValue, stored);
        var restored = converter.ConvertFromProvider(stored);
        Assert.NotNull(restored);
        Assert.Equal(mapping.ValueObjectType, restored.GetType());
        Assert.Equal(mapping.ValueObject, restored);
    }

    private static readonly IReadOnlyDictionary<Type, MappingCase> Cases = new MappingCase[]
    {
        new(typeof(Amount), typeof(decimal), Amount.Create(Amount.MaxValue).Value!, Amount.MaxValue,
            "decimal(19,4)", Precision: 19, Scale: 4),
        new(typeof(CurrencyCode), typeof(string), CurrencyCode.Create("PLN").Value!, "PLN",
            "nvarchar(3)", MaxLength: CurrencyCode.Length),
        new(typeof(FxRate), typeof(decimal), FxRate.Create(FxRate.MaxValue).Value!, FxRate.MaxValue,
            "decimal(18,8)", Precision: 18, Scale: 8),
        new(typeof(Quantity), typeof(decimal), Quantity.Create(Quantity.MaxValue).Value!, Quantity.MaxValue,
            "decimal(14,4)", Precision: 14, Scale: 4),
        new(typeof(SplitWeight), typeof(decimal), SplitWeight.Create(999.999999m).Value!, 999.999999m,
            "decimal(9,6)", Precision: 9, Scale: 6),
        StringCase(ExpenseName.Create(Text(ExpenseName.MaxLength)).Value!, ExpenseName.MaxLength),
        StringCase(ExpenseItemName.Create(Text(ExpenseItemName.MaxLength)).Value!, ExpenseItemName.MaxLength),
        StringCase(ExpenseEventCode.Create(Text(ExpenseEventCode.MaxLength)).Value!, ExpenseEventCode.MaxLength),
        StringCase(ExpenseEventName.Create(Text(ExpenseEventName.MaxLength)).Value!, ExpenseEventName.MaxLength),
        StringCase(ExpenseEventDescryption.Create(Text(ExpenseEventDescryption.MaxLength)).Value!, ExpenseEventDescryption.MaxLength),
        StringCase(SplitMethodName.Create(Text(SplitMethodName.MaxLength)).Value!, SplitMethodName.MaxLength)
    }.ToDictionary(mapping => mapping.ValueObjectType);

    private static MappingCase StringCase<T>(T valueObject, int maxLength) where T : notnull =>
        new(typeof(T), typeof(string), valueObject, Text(maxLength), $"nvarchar({maxLength})", MaxLength: maxLength);

    private static string Text(int length) => new('\u0105', length);

    private static string ProbeName(Type valueObjectType) => $"ConventionProbe_{valueObjectType.Name}";

    private static ExpensesDbContext NewContext(bool withProbeProperties = false)
    {
        var options = new DbContextOptionsBuilder<ExpensesDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ValueObjectMappingTests;Trusted_Connection=True;TrustServerCertificate=True");
        if (withProbeProperties)
            options.ReplaceService<IModelCustomizer, ProbeModelCustomizer>();

        return new ExpensesDbContext(options.Options);
    }

    public sealed class ProbeModelCustomizer(ModelCustomizerDependencies dependencies) : ModelCustomizer(dependencies)
    {
        public override void Customize(ModelBuilder modelBuilder, DbContext context)
        {
            base.Customize(modelBuilder, context);

            // Production ConfigureConventions must supply conversion and facets for these new properties.
            foreach (var mapping in Cases.Values)
                modelBuilder.Entity<Expense>().Property(mapping.ValueObjectType, ProbeName(mapping.ValueObjectType));
        }
    }

    private sealed record MappingCase(
        Type ValueObjectType,
        Type ProviderType,
        object ValueObject,
        object ScalarValue,
        string ColumnType,
        int? Precision = null,
        int? Scale = null,
        int? MaxLength = null);
}
