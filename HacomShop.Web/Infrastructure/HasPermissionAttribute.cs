using HacomShop.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

public class HasPermissionAttribute : TypeFilterAttribute
{
    public HasPermissionAttribute(string permissionCode) : base(typeof(DynamicPermissionFilter))
    {
        Arguments = new object[] { permissionCode };
    }
}