
//FUNCIONES LOCALES
function menuActivo(id) {
    $("#bs-example-navbar-collapse-1 li").removeClass('active');

    if (id != "") {
        $('#bs-example-navbar-collapse-1 li#' + id).addClass('active');
    }
}


function obtenerMinutos(hora) {
    var spl = hora.split(":");
    return parseInt(spl[0]) * 60 + parseInt(spl[1]);
}



function RedimensionarColumnas() {

    if ($(window).width() > 678) {
        abrirCargando();
        var $mc = 0;

        //Se recorre el html para obtener el height mas alto
        $('div.contenido').children('div.row:visible').children('div[class^=col-md]:not([class=col-md-12])').each(function () {
            //Remueve es style y height de las columnas
            $(this).removeAttr("style");
            $(this).css("height", "");
            //Buscar la columna mas alta
            var $t = 0;
            $(this).children('div[class=row]:visible').each(function () {
                $(this).removeAttr("style");
                $(this).css("height", "");
                $t += $(this).height();
            });

            $mc = ($t > $mc) ? $t : $mc;
        });

        $('div.contenido').children('div.row:visible').children('div[class^=col-md]:not([class=col-md-12])').each(function () {
            //Se setean todas las columas a la mas alta
            $(this).css("height", $mc);
            //Se recorren los row hijos
            var $r = $(this).children('div[class=row]:visible');
            var $t = 0;
            var $c = 0;
            //Si hay mas de una fila en la columna
            if ($r.size() > 1) {
                $.each($r, function () {
                    $t += $(this).height();
                    $c++;
                });
                //setear a la ultima fila la diferencia del maximo height
                var $mr = $mc - $t;
                var $tr = $r.last().height() + $mr - ($c * 3);
                $r.last().css("height", $tr);

                //console.log(this.className + " --> " + ($c * 2.5));
            }
            else {
                $r.last().css("height", $mc);
            }
        });

        cerrarCargando();
    }

    dibujarTablas();
    corregirDataTables();
}

function abrirCargando() {
    $("#cargandoInformacion").modal({
        backdrop: 'static',
        show: false
    });
    $("#cargandoInformacion").modal("show");
}

function cerrarCargando() {
    $("#cargandoInformacion").modal("hide");
}

function convertJsonToDate(fecha) {
    if (fecha != null) {
        var dateString = fecha.substr(6);
        var currentTime = new Date(parseInt(dateString));
        var month = ("0" + (currentTime.getMonth() + 1)).slice(-2);
        var day = ("0" + currentTime.getDate()).slice(-2);
        var year = currentTime.getFullYear();
        var date = day + "-" + month + "-" + year;
        return date;
    }
    return "";
}

function convertJsonRegionToSigla(region) {
    var sigla = "";
    if (region != null) {
        var posicionEspacio = region.indexOf(" "); //Obtengo la posición del espacio en la cadena
        sigla = region.substring(0, posicionEspacio);
        if (sigla.indexOf('Regi') > -1) {
            sigla = "RM";
        }
    }
    return sigla;
}

function mensajeErrorTooltip(id, mensaje, error, contenedorId) {
    if (contenedorId == "" || contenedorId == 'undefined' || contenedorId == undefined) {
        if (error) {
            $('#' + id).parent().addClass("has-error");
            $("label[for='" + id + "']").addClass("has-error");
            $('#' + id).parent().find('span').removeClass('requisites');
            $('#' + id).attr('data-original-title', mensaje);
            $('#' + id).tooltip('show');
        } else {
            $('#' + id).parent().removeClass("has-error");
            $('#' + id).parent().find('span').addClass('requisites');
            $("label[for='" + id + "']").removeClass("has-error");
            $('#' + id).tooltip('destroy');
        }
    } else {
        if (error) {
            $('#' + contenedorId).find('#' + id).parent().addClass("has-error");
            $('#' + contenedorId).find("label[for='" + id + "']").addClass("has-error");
            $('#' + contenedorId).find('#' + id).parent().find('span').removeClass('requisites');
            $('#' + contenedorId).find('#' + id).attr('data-original-title', mensaje);
            $('#' + contenedorId).find('#' + id).tooltip('show');
        } else {
            $('#' + contenedorId).find('#' + id).parent().removeClass("has-error");
            $('#' + contenedorId).find('#' + id).parent().find('span').addClass('requisites');
            $('#' + contenedorId).find("label[for='" + id + "']").removeClass("has-error");
            $('#' + contenedorId).find('#' + id).tooltip('destroy');
        }
    }
}

function mostrarTextoMultiSelectSeleccionado(input) {
    var items = $(input).find("option:selected").map(function () {
        return $(this).text();
    }).get();
    return items.join();
}

function formatearEnteroSeparadorMil(entero) {
    var result = '', number = new String(entero);
    while (number.length > 3) {
        result = '.' + number.substr(number.length - 3) + result;
        number = number.substring(0, number.length - 3);
    }
    result = number + result;
    return result;
}

//FUNCIONES GENERICAS
var zIndexModal = 1030;

function isNumberKey(evt) {
    var code = (evt.which) ? evt.which : evt.keyCode;
    if ((code >= 48 && code <= 57)) { // is a number
        return true;
    } else { // other keys.
        evt.preventDefault();
    }
}


$(document).on("show.bs.modal", ".modal", function () {
    //var zIndex = 1040 + (10 * $(".modal:visible").length);
    //var zIndex = 1040 + (10 * $(".modal:visible:not(div[id=cargandoInformacion])").length);
    zIndexModal = zIndexModal + 5;
    $(this).css('z-index', zIndexModal);
    setTimeout(function () {
        $(".modal-backdrop").not(".modal-stack").css("z-index", zIndexModal - 1).addClass("modal-stack");
    }, 10);
});

//$(document).on('shown.bs.tab', 'a[data-toggle="tab"]', function (e) {
//    $.each($.fn.dataTable.tables(true), function () {
//        $(this).DataTable().columns.adjust().responsive.recalc().draw();
//    });

//    setTimeout(RedimensionarColumnas, 250);
//});

//$.ajaxSetup({ global: true });

$(document).ajaxStart(function () {
    abrirCargando();
    //$('#cargandoInformacion').modal('show');
}).ajaxStop(function () {
    cerrarCargando();
    //$('#cargandoInformacion').modal('hide');
});

$(document).ready(function () {

    abrirCargando();
    dibujarTablas();

    $("ul.nav.navbar-nav li a:not([href='#'],[href^='http://'])").click(function () {
        abrirCargando();
    });

    $('ul li a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        corregirDataTables();
    });

    $("select[name$='_length'].form-control.input-sm").change(function () {
        setTimeout(RedimensionarColumnas, 300);
    });


    $("div.file-caption-name").change(function () {
        RedimensionarColumnas();
    });


    //Initialize tooltips
    $('.nav-tabs > li a[title]').tooltip();

    //Wizard
    $('a[data-toggle="tab"]').on('show.bs.tab', function (e) {
        //var target = $(e.target).attr("href") // activated tab
        //alert("1:"+target);

        var $target = $(e.target);

        if ($target.parent().hasClass('disabled')) {
            return false;
        }
    });

    $(".next-step").click(function (e) {
        var $active = $('.wizard .nav-tabs li.active');
        $active.next().removeClass('disabled');
        nextTab($active);
    });

    $(".prev-step").click(function (e) {
        var $active = $('.wizard .nav-tabs li.active');
        prevTab($active);
    });

    $("div.checkbox").children("label").children("input[type='checkbox']").click(function (a, b) {
        if ($(this).is(":checked")) {
            $(this).attr("checked", true);
        } else {
            $(this).attr("checked", false);
        }
    });


    $("a.buttons-colvis > span").html("Mostrar Columna");

});

$(function () {

    abrirCargando();
    RedimensionarColumnas();

    $(".list-group-item").click(function () {
        $(this).children("i.fa-chevron-down,i.fa-chevron-up").toggleClass("fa-chevron-up").toggleClass("fa-chevron-down");
        setTimeout(RedimensionarColumnas, 250);
    });

    $('.progress-pie-chart').each(function () {
        var $ppc = $(this),
            percent = parseInt($ppc.data('percent')),
            deg = 360 * percent / 100;
        if (percent > 50) {
            $ppc.addClass('gt-50');
        }
        $(this).children('.ppc-progress').children('.ppc-progress-fill').css('transform', 'rotate(' + deg + 'deg)');
        $(this).children('div.ppc-percents').children('div.pcc-percents-wrapper').children('span').html(percent + '%');
    });

    window.onload = function () {
        RedimensionarColumnas();
    }
});

$(window).resize(function () {
    RedimensionarColumnas();
});

jQuery.fn.tagName = function () {
    return this.prop("tagName");
};

var nivel = 0;
var nivel2 = 0;

function activarItemTabs(item) {
    if (item !== "" && item !== 'undefined' && item !== null) {
        $("a[href='#" + item + "']").trigger("click");
    }
}

function activarItemMenuLateral(menu, item) {
    var pos = 0;
    if (item !== "") {
        $("#" + menu + " > div > a").each(function (i, e) {
            var url = $(this).attr('href');
            var arr = url.split('#');
            if (arr.length > 1) {
                var hash = arr[1];
                if (hash === item) {
                    $(this).addClass("active");
                    return false;
                } else {
                    nivel2 = 0;
                    activarMenuBuscarItem(menu, hash, nivel, pos, item);
                }
            }
            pos++;
            nivel = i;
            return true;
        });
    }
    setTimeout(RedimensionarColumnas, 300);
}

function activarMenuBuscarItem(menu, tag, nivel, idx, item) {
    var p = $("#" + tag).tagName();
    var pos = idx++;
    if (p === "DIV") {
        $("#" + tag + " > a").each(function (j, e) {
            nivel2++;
            if (j === 0) {
                nivel2 = 0;
                pos++;
            }
            var url = $(this).attr('href');
            var arr = url.split('#');

            if (arr.length > 1) {
                var hash = arr[1];
                if (hash === item) {
                    $(this).addClass("active");
                    $(this).parents('div').each(function (m, n) {
                        if (n.id !== "" && n.id !== menu) {
                            $("a[href='#" + n.id + "']").trigger("click");
                        }
                    });
                    return false;
                } else {
                    p = $(e).tagName();
                    if (p === "A") {
                        activarMenuBuscarItem(menu, hash, nivel2, pos, item);
                    }
                }
            }
            return true;
        });
    }
}

/******************INICIO DATATABLE******************/
function crearInstanciaDataTable(tag, exp) {
    var btns = [];
    var row = $(tag + 'tbody tr').length;

    if (row <= 10000 && exp) {
        btns = [
            {
                extend: 'pdf',
                orientation: 'landscape',
                exportOptions: {
                    columns: [':visible']
                }
            },
            {
                extend: 'excel',
                exportOptions: {
                    columns: [':visible']
                }
            },
            'colvis'
        ];
    }

    $(tag).DataTable({
        retrieve: true,
        "aLengthMenu": [[50, 100, 500, -1], [50, 100, 500, "Todos"]],
        "pageLength": 50,
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ning&uacute;n dato disponible en esta tabla",
            "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
            "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Buscar:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "&Uacute;ltimo",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        "sScrollY": "600px",
        "sScrollX": "100%",
        "sScrollXInner": "100%",
        "bScrollCollapse": true,
        "deferRender": true,
        scrollCollapse: true,
        buttons: btns
    }).columns.adjust().draw().buttons().container().appendTo(tag + "_wrapper .col-sm-6:eq(0)");

    $("a.buttons-colvis > span").html("Mostrar Columna");
}

function dibujarTablas() {
    $("table[data-dataTable='true']").each(function () {
        var tag = "#" + $(this).attr('id');
        var exp = $(this).attr('data-export');
        exp = (exp === "undefined") ? false : String(exp) == "true";

        if (tag !== "#undefined") {

            if (!$.fn.dataTable.isDataTable(tag)) {

                $.fn.dataTable.moment('DD-MM-YYYY');
                $.fn.dataTable.moment('DD-MM-YYYY HH:mm:ss');
                $.fn.dataTable.moment('DD-MM-YYYY H:mm:ss');

                crearInstanciaDataTable(tag, exp);
            }
        }
    }).on('sort.bs.table', function (e) {
        $.each($.fn.dataTable.tables(true), function () {
            $(this).DataTable().columns.adjust().responsive.recalc().draw();
        });
    });
}

// Funcion para corregir los DataTables
function corregirDataTables() {
    $.each($.fn.dataTable.tables(true), function () {
        $(this).DataTable().columns.adjust();
    });
}

function dynamicDatatable(tableId, urlData, rowId, columns, pageLength = 25, searching = true, functionName = undefined) {
    $('#' + tableId).DataTable({
        'serverSide': true,
        "lengthChange": true,
        "sScrollY": "600px",
        "sScrollX": "100%",
        "sScrollXInner": "100%",
        "bScrollCollapse": true,
        "searching": searching,
        "orderMulti": false,
        "pageLength": pageLength,
        'ajax': {
            url: urlData,
            type: 'POST',
            dataType: "json",
            complete: function (data) {
                if (functionName !== undefined) {
                    eval(functionName + "(" + JSON.stringify(data) + ")");
                }
            }
        },
        rowId: rowId,
        columns: columns,
        language: {
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ning&uacute;n dato disponible en esta tabla",
            "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
            "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Buscar:",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "&Uacute;ltimo",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        }
    });
}
/******************FIN DATATABLE******************/

$(window).load(function () {

    //cerrarCargando();

    $("form").on("submit", function (e) {
        //abrirCargando();
    });

    $("ul.nav.navbar-nav:not([class='nav.nav-tabs'])").children("li:not(a:not([href='#']))").on("click", function () {
        //abrirCargando();
    });

    $("ul.nav.nav-tabs").children("li").on("click", function () {
        //cerrarCargando();
    });

    $(".datetimepicker").datetimepicker({
        'format': 'DD-MM-YYYY',
        'allowInputToggle': true,
        locale: 'es'
    });

    $("h4[data-toggle='collapse']").click(function () {
        $(this).children("i.fa-chevron-circle-down,i.fa-chevron-circle-up").toggleClass("fa-chevron-circle-down").toggleClass("fa-chevron-circle-up");
        setTimeout(RedimensionarColumnas, 250);
    });

    $("div[data-toggle='collapse']").click(function () {
        $(this).children("i.fa-chevron-circle-down,i.fa-chevron-circle-up").toggleClass("fa-chevron-circle-down").toggleClass("fa-chevron-circle-up");
        setTimeout(RedimensionarColumnas, 250);
    });

    $("#menu a").click(function () {
        $(this).find("[data-toggle='collapse']").attr("aria-expanded", function (i, attr) {
            alert(2);
            //abrirCargando();
        });
    });

    $("#Documento").on("change", function (event) {
        RedimensionarColumnas();
    });

    RedimensionarColumnas();

    cerrarCargando();
});

function nextTab(elem) {
    $(elem).next().find('a[data-toggle="tab"]').click();
}

function prevTab(elem) {
    $(elem).prev().find('a[data-toggle="tab"]').click();
}

/********************MODAL GENERIC********************/
function modalGeneric(titulo, mensaje, tipoMensaje, funcion) {
    /* tipoMensaje puede contener los valores:
    success
    info
    warning
    danger
    */

    if (funcion === undefined) {
        funcion = "";
    }

    $('#modalGenericTitle').html(titulo);
    $('#modalGenericMensaje').html(mensaje);

    $('#modalGenericHeader').removeClass();

    if (tipoMensaje != "") {
        $('#modalGenericHeader').addClass('modal-header alert-' + tipoMensaje);
    }
    else {
        $('#modalGenericHeader').addClass('modal-header');
    }

    $('#modalGenericCancelar').hide();
    $('#modalGenericAceptar').removeAttr('onclick').text('Aceptar');

    if (funcion != "") {
        $('#modalGenericCancelar').show();
        $('#modalGenericAceptar').attr('onClick', funcion).html("<i class='fa fa-check'></i> Aceptar");
    }

    mostrarModal('modalGeneric');
}

function mostrarError(xhr, status, error) {

    cerrarCargando();

    console.log('Status:' + status + ' - Error: ' + error);

    if (xhr.status === 0) {
        modalGeneric('Informaci&oacute;n', 'No est&aacute; conectado, por favor verifique la red.', '');
    } else if (xhr.status == 404) {
        modalGeneric('Informaci&oacute;n', 'La p&aacutegina solicitada no ha sido encontrada [404]. Por favor, contacte al administrador.', '');
    } else if (xhr.status == 500) {
        modalGeneric('Informaci&oacute;n', 'Error interno de servidor [500]. Por favor, contacte al administrador.', '');
    } else if (status === 'parsererror') {
        modalGeneric('Informaci&oacute;n', 'Error al analizar JSON solicitado. Por favor, contacte al administrador.', '');
    } else if (status === 'timeout') {
        modalGeneric('Informaci&oacute;n', 'Error de tiempo de espera. Por favor, contacte al administrador.', '');
    } else if (status === 'abort') {
        modalGeneric('Informaci&oacute;n', 'Solicitud de Ajax cancelada. Por favor, contacte al administrador.', '');
    } else {
        modalGeneric('Informaci&oacute;n', 'El sistema no puede continuar con la funci&oacute;n requerida. <br>Por favor, contacte al administrador.', '');
    }

    console.log(xhr.responseText);

    /*
    La diferencia entre el parámetro error de jQuery.ajax() y .fail() es que error es un evento ajax y .fail() es una función diferida.
    Por tanto, la función callback definida en error no se ejecutará para solicitudes cross-domain pero si lo hará la definida en .fail().
    */
}

function mostrarModal(nModal) {
    $("#" + nModal).modal();
}
/******************FIN MODAL GENERIC******************/

/********************VALIDACION CAMPOS********************/

function vnumero(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8) return true;
    var patron = /[\d]/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vnronegativo(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8 || tecla == 45) return true;
    var patron = /[\d]/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vnrodecimal(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8) return true;
    var patron = /[.\d]/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vnrodecimalchile(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    var valueInput = e.srcElement.value;
    if (tecla == 0 || tecla == 8) return true;
    var regex = new RegExp("^[0-9]+([,]{0,1})([0-9]+)?$", "g");
    return regex.test(valueInput + String.fromCharCode(tecla));
}
function vnrodecimalnegativo(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8 || tecla == 45) return true;
    var patron = /[.\d]/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vsololetras(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8) return true;
    var patron = /[a-zA-Z\u00E0-\u00FC\u00C0-\u00DC\u00f1\u00d1\s]+/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vsololetrasnumeros(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8) return true;
    var patron = /[a-zA-Z\u00E0-\u00FC\u00C0-\u00DC\u00f1\u00d1\s\d]+/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vletrasnumeros(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8) return true;
    var patron = /[a-zA-Z\u00E0-\u00FC\u00C0-\u00DC\u00f1\u00d1\s\d\_\,\°\.\-\/]+/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vsolorut(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8 || tecla == 45 || tecla == 75 || tecla == 107) return true;
    var patron = /[\d]/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vletrasnumerosmail(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 8 || tecla == 64) return true;
    var patron = /[\w.]/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
function vTextPaste(element) {
    var res = element.value.replace(/[^a-zA-Z\u00E0-\u00FC\u00C0-\u00DC\u00f1\u00d1\s\d\_\,\°\.\$]+/g, '');
    element.value = res;
    return true;
}
function vsololetrasnumerossignonumeralbarralateral(e) {
    var tecla = (document.all) ? e.keyCode : e.which;
    if (tecla == 0 || tecla == 8) return true;
    var patron = /[a-zA-Z\u00E0-\u00FC\u00C0-\u00DC\u00f1\u00d1\s\d\_\,\:\°\.\-\/\#\|\*]+/;
    var te = String.fromCharCode(tecla);
    return patron.test(te);
}
/******************FIN VALIDACION CAMPOS******************/

/********************PNOTIFY********************/
function modalPNotify(titulo, texto, tipo) {

    var stack_modal = {
        "dir1": "down",
        "dir2": "right",
        "modal": true,
        "overlay_close": true
    };

    if (tipo != '' || tipo != null) {
        var opts = {
            title: titulo,
            text: texto,
            addclass: "stack-modal",
            stack: stack_modal
        };
    }
    else {
        var opts = {
            title: titulo,
            text: texto,
            type: tipo,
            addclass: "stack-modal",
            stack: stack_modal
        };
    }

    new PNotify(opts);
}
/******************FIN PNOTIFY******************/

/******************RECORRER TABLA******************/
function recorrerTabla(tabla, tipo, replace) {
    var arreglo = [];

    $("#" + tabla + " tbody tr td input[type=" + tipo + "]").each(function () {

        if ($(this).is(":checked")) {
            if (tipo == "radio") {
                arreglo.push($(this).attr("value"));
            }
            else {
                arreglo.push($(this).attr("id").replace(replace, ""));
            }
        }
    });

    return arreglo.join(',');
}
function desmarcarTabla(tabla) {
    $("#" + tabla + " tbody tr td input[type=radio]").each(function () {

        if ($(this).is(":checked")) {
            $(this).attr("checked", false);
        }
    });

    $("#" + tabla + " tbody tr td input[type=checkbox]").each(function () {

        if ($(this).is(":checked")) {
            $(this).attr("checked", false);
        }
    });
}
/****************FIN RECORRER TABLA****************/

// DateTime (string) a date formato local. Ex: 01/12/2021
function getDateTimeToDate(datetime) {
    var currentTime = new Date(datetime);
    var month = currentTime.getMonth() + 1;
    var day = currentTime.getDate();
    var year = currentTime.getFullYear();
    var date = day.toString().padStart(2, "0") + "/" + month.toString().padStart(2, "0") + "/" + year;
    return date;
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

function sumarDecimales(valor1, valor2, decimales = 3) {
    var suma = (valor1 + valor2);
    return parseFloat(suma.toFixed(decimales));
}

function extensionArchivo(inputDocumento, esTipoOtros) {

    var permitirExtension = true;
    var filesCount = $('#' + inputDocumento).fileinput('getFilesCount');

    if (!esTipoOtros && filesCount > 0) {
        var mimeTypes = $('#' + inputDocumento)[0].files[0].type;
        permitirExtension = (mimeTypes === "application/pdf");
    }

    if (!permitirExtension) {
        mostrarVentanaInformacion("La extensión de archivo no es válido. Sólo se permiten archivos con extensión PDF");
    }

    return permitirExtension;
}

function bytesToMegabytes(bytes) {
    return ((bytes / 1024) / 1024);
}

/**
 * FUNCIONES TRANSFORMACIÓN DE TEXTO (HTML)
 * @param {any} texto
 */
function transformarSignoNumeralListado(texto) {

    var contador = 0;
    var separadorLista = "<ul style='padding-left: 5em;'><li>";

    for (var i = 0; i < texto.length; i++) {
        if (texto[i] === "#") {

            if (i > 0 && contador > 0) {
                separadorLista = "</li><li>";
            }

            texto = texto.substr(0, i).trim() + separadorLista + texto.substr(i + 1).trim();

            contador++;
        }
    }

    if (contador > 0) {
        texto = texto + "</li></ul>";
    }

    return texto;
}

function transformarTexto(texto) {

    texto = texto.replace("/\n/gi", "");

    var i;
    var regExp = "/\*\*[^]+\*\*/gi";
    var matchesHead = texto.match(regExp);

    regExp = "/\|[^]+\|/gi";
    var textoSinHead = texto.replace(matchesHead, '');
    var matchesBody = textoSinHead.match(regExp);

    var textoSobrante = texto.replace(matchesHead, '').replace(matchesBody, '');
    textoSobrante = transformarSignoNumeralListado(textoSobrante);

    var shead = "";
    var headSplit = [];
    if (matchesHead != null) {
        for (i = 0; i < matchesHead.length; i++) {
            var strHead = matchesHead[i];
            shead = shead + strHead.substring(0, strHead.length);
        }
        headSplit = shead.replace("/\*/gi", '').split('|').filter(Boolean);
    }

    var sbody = "";
    var bodySplit = [];
    if (matchesBody != null) {
        for (i = 0; i < matchesBody.length; i++) {
            var strBody = matchesBody[i];
            sbody = sbody + strBody.substring(0, strBody.length);

        }
        bodySplit = sbody.replace("/\*/gi", '').split('|').filter(Boolean);
    }

    var thead = "";
    var tbody = "";
    var ttable = "";

    var theadCount = headSplit.length;

    if (theadCount > 0) {

        thead = "<thead><tr><th><b>" + headSplit.join('</b></th><th><b>') + "</b></th></tr></thead>";

        tbody = "<tbody><tr>";
        bodySplit.forEach(function (text, index) {
            tbody = tbody + "<td>" + text + "</td>";

            if (index > 0 && ((index + 1) % theadCount === 0) && (index + 1) < bodySplit.length) {
                tbody = tbody + "</tr><tr>";
            }
        });
        tbody = tbody + "</tr></tbody>";

        ttable = "<table border=1 width=100%>" + thead + tbody + "</table>";
    }

    if (textoSobrante !== "") {
        textoSobrante = textoSobrante + "<br />";
    }

    var resultado = textoSobrante + ttable;

    return resultado;
}

function eliminarFormatoListado(texto) {
    texto = texto.replace("<ul style='padding-left: 5em;'>", "");
    texto = texto.replace('<ul style="padding-left: 5em;">', "");
    texto = texto.replace('</ul>', "");
    texto = texto.replace(/<\/li>/g, "");
    texto = texto.replace(/<li>/g, "\n#");

    texto = texto.replace(/<thead>/gi, "");
    texto = texto.replace(/<b>/gi, "");
    texto = texto.replace(/<tr><th>/gi, "**");
    texto = texto.replace(/<\/th><th>/gi, "|");
    texto = texto.replace(/<\/th><\/tr>/gi, "**\n");
    texto = texto.replace(/<\/b>/gi, "");
    texto = texto.replace(/<\/thead>/gi, "");

    texto = texto.replace(/<tbody>/gi, "");
    texto = texto.replace(/<tr><td>/gi, "|");
    texto = texto.replace(/<\/td><td>/gi, "|");
    texto = texto.replace(/<\/td><\/tr>/gi, "|\n");
    texto = texto.replace(/<\/tbody>/gi, "");

    texto = texto.replace(/<table border=1 width=100%>/gi, "");
    texto = texto.replace(/<table border='1' width='100%'>/gi, "");
    texto = texto.replace(/<table border="1" width="100%">/gi, "");
    texto = texto.replace(/<\/table>/gi, "\n");

    texto = texto.replace(/<br>/gi, "\n");
    texto = texto.replace(/<br \/>/gi, "\n");

    return texto;
}

function generateStatusAndMessage(status, data = null) {
    let result = { status: status, message: '' };
    if (status == 400) {
        if (data != null) {
            let strBuild = '';
            if (data.errors?.length > 0) {
                for (var i = 0; i < data.errors.length; i++) {
                    strBuild += data.errors[i].toString() + "<br>";
                }
                result.message = strBuild;
            }
        }
    }
    return result;
}

async function downloadDocumentByUrl(url, nombreArchivo) {
    var resp = { status: 0, message: '' };
    await fetch(url, {
        method: 'GET',
        headers: {
            'X-API-Key': '04E01735D88BD234A3C14702E42C30F0'
        }
    }).then(async (response) => {
        if (response.ok) {
            await response.blob().then((blobby) => {
                if (blobby != null) {
                    let anchor = document.createElement("a");
                    document.body.appendChild(anchor);
                    let objectUrl = window.URL.createObjectURL(blobby)
                    anchor.href = objectUrl
                    anchor.download = nombreArchivo
                    anchor.click()
                    window.URL.revokeObjectURL(objectUrl);
                    document.body.removeChild(anchor);
                }
                resp = generateStatusAndMessage(response.status);
            });
        } else if (response.status == 400) {
            await response.json().then((jsonResult) => {
                resp = generateStatusAndMessage(response.status, jsonResult.data);
            });
        } else if (response.status == 500) {
            resp = generateStatusAndMessage(response.status)
        }
    }).catch((e) => {
        resp = generateStatusAndMessage(500);
        console.log(e);
    });
    return resp;
}

function generarListadoHtml(listado) {
    var html = "<ul class='fa-ul'>";
    $.each(listado, function (i, item) {
        html += `<li><i class='fa-li fa fa-angle-right'></i> ${item}</li>`;
    });
    html += "</ul>";
    return html;
}

/*PNotify*/
const typeNoticie = "noticie";
const typeInfo = "info";
const typeSuccess = "success";
const typeError = "error";

function funcionNotificacion(type, title, text) {
    var hide = true;
    if (type == typeError) {
        hide = false;
    }
    new PNotify({
        title: title,
        text: text,
        styling: "bootstrap3",
        delay: 10000,
        type: type,     //Type of the notice. "notice", "info", "success", or "error".
        remove: true,   // Remove the notice's elements from the DOM after it is removed.
        hide: hide,     // After a delay, remove the notice.
        buttons: {
            closer: true,
            sticker: false
        },
    });
}

function formatearFechaUTCToStringDate(fecha) {
    if (fecha != null && fecha != undefined) {
        var splitDate = fecha.split('T')[0].split('-');
        return splitDate[2] + '-' + splitDate[1] + '-' + splitDate[0]
    }
}

function dateTimeToStringDate(fecha) {
    const yyyy = fecha.getFullYear();
    let mm = fecha.getMonth() + 1; // Months start at 0!
    let dd = fecha.getDate();

    if (dd < 10) dd = '0' + dd;
    if (mm < 10) mm = '0' + mm;

    return dd + '-' + mm + '-' + yyyy;
}

/**
 * Función que convierte una fecha formato UTC a Date
 * @param {string} fecha
 */
function getMilisecondDate(fecha) {
    var splitDate = fecha.split('T')[0].split('-');
    var date = new Date(splitDate[0], splitDate[1] - 1, splitDate[2]).getTime().toString();
    return date;
}

/**
 * Función que genera una instancia de Gantt (panel estilo carta Gantt)
 * @param {Array} dataSource
 */
function loadGantt(dataSource) {
    //dataSorce = [
    //    {
    //        name: "",//texto del item,
    //        desc: "",//descripción del item,
    //        values: [ // barras por item
    //            {
    //                from: '',//getMilisecondDate() fecha inicio en milisegundos
    //                to: '', //getMilisecondDate() fecha fin en milisegundos,
    //                label: '',// label string de la barra
    //                desc: '',//"<p><b>" + titulo + "</b><br/> Inicio: " + fechaInicio + "<br/>Fin: " + fecheFin + "</p>",
    //                customClass: ''// "ganttBlue", "ganttGreen", "ganttOrange"
    //            }
    //        ]
    //    }
    //]

    $(".gantt").gantt({
        source: dataSource,
        itemsPerPage: 8,
        scale: "weeks",
        minScale: "days",
        maxScale: "months",
        waitText: "Cargando planificaciones...",
        navigate: "buttons",
        onItemClick: function (data) {
            //alert("Item clicked - show some details");
        },
        onAddClick: function (dt, rowId) {
            //alert("Empty space clicked - add an item!");
        },
        onRender: function () {
            //console.log("chart rendered");
        }
    });
}