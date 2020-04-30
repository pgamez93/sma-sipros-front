$(document).ready(function () {
    $('.btn-mostrar-busqueda').click(function () {
        $('.panel-busqueda-realizada').slideDown();
        $(this).hide();
        $('.btn-ocultar-busqueda').show();
    });
    $('.btn-ocultar-busqueda').click(function () {
        $('.panel-busqueda-realizada').slideUp();
        $(this).hide();
        $('.btn-mostrar-busqueda').show();
    });
    $('.btn-mostrar-resumen').click(function () {
        $('.panel-resumen').slideDown();
        $(this).hide();
        $('.btn-ocultar-resumen').show();
    });
    $('.btn-ocultar-resumen').click(function () {
        $('.panel-resumen').slideUp();
        $(this).hide();
        $('.btn-mostrar-resumen').show();
    });
    $('.numerico').on("cut copy paste", function (e) {
        e.preventDefault();
    });
    //TODO: Borrar lo siguiente al realizar la ficha a través de vistas parciales.
    $(document).on('click', '.verDetalleMedida', function () {
        mostrarModal('modalConstruccion');
    });
});

function obtenerSubcategoriaPrincipal(listadoSubcategoriaPrincipal) {
    var subcategoriaPrincipal = "Sin Información";
    if (listadoSubcategoriaPrincipal != null && listadoSubcategoriaPrincipal.length > 0) {
        $.each(listadoSubcategoriaPrincipal, function (i, subcategoria) {
            if (subcategoria.Principal)
                subcategoriaPrincipal = "<b>" + subcategoria.CategoriaEconomica.Nombre + "</b><br>" + subcategoria.Nombre;
        });
        if (subcategoriaPrincipal === "Sin Información")
            subcategoriaPrincipal = "<b>" + listadoSubcategoriaPrincipal[0].CategoriaEconomica.Nombre + "</b><br>" + listadoSubcategoriaPrincipal[0].Nombre;
    }
    return subcategoriaPrincipal;
}

function mostrarVentanaError(mensaje) {
    modalGeneric('Error', mensaje, 'danger');
}

function mostrarVentanaInformacion(mensaje) {
    modalGeneric('Información', mensaje, 'info');
}

function mostrarVentanaConfirmacion(mensaje, funcion) {
    modalGeneric('Confirmación', mensaje, '', funcion);
}

function mensajeErrorTooltipInput($input, mensaje, error) {

    if (error) {

        if ($input.is("input")) {

            $input.parent().addClass("has-error");
            $("label[for='" + $input.attr('id') + "']").addClass("has-error");
            $input.find('span').removeClass('requisites');
            $input.attr('data-original-title', mensaje);
            $input.tooltip('show');

        } else {

            $input.parent().parent().addClass("has-error");
            $("label[for='" + $input.parent().attr('id') + "']").addClass("has-error");
            $input.parent().find('span').removeClass('requisites');
            $input.parent().attr('data-original-title', mensaje);
            $input.parent().tooltip('show');
        }

    } else {

        if ($input.is("input")) {
            $input.parent().removeClass("has-error");
            $("label[for='" + $input.attr('id') + "']").removeClass("has-error");
            $input.find('span').addClass('requisites');
            $input.removeAttr('data-original-title');
            $input.tooltip('destroy');
        } else {

            if ($input.parent().is("optgroup")) {
                $input.parent().parent().parent().removeClass("has-error");
                $("label[for='" + $input.parent().parent().attr('id') + "']").removeClass("has-error");
                $input.parent().parent().find('span').addClass('requisites');
                $input.parent().parent().removeAttr('data-original-title');
                $input.parent().parent().tooltip('destroy');

            } else {
                $input.parent().parent().removeClass("has-error");
                $("label[for='" + $input.parent().attr('id') + "']").removeClass("has-error");
                $input.parent().find('span').addClass('requisites');
                $input.parent().removeAttr('data-original-title');
                $input.parent().tooltip('destroy');
            }

          

            /*$input.parent().parent().removeClass("has-error");
            $("label[for='" + $input.parent().attr('id') + "']").removeClass("has-error");
            $input.parent().find('span').addClass('requisites');
            $input.parent().removeAttr('data-original-title');
            $input.parent().tooltip('destroy'); */
       }
           
    }
}

function validarEmailGenerico($input) {
    if (!$input.val().match(/^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,4})+$/)) {
        mensajeErrorTooltipInput($input, 'Email no válido', true);
        return false;
    } else {
        mensajeErrorTooltipInput($input, '', false);
        return true;
    }
}

function validarTamanoDocumento($input) {
    var respuesta = true;
    var size = $input[0].files[0].size;
    if (size > 314572800) { //300 MB
        mostrarVentanaInformacion("El archivo adjunto no debe superar los 300MB.");
        respuesta = false;
    }
    return respuesta;
}
