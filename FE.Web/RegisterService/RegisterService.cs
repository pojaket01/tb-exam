using FE.Domain.Interfaces.AuthInterfaces;
using FE.Service.Implements.Core.AuthenticationService;
using System.Reflection;

namespace FE.Web.RegisterService
{
    public static class RegisterService
    {
        public static void RegisterDIForSharedCOREService(WebApplicationBuilder builder)
        {
            var interfaceAssemblyDATShared = Assembly.GetAssembly(typeof(IAuthenticationService)).GetTypes().Where(x => x.Name.EndsWith("Service"));
            var assemblyDATShared = Assembly.GetAssembly(typeof(AuthenticationService)).GetTypes().Where(x => x.Name.EndsWith("Service"));
            foreach (var @interface in interfaceAssemblyDATShared)
            {
                var interfaceName = @interface.Name;
                var implement = assemblyDATShared.FirstOrDefault(c => c.IsClass && interfaceName.Substring(1) == c.Name);
                if (implement != null)
                    builder.Services.AddScoped(@interface, implement);
            }
        }
    }
}
