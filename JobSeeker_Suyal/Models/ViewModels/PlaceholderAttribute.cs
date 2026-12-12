using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.ViewModels;

/// <summary>Allows a form field to advertise example text to the UI.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PlaceholderAttribute : Attribute
{
    public PlaceholderAttribute(string text) => Text = text;

    public string Text { get; }
}
