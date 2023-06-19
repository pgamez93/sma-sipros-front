/*******INICIO PESTAÑA DE PRE-INSTRUCCIÓN*******/
function listadoAntecedentes(antecedentes) {
    var expedientes = [];
    $.each(antecedentes, function (i, item) {
        if (item != null)
            expedientes.push(item.Expediente);
    });
    return generarListadoHtml(expedientes);
}

function listadoEncargados(encargados) {
    var nombres = [];
    $.each(encargados, function (i, item) {
        if (item != null)
            nombres.push(item.Nombre);
    });
    return generarListadoHtml(nombres);
}

function mostrarTablaPreInstruccion(data) {
    var responseJSON = data.responseJSON;
    if (responseJSON.recordsTotal > 0) {
        $('#divTablaPreInstruccion').hide();
    } else {
        $('#tablaPreInstruccion_wrapper').hide();
    }
}

$('#tablaPreInstruccion').on('draw.dt', function () {
    setTimeout(function () {
        $('#tablaPreInstruccion').DataTable().columns.adjust();
    }, 250);
});

function obtenerColumnasDataTablePreInstruccion(urlFichaPreInstruccion) {
    return [
        {
            data: 'Id',
            name: 'Numero',
            searchable: true,
            orderable: false
        },
        {
            data: null,
            name: 'Antecedentes',
            render: function (data, type, item) {
                if (data.Antecedentes != null && data.Antecedentes.length > 0) {
                    return listadoAntecedentes(data.Antecedentes);
                }
                else {
                    return '<span>Sin información</span>';
                }
            },
            searchable: false,
            orderable: false
        },
        {
            data: null,
            name: 'Encargados',
            render: function (data, type, item) {
                if (data.Encargados != null) {
                    return listadoEncargados(data.Encargados);
                }
                else {
                    return '<span>Sin información</span>';
                }
            },
            searchable: false,
            orderable: false
        },
        {
            data: null,
            name: 'Estado',
            render: function (data, type, item) {
                return data.Estado.Nombre;
            },
            searchable: false,
            orderable: false
        },
        {
            data: null,
            name: 'Acciones',
            render: function (data, type, item) {
                return "<a href='" + urlFichaPreInstruccion + "/" + data.Id + "' title='Ver Ficha' target='_blank' class='btn btn-default btn-xs'><i class='fa fa-search'></i></a>";
            },
            searchable: false,
            orderable: false
        },
    ];
}
/*******FIN PESTAÑA DE PRE-INSTRUCCIÓN*******/