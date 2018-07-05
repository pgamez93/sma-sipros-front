/******************ACTUALIZAR SUBSELECTS******************/
function actualizarComunasPorRegion(urlComuna, nombreRegion, nombreComuna, mostrarSeleccione) {

    $("#" + nombreComuna).empty();

    var regionesArreglo = [];
    var regiones = $("#" + nombreRegion).val();

    if (regiones == null || regiones === "") {
        regionesArreglo.push("0");
    } else {
        regionesArreglo = regiones;
    }

    $.ajax({
        type: "post",
        url: urlComuna,
        data: { regionesId: regionesArreglo },
        async: false,
        global: true,
        dataType: "json",
        success: function (data) {

            if (data != null) {
                
                var info = "";
                var agrupacion = "";

                if (mostrarSeleccione) {
                    info += "<option value=''>Seleccione</option>";
                }

                $.each(data, function (i, item) {

                    var grupo = "";

                    if (agrupacion != item.Region.Nombre) {
                        agrupacion = item.Region.Nombre;
                        grupo += "<optgroup label='" + item.Region.Nombre + "'>";
                    }

                    if (i != 0 && agrupacion != item.Region.Nombre) {
                        grupo += "</optgroup>";
                    }

                    grupo += "<option value='" + item.ComunaId + "'>" + item.Nombre + "</option>";
                    info = info + grupo;
                });

                if (info != "") {
                    info += "</optgroup>";

                    $('#' + nombreComuna).html(info);
                    $('#' + nombreComuna).selectpicker('refresh');
                }
            }
        },
        beforeSend: function () {
            abrirCargando();
        },
        complete: function () {
            cerrarCargando();
        },
        error: function (xhr, status, error) {
            mostrarError(xhr, status, error);
        }
    });
}

function actualizarSubCategoriasPorCategoria(urlSubCategoria, nombreCategoria, nombreSubCategoria, mostrarSeleccione) {

    $("#" + nombreSubCategoria).empty();

    var categoriasArreglo = [];
    var categorias = $("#" +nombreCategoria).val();

    if (categorias == null || categorias === "") {
        categoriasArreglo.push("0");
    } else {
        categoriasArreglo = categorias;
    }

    $.ajax({
        type: "post",
        url: urlSubCategoria,
        data: { categoriasId: categoriasArreglo },
        async: false,
        global: true,
        dataType: "json",
        success: function (data) {
            if (data != null) {

                var info = "";
                var agrupacion = "";

                if (mostrarSeleccione) {
                    info += "<option value=''>Seleccione</option>";
                }

                $.each(data, function (i, item) {
                    var grupo = "";

                    if (agrupacion != item.CategoriaEconomica.Nombre) {
                        agrupacion = item.CategoriaEconomica.Nombre;
                        grupo += "<optgroup label='" + item.CategoriaEconomica.Nombre + "'>";
                    }

                    if (i != 0 && agrupacion != item.CategoriaEconomica.Nombre) {
                        grupo += "</optgroup>";
                    }

                    grupo += "<option value='" + item.SubCategoriaEconomicaId + "'>" + item.Nombre + "</option>";
                    info = info + grupo;
                });

                if (info != "") {
                    info += "</optgroup>";

                    $('#' + nombreSubCategoria).html(info);
                    $('#' + nombreSubCategoria).selectpicker('refresh');
                }
            }
        },
        beforeSend: function () {
            abrirCargando();
        },
        complete: function () {
            cerrarCargando();
        },
        error: function (xhr, status, error) {
            mostrarError(xhr, status, error);
        }
    });
}

function actualizarSubComponentesPorComponente(urlSubComponente, nombreComponente, nombreSubComponente, mostrarSeleccione) {

    $("#" + nombreSubComponente).empty();

    var componentesArreglo = [];
    var componentes = $("#" + nombreComponente).val();

    if (componentes == null || componentes === "") {
        componentesArreglo.push("0");
    } else {
        componentesArreglo = componentes;
    }

    $.ajax({
        type: "post",
        url: urlSubComponente,
        data: { componentesId: componentesArreglo },
        async: false,
        global: true,
        dataType: "json",
        success: function (data) {
            if (data != null) {

                var info = "";
                var agrupacion = "";

                if (mostrarSeleccione) {
                    info += "<option value=''>Seleccione</option>";
                }

                $.each(data, function (i, item) {

                    var grupo = "";

                    if (agrupacion != item.NombreComponenteAmbiental) {
                        agrupacion = item.NombreComponenteAmbiental;
                        grupo += "<optgroup label='" + item.NombreComponenteAmbiental + "'>";
                    }

                    if (i != 0 && agrupacion != item.NombreComponenteAmbiental) {
                        grupo += "</optgroup>";
                    }

                    grupo += "<option value='" + item.SubcomponenteAmbientalSeguimientoId + "'>" + item.NombreSubcomponenteAmbientalSeguimiento + "</option>";
                    info = info + grupo;
                });

                if (info != "") {
                    info += "</optgroup>";

                    $('#' + nombreSubComponente).html(info);
                    $('#' + nombreSubComponente).selectpicker('refresh');
                }
            }
        },
        beforeSend: function () {
            abrirCargando();
        },
        complete: function () {
            cerrarCargando();
        },
        error: function (xhr, status, error) {
            mostrarError(xhr, status, error);
        }
    });
}
/****************FIN ACTUALIZAR SUBSELECTS****************/
