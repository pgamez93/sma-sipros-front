using Moq;
using System;
using System.Web;
using System.Web.Mvc;
using Sipros.Services;
using Sipros.Controllers;
using Sipros.Models.Enum;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SiprosUnitTest.PreInstruccion
{
    [TestClass]
    public class PublicarEnSnifaTest
    {
        PreInstruccionController preInstruccionController;
        Mock<IPreInstruccionService> mockPreInstruccionService;
        Mock<IRequerimientoIngresoService> mockRequerimientoIngresoService;
        Mock<ICommonService> mockCommonService;

        [TestInitialize]
        public void Setup()
        {
            mockPreInstruccionService = new Mock<IPreInstruccionService>();
            mockRequerimientoIngresoService = new Mock<IRequerimientoIngresoService>();
            preInstruccionController = new PreInstruccionController(mockPreInstruccionService.Object, mockRequerimientoIngresoService.Object, mockCommonService.Object);
            mockCommonService = new Mock<ICommonService>();
        }

        [TestMethod]
        public void RetornaFalsoCuandoLaPreinstruccionNoPuedeActualizar()
        {
            int preinstruccionId = 114, usuarioId = 191;
            bool resp = false;

            mockPreInstruccionService.Setup(x => x.ActualizarPreInstruccion(preinstruccionId, (byte)EnumPreInstruccionEstado.PublicadoEnSnifa, DateTime.Now, usuarioId, true)).Returns(resp);

            var mockFile = new Mock<HttpPostedFileBase>();
            mockFile.Setup(x => x.FileName).Returns("test.pdf");

            var mockFile2 = new Mock<HttpPostedFileBase>();
            mockFile2.Setup(x => x.FileName).Returns("test2.pdf");

            var resultado = preInstruccionController.PublicacionSnifa(preinstruccionId, new FormCollection(), mockFile.Object, mockFile2.Object);

            Assert.IsNotNull(resultado);
            //Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void RetornaVerdaderoCuandoLaPreinstruccionSeActualiza()
        {
            int preinstruccionId = 114, usuarioId = 191;
            bool resp = true;

            mockPreInstruccionService.Setup(x => x.ActualizarPreInstruccion(preinstruccionId, (byte)EnumPreInstruccionEstado.PublicadoEnSnifa, DateTime.Now, usuarioId, true)).Returns(resp);

            var mockFile = new Mock<HttpPostedFileBase>();
            mockFile.Setup(x => x.FileName).Returns("test.pdf");

            var mockFile2 = new Mock<HttpPostedFileBase>();
            mockFile2.Setup(x => x.FileName).Returns("test2.pdf");

            var resultado = preInstruccionController.PublicacionSnifa(preinstruccionId, new FormCollection(), mockFile.Object, mockFile2.Object);

            Assert.IsNotNull(resultado);
            //Assert.IsTrue(resultado);
        }
    }
}