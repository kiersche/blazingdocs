using System;
using Microsoft.EntityFrameworkCore;

namespace blazingdocs.core.Model;

public class PropertyValue
{
    public int PropertyValueId { get; set; }

    public Property Property { get; set; } = null!;

    public string? TextValue { get; set; }

    public int? NumberValue { get; set; }

    public float? FloatValue { get; set; }

    [Precision(19, 4)]
    public decimal? MoneyValue { get; set; }

    public DateOnly? DateValue { get; set; }

    public DateTimeOffset? DateTimeValue { get; set; }

    public Domain.Propertys.PropertyValue ToDomain()
    {
        return new(
        new(PropertyValueId),
        TextValue is { } textValue ? new(textValue) : null,
        NumberValue is { } numberValue ? new(numberValue) : null,
        FloatValue is { } floatValue ? new(floatValue) : null,
        MoneyValue is { } moneyValue ? new(moneyValue) : null,
        DateValue is { } dateValue ? new(dateValue) : null,
        DateTimeValue is { } dateTimeValue ? new(dateTimeValue) : null);
    }

    public static PropertyValue FromDomain(Domain.Propertys.PropertyValue propertyValue)
    {
        PropertyValue entity = new() { PropertyValueId = propertyValue.PropertyValueId?.Value ?? 0 };
        entity.ApplyPropertyValue(propertyValue);
        return entity;
    }

    public void ApplyPropertyValue(Domain.Propertys.PropertyValue propertyValue)
    {
        TextValue = propertyValue.TextValue?.Value;
        NumberValue = propertyValue.NumberValue?.Value;
        FloatValue = propertyValue.FloatValue?.Value;
        MoneyValue = propertyValue.MoneyValue?.Value;
        DateValue = propertyValue.DateValue?.Value;
        DateTimeValue = propertyValue.DateTimeValue?.Value;
    }
}
