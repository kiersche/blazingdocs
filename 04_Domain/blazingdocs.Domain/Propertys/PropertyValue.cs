using System;
using System.Globalization;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Domain.Propertys;

public record PropertyValue(
    PropertyValueId? PropertyValueId,
    PropertyText? TextValue = null,
    PropertyNumber? NumberValue = null,
    PropertyFloat? FloatValue = null,
    PropertyMoney? MoneyValue = null,
    PropertyDate? DateValue = null,
    PropertyTimestamp? DateTimeValue = null)
{
    public static PropertyValue ParsePropertyValue(
        PropertyField propertyField, PropertyFieldInput fieldInput, PropertyValueId? propertyValueId)
    {
        string inputText = fieldInput.Value.Trim();
        CultureInfo culture = CultureInfo.InvariantCulture;
        switch (propertyField.PropertyType)
        {
            case PropertyType.Text when !inputText.Contains('\0'):
                return new(propertyValueId, TextValue: new(inputText));
            case PropertyType.Date when DateOnly.TryParseExact(inputText, "yyyy-MM-dd",
                culture, DateTimeStyles.None, out DateOnly calendarDate):
                return new(propertyValueId, DateValue: new(calendarDate));
            case PropertyType.Money when decimal.TryParse(inputText.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, culture, out decimal amount)
                && amount is > -1000000000000000m and < 1000000000000000m && decimal.Round(amount, 4) == amount:
                return new(propertyValueId, MoneyValue: new(amount));
            default:
                throw new DocumentValidationException($"Ungültiger Wert für „{propertyField.PropertyFieldName.Value}“.");
        }
    }

    public PropertyFieldInput ToFieldInput()
    {
        return new(
        TextValue?.Value
        ?? DateValue?.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        ?? MoneyValue?.Value.ToString("0.00##", CultureInfo.InvariantCulture)
        ?? NumberValue?.Value.ToString(CultureInfo.InvariantCulture)
        ?? FloatValue?.Value.ToString(CultureInfo.InvariantCulture)
        ?? DateTimeValue?.Value.ToString("O", CultureInfo.InvariantCulture)
        ?? "");
    }
}
