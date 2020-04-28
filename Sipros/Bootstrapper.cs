using Unity.Mvc4;
using System.Web.Mvc;
using Sipros.Services;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using Microsoft.Practices.Unity;

namespace Sipros
{
    public static class Bootstrapper
    {
        public static IUnityContainer Initialise()
        {
          var container = BuildUnityContainer();

          DependencyResolver.SetResolver(new UnityDependencyResolver(container));

          return container;
        }

        private static IUnityContainer BuildUnityContainer()
        {
            var container = new UnityContainer();

            container.RegisterType<ICommonService, CommonService>();
            container.RegisterType<IModeloSancionService, ModeloSancionService>();
            container.RegisterType<IProcesoSancionService, ProcesoSancionService>();
            container.RegisterType<IPreInstruccionService, PreInstruccionService>();

            container.RegisterType<IPreInstruccion, RPreInstruccion>();
            container.RegisterType<IPreInstruccionDocumento, RPreInstruccionDocumento>();

            RegisterTypes(container);

            return container;
        }

        public static void RegisterTypes(IUnityContainer container)
        {
        
        }
    }
}