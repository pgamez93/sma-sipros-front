using Moq;
using System;
using Sipros.Controllers;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SiprosUnitTest.PreInstruccion
{
    [TestClass]
    public class PublicarEnSnifaTest
    {

        /*[TestMethod]
        public void RetornaFalsoCuandoLaPreinstruccionNoExiste()
        {
            int preinstruccionId = 114;
            bool resp = false;

            var mock = new Mock<IPreInstruccion>();
            mock.Setup(x => x.Exists(preinstruccionId)).Returns(resp);

            var controlador = new PreInstruccionController(mock.Object);

            var resultado = controlador.PublicarDocumentosPreInstruccion(preinstruccionId, 1);
            Assert.IsFalse(resultado);
        }*/

        /*[TestMethod]
        public void PublicarDocumentoPreInstruccion()
        {
            try
            {
                int usuarioId = 191;
                int preinstruccionId = 114;

                var listadoDocumento = ObtenerDocumentos(preinstruccionId);
                foreach (var documento in listadoDocumento)
                {
                    documento.ProcesoPublico = true;
                    documento.UsuarioId = usuarioId;
                    ActualizarDocumento(documento);
                }

                Assert.Algo();
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        #region Segunda derivada
        [TestMethod]
        public void PublicarDocumentosPreInstruccionVersion2()
        {
            try
            {
                int usuarioId = 191;
                int preinstruccionId = 114;

                IList<PreInstruccionDocumentoDto> documentoList = new List<PreInstruccionDocumentoDto>()
                {
                    new PreInstruccionDocumentoDto
                    {
                        PreInstruccionDocumentoId = 1,
                        PreInstruccionId = preinstruccionId,
                        ProcesoPublico = false
                    },
                    new PreInstruccionDocumentoDto
                    {
                        PreInstruccionDocumentoId = 2,
                        PreInstruccionId = preinstruccionId,
                        ProcesoPublico = false
                    }
                };

                var mock = new Mock<IPreInstruccionDocumento>();
                mock.Setup(x => x.FetchAll(preinstruccionId)).Returns(documentoList);

                foreach (var documento in mock.Object.FetchAll(preinstruccionId))
                {
                    documento.ProcesoPublico = true;
                    documento.UsuarioId = usuarioId;
                    mock.Setup(x => x.Update(documento)).Returns(new PreInstruccionDocumentoDto());
                }

                //mock.Setup(x => x.FetchAll(preinstruccionId)).Returns(new List<PreInstruccionDocumentoDto>());

                //foreach (PreInstruccionDocumentoDto documento in mock.Object.FetchAll(preinstruccionId))
                //{
                //    documento.ProcesoPublico = true;
                //    documento.UsuarioId = usuarioId;

                //    mock.Setup(x => x.Update(documento)).Returns(new PreInstruccionDocumentoDto());
                //}

                Assert.IsTrue();
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
        #endregion

        #region Tercera derivada
        [TestMethod]
        public void PublicarDocumentosPreInstruccionVersion3()
        {
            try
            {
                int usuarioId = 191;
                int preinstruccionId = 114;

                PreInstruccionController preInstruccionController = new PreInstruccionController();
                var resp = preInstruccionController.PublicarDocumentosPreInstruccion(preinstruccionId, usuarioId);

                Assert.IsTrue(resp);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
        #endregion*/
    }
}