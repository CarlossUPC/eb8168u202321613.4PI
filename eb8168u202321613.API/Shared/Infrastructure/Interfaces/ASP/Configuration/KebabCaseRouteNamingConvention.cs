using Microsoft.AspNetCore.Mvc.ApplicationModels;
using FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

namespace FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration;

/// <summary>Applies kebab-case to controller route tokens.</summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class KebabCaseRouteNamingConvention
    : IControllerModelConvention
{
    /// <summary>Transforms controller and action route templates.</summary>
    /// <param name="controller">Controller model.</param>
    public void Apply(ControllerModel controller)
    {
        var name = controller.ControllerName.ToKebabCase();

        foreach (var selector in controller.Selectors)
            ApplyToSelector(selector, name);

        foreach (var selector in controller.Actions
                     .SelectMany(a => a.Selectors))
            ApplyToSelector(selector, name);
    }

    private static void ApplyToSelector(
        SelectorModel selector, string name)
    {
        if (selector.AttributeRouteModel is
            { Template: not null } route)
        {
            route.Template = route.Template.Replace(
                "[controller]",
                name,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}