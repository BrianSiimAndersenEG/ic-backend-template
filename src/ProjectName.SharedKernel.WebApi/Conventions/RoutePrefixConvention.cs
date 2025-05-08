using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace ProjectName.SharedKernel.WebApi.Conventions;

public class RoutePrefixConvention(string globalRoutePrefix) : IControllerModelConvention
{
    private readonly AttributeRouteModel _globalRoutePrefix = new(new RouteAttribute(globalRoutePrefix));

    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
        {
            if (selector.AttributeRouteModel != null)
            {
                selector.AttributeRouteModel = AttributeRouteModel.CombineAttributeRouteModel(_globalRoutePrefix, selector.AttributeRouteModel);
            }
            else
            {
                selector.AttributeRouteModel = _globalRoutePrefix;
            }
        }
    }
}
