var gmarkers = [];

function obtenerIconoMarcador(urlIconoMapa) {
    var image = new google.maps.MarkerImage(((urlIconoMapa === null || urlIconoMapa === "") ? urlIconMaker : urlIconoMapa),
        new google.maps.Size(58, 45),
        new google.maps.Point(0, 0),
        new google.maps.Point(15, 45));
    return image;
}

function añadirPuntoMapa(latitud, longitud, unidadFiscalizableNombre, iconoMapa, unidadFiscalizableId) {
    var puntoMapa = [];
    puntoMapa.push(parseFloat(latitud.replace(/,/, '.')));
    puntoMapa.push(parseFloat(longitud.replace(/,/, '.')));
    puntoMapa.push(unidadFiscalizableNombre);
    puntoMapa.push(iconoMapa);
    puntoMapa.push(unidadFiscalizableId);
    gmarkers.push(puntoMapa);
}

function nombrePunto(nombre) {
    return ("<div><b>" + nombre.toUpperCase() + "</b></div>");
}

function setearValorDefectoMapa(divMapa) {
    gmarkers = [];
    $('#' + divMapa).empty();
}

function cargarMapa(divMapa) {
    var marker, punto;
    var mapa = new google.maps.Map(document.getElementById(divMapa), {
        zoom: 15,
        center: new google.maps.LatLng(-33.44013046984926, -70.65530508756638),
        mapTypeId: google.maps.MapTypeId.ROADMAP
    });
    var infowindow = new google.maps.InfoWindow();
    var latlngbounds = new google.maps.LatLngBounds();
    if (gmarkers.length > 1) {
        for (var i = 0; i < gmarkers.length; i++) {
            if (gmarkers[i][0] !== "" && gmarkers[i][1] !== "") {
                punto = new google.maps.LatLng(gmarkers[i][0], gmarkers[i][1]);
                latlngbounds.extend(punto);
                marker = new google.maps.Marker({
                    position: punto,
                    icon: obtenerIconoMarcador(gmarkers[i][3]),
                    animation: google.maps.Animation.DROP,
                    buborek: nombrePunto(gmarkers[i][2])
                });
                marker.addListener('click', function (e) {
                    infowindow.setContent(this.buborek);
                    infowindow.open(mapa, this);
                });
                google.maps.event.addListener(mapa, 'click', function () {
                    infowindow.close();
                });
                latlngbounds.extend(punto);
                marker.setMap(mapa);
            }
        }
        mapa.setCenter(latlngbounds.getCenter());
        mapa.fitBounds(latlngbounds);
        mapa.setZoom(10);
    } else {
        if (gmarkers.length === 1 && gmarkers[0][0] !== "" && gmarkers[0][1] !== "") {
            punto = new google.maps.LatLng(gmarkers[0][0], gmarkers[0][1]);
            marker = new google.maps.Marker({
                position: punto,
                icon: obtenerIconoMarcador(gmarkers[0][3]),
                animation: google.maps.Animation.DROP,
                buborek: nombrePunto(gmarkers[0][2])
            });
            marker.addListener('click', function (e) {
                infowindow.setContent(this.buborek);
                infowindow.open(mapa, this);
            });
            google.maps.event.addListener(mapa, 'click', function () {
                infowindow.close();
            });
            marker.setMap(mapa);
            mapa.setCenter(punto);
        }
    }
}

function setearLatitudLongitud(latitud, longitud, divMapa) {
    setearValorDefectoMapa(divMapa);
    añadirPuntoMapa(latitud, longitud, '', "../Images/icon-marker.png", 0);
    cargarMapa(divMapa);
}

function obtenerLatitudLongitud(ddlComuna, txtUbicacion, txtLatitud, txtLongitud, divMapa) {
    if (isNaN(parseInt($('#' + ddlComuna).val()))) {
        setearValorDefectoMapa(divMapa);
        cargarMapa(divMapa);
    } else {
        var address = $('#' + ddlComuna + ' option:selected').text() + ', Chile';
        var geocoder = new google.maps.Geocoder();
        geocoder.geocode({ 'address': address }, function (results, status) {
            if (status == google.maps.GeocoderStatus.OK) {
                try {
                    if (results[0].address_components[3] != null) {
                        $('#' + txtUbicacion).val(results[0].address_components[1].long_name + ', ' + results[0].address_components[2].long_name + ', ' + results[0].address_components[3].long_name);
                    } else if (results[0].address_components[2] != null) {
                        $('#' + txtUbicacion).val(results[0].address_components[1].long_name + ', ' + results[0].address_components[2].long_name);
                    } else if (results[0].address_components[1] != null) {
                        $('#' + txtUbicacion).val(results[0].address_components[1].long_name);
                    }
                    $('#' + txtLatitud).val(results[0].geometry.location.lat());
                    $('#' + txtLongitud).val(results[0].geometry.location.lng());
                    setearLatitudLongitud($('#' + txtLatitud).val(), $('#' + txtLongitud).val(), divMapa);
                } catch (e) {
                    $('#' + txtUbicacion).val('');
                    $('#' + txtLatitud).val('');
                    $('#' + txtLongitud).val('');
                }
            }
        });
    }
}