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
    console.log('add punto');
    var puntoMapa = [];
    puntoMapa.push(parseFloat(latitud.replace(/,/, '.')));
    puntoMapa.push(parseFloat(longitud.replace(/,/, '.')));
    puntoMapa.push(unidadFiscalizableNombre);
    puntoMapa.push(unidadFiscalizableId != 0 ? 'http://www.sma.gob.cl/images/iconos/maker/icon-marker.png' : (iconoMapa == null ? '/Images/icon-marker.png' : iconoMapa));
    puntoMapa.push(unidadFiscalizableId);
    gmarkers.push(puntoMapa);
}

function getBoundsMarkers(arr) {
    var resultBounds = [0, 0];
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
        resultBounds = [lonMin, latMin, lonMax, latMax];
    }
    return resultBounds;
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

function setCameraMap(markers, boundsCoord) {
    let objCamera = {};
    if (markers.length == 1) {
        objCamera = { center: markers[0].getOptions().position, zoom: 10 };
    } else if (markers.length > 1) {
        objCamera = { bounds: boundsCoord, padding: 60 };
    }
    return objCamera;
}

function cargarMapa() {
    console.log('cargamap');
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
    else if ($('#mapa').is(":visible")) {
        idMapa = "mapa";
    }

    //------------------------------------------------------------------
    if (gmarkers.length == 0) return;
    
    if (map != null) {
        map.dispose();
    }
    //Inicializar instancia del Map.
    map = inicializarAzureMap(idMapa);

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
                        arreglo.push({ lon: lon, lat: lat });

                        map.events.add('click', marker, function (e) {
                            var m = e.target;
                            var p = m.properties;
                            popup.setOptions({
                                content: `<div style="padding:12px;">${p.title}</div>`,
                                position: m.getOptions().position,
                                pixelOffset: [0, -35]
                            });
                            popup.open(map);
                        });
                    }
                }
                if (markers.length >= 1) {
                    animation = atlas.animations.dropMarkers(markers, map, null, { easing: 'easeOutBounce', duration: 1000, autoPlay: true });
                    let boundsCoord = getBoundsMarkers(arreglo);
                    let cameraOptions = setCameraMap(markers, boundsCoord);
                    map.setCamera(cameraOptions);
                }
            } else {
                $('#'+idMapa).html('<div style="text-align: center;"><img src="../../Images/mapa_no_disponible.png" /></div>');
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
    //Inicializar instancia del Map.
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
            let arreglo = []; // arreglo de coord para generar un bound y centrar el mapa en los markers
            mapaMod.popups.clear();
            if (data.length >= 1) {
                for (i = 0; i < data.length; i++) {
                    // A diff de cargarMapa(), valido 'data', que entra como param.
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
                        arreglo.push({ lon: lon, lat: lat });

                        mapaMod.events.add('click', marker, function (e) {
                            let m = e.target;
                            let p = m.properties;
                            popup.setOptions({
                                content: `<div style="padding:10px;">${p.title}</div>`,
                                position: m.getOptions().position,
                                pixelOffset: [0, -35]
                            });
                            popup.open(mapaMod);
                        });
                    }
                }
                if (markers.length >= 1) {
                    animation = atlas.animations.dropMarkers(markers, mapaMod, null, { easing: 'easeOutBounce', duration: 1000, autoPlay: true });
                    let boundsCoord = getBoundsMarkers(arreglo);
                    let cameraOptions = setCameraMap(markers, boundsCoord);
                    mapaMod.setCamera(cameraOptions);
                }
            } else {
                $('#' + idMapa).html('<div style="text-align: center;"><img src="../../Images/mapa_no_disponible.png" /></div>');
            }
        }
    });
}