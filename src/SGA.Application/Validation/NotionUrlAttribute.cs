using System.ComponentModel.DataAnnotations;
using SGA.Domain.Validation;

namespace SGA.Application.Validation;

public class NotionUrlAttribute : ValidationAttribute
{
    public NotionUrlAttribute()
        : base("Informe um link do Notion válido (notion.so ou notion.site).") { }

    public override bool IsValid(object? value) =>
        LinkNotion.TentarNormalizar(value as string, out _);
}