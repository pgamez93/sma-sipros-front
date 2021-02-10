var gmarkers = [];

function setearLatitudLongitud(latitud, longitud, divMapa) {
    setearValorDefectoMapa(divMapa);
    añadirPuntoMapa(latitud, longitud, '', "/Images/icon-marker.png", 0);
    cargarMapa();
}

function setearValorDefectoMapa(divMapa) {
    gmarkers = [];
    $('#' + divMapa).empty();

    // searchManager, mapaGeo;
}

function añadirPuntoMapa(latitud, longitud, unidadFiscalizableNombre, iconoMapa, unidadFiscalizableId) {
    var puntoMapa = [];
    puntoMapa.push(parseFloat(latitud.replace(/,/, '.')));
    puntoMapa.push(parseFloat(longitud.replace(/,/, '.')));
    puntoMapa.push(unidadFiscalizableNombre);
    puntoMapa.push(unidadFiscalizableId != 0 ? 'http://www.sma.gob.cl/images/iconos/maker/icon-marker.png' : (iconoMapa == null ? '/Images/icon-marker.png' : iconoMapa));
    puntoMapa.push(unidadFiscalizableId);
    gmarkers.push(puntoMapa);
}

function setCameraMap(arr) {
    var resultCamera = [0, 0];
    if (arr.length >= 1) {
        var lonMin = Math.min.apply(null, arr.map(function (item) {
            return item.lon;
        }));
        var lonMax = Math.max.apply(null, arr.map(function (item) {
            return item.lon;
        }));
        var latMin = Math.min.apply(null, arr.map(function (item) {
            return item.lat;
        }));
        var latMax = Math.max.apply(null, arr.map(function (item) {
            return item.lat;
        }));
        resultCamera = [lonMin, latMin, lonMax, latMax];
    }
    return resultCamera;
}

function inicializarAzureMap(idMapa) {
    let mapa;
    mapa = new atlas.Map(idMapa, {
        center: [-70.65530508756638, -33.44013046984926],
        // zoom: 4,
        language: 'es-MX',
        showFeedbackLink: false,
        showLogo: false,
        renderWorldCopies: false,
        view: 'Auto',
        authOptions: {
            authType: 'subscriptionKey',
            // AppSetting variable set en View/Shared/_Layout
            subscriptionKey: keyAzureMap,
        }
    });
    return mapa;
}

function cargarMapa() {
    var map, datasource;
    var animation;
    var idMapa = "mapa-georreferencia";
    if ($('#map-simple-desktop').is(":visible")) {
        idMapa = "map-simple-desktop";

    } else if ($('#mapa-expediente-denuncia').is(":visible")) {
        idMapa = "mapa-expediente-denuncia";

    } else if ($('#mapa-expediente-proceso-sancion').is(":visible")) {
        idMapa = "mapa-expediente-proceso-sancion";

    } else if ($('#mapa-expediente-medida-provisional').is(":visible")) {
        idMapa = "mapa-expediente-medida-provisional";

    }
    //else if ($('#mapa').is(":visible")) {
    //    idMapa = "mapa";
    //}

    //------------------------------------------------------------------
    if (gmarkers.length == 0) return;
    
    //Initialize a map instance.
    map = inicializarAzureMap(idMapa);

    //Wait until the map resources are ready.
    map.events.add('ready', function () {
        var popup = new atlas.Popup();
        // Agrega controles al map
        map.controls.add([
        new atlas.control.ZoomControl(),
        new atlas.control.CompassControl()
        ], {
            position: "top-right"
        });
        
        // ------------------------------Animado--------------------------------------
        // If animations are already loaded, play them.
        if (animation) {
            animation.reset();
            animation.play();
        } else {
            var markers = [];
            var arreglo = [];
            if (gmarkers.length >= 1) {
                for (i = 0; i < gmarkers.length; i++) {
                    if (gmarkers[i][0] !== null && gmarkers[i][1] !== null) {
                        var lat = gmarkers[i][0];
                        var lon = gmarkers[i][1];
                        var titulo = gmarkers[i][2];
                        var marker = new atlas.HtmlMarker({
                            text: 'UF',
                            position: [lon, lat]
                        });
                        marker.properties = { title: titulo };
                        markers.push(marker);
                        // var posicion = [lon, lat];
                        arreglo.push({ lon: lon, lat: lat });

                        map.events.add('click', marker, function (e) {
                            var m = e.target;
                            var p = m.properties;
                            popup.setOptions({
                                content: `<div style="padding:12px;">${p.title}</div>`,
                                position: m.getOptions().position,
                                pixelOffset: [0, -18]
                            });
                            popup.open(map);
                        });
                    }
                }
            } else {
                $('#'+idMapa).html('<div style="text-align: center;"><img src="../../Images/mapa_no_disponible.png" /></div>');
            }
            if (markers.length >= 1) {
                animation = atlas.animations.dropMarkers(markers, map, null, { easing: 'easeOutBounce', duration: 1000, autoPlay: true });
                var boundsCoord = setCameraMap(arreglo);
                map.setCamera({
                    bounds: boundsCoord,
                    maxZoom: 10,
                    padding: 60
                });
            }
        }
    });
}

function cargarMapaModal(idMapa, data) {
    let mapaMod, datasource;
    var popups = [];
    if (mapaMod != null) {
        mapaMod.dispose();
    }
    mapaMod = inicializarAzureMap(idMapa);
    let popup = new atlas.Popup();
    mapaMod.events.add('ready', function () {
        
        // Agrega controles al map
        mapaMod.controls.add([
        new atlas.control.ZoomControl(),
        new atlas.control.CompassControl()
        ], {
            position: "top-right"
        });

        datasource = new atlas.source.DataSource();
        mapaMod.sources.add(datasource);
        // ------------------------------Animado--------------------------------------
        // If animations are already loaded, play them.
        let animation;
        if (animation) {
            animation.play();
        } else {
            let markers = [];
            let arreglo = [];
            mapaMod.popups.clear();
            if (data.length >= 1) {
                for (i = 0; i < data.length; i++) {
                    if (data[i].Latitud !== null && data[i].Longitud !== null) {
                        let lat = data[i].Latitud;
                        let lon = data[i].Longitud;
                        let titulo = data[i].Nombre;
                        let marker = new atlas.HtmlMarker({
                            text: 'UF',
                            position: [lon, lat]
                        });
                        marker.properties = { title: titulo };
                        markers.push(marker);
                        // var posicion = [lon, lat];
                        arreglo.push({ lon: lon, lat: lat });

                        mapaMod.events.add('click', marker, function (e) {
                            let m = e.target;
                            let p = m.properties;
                            // console.log('click', marker);
                            popup.setOptions({
                                content: `<div style="padding:10px;">${p.title}</div>`,
                                position: m.getOptions().position,
                                pixelOffset: [0, -35]
                            });
                            popup.open(mapaMod);
                        });
                    }
                }
                // mapaMod.popups.add(popups);
                
            } else {
                $('#' + idMapa).html('<div style="text-align: center;"><img src="../../Images/mapa_no_disponible.png" /></div>');
            }
            if (markers.length >= 1) {
                animation = atlas.animations.dropMarkers(markers, mapaMod, null, { easing: 'easeOutBounce', duration: 1000, autoPlay: true });
                var boundsCoord = setCameraMap(arreglo);
                mapaMod.setCamera({
                    bounds: boundsCoord,
                    maxZoom: 10,
                    padding: 60
                });
            }
        }
    });
}