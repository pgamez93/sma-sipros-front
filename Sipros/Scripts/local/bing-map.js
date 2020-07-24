
var gmarkers = [];

function setearLatitudLongitud(latitud, longitud, divMapa) {
    setearValorDefectoMapa(divMapa);
    añadirPuntoMapa(latitud, longitud, '', "/Images/icon-marker.png", 0);
    cargarMapa(divMapa);
}

function setearValorDefectoMapa(divMapa) {
    gmarkers = [];
    $('#' + divMapa).empty();

    searchManager, mapaGeo;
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


var infobox;
function cargarMapa() {

    var idMapa = "mapa-georreferencia";
    if ($('#map-simple-desktop').is(":visible")) {
        idMapa = "map-simple-desktop";

    } else if ($('#mapa-expediente-denuncia').is(":visible")) {
        idMapa = "mapa-expediente-denuncia";

    } else if ($('#mapa-expediente-proceso-sancion').is(":visible")) {
        idMapa = "mapa-expediente-proceso-sancion";

    } else if ($('#mapa-expediente-medida-provisional').is(":visible")) {
        idMapa = "mapa-expediente-medida-provisional";

    } else if ($('#mapa').is(":visible")) {
        idMapa = "mapa";
    }


    if (gmarkers.length == 0) return;

   

    var map = new Microsoft.Maps.Map(document.getElementById(idMapa), {
        center: new Microsoft.Maps.Location(-33.44013046984926, -70.65530508756638),
        showLocateMeButton: false,
        showMapTypeSelector: false,
        enableClickableLogo: false,

    });

    Microsoft.Maps.loadModule('Microsoft.Maps.AutoSuggest', function () {
        var options = {
            maxResults: 4,
            map: map
        };
        var manager = new Microsoft.Maps.AutosuggestManager(options);
        manager.attachAutosuggest('#txtUbicacion', '#divTxtUbicacion', selectedSuggestion);
    });
    //Create an infobox at the center of the map but don't show it.
    infobox = new Microsoft.Maps.Infobox(map.getCenter(), {
        visible: false
    });

    //Assign the infobox to a map instance.
    infobox.setMap(map);

    if (gmarkers.length >= 1) {

        var pushpins = [];
        var locs = [];
        for (i = 0; i < gmarkers.length; i++) {
            if (gmarkers[i][1] !== "" && gmarkers[i][2] !== "") {
                lat = gmarkers[i][0];
                lon = gmarkers[i][1];

                var pin = new Microsoft.Maps.Pushpin({ latitude: lat, longitude: lon, altitude: 0, altitudeReference: -1 },
                    { icon: gmarkers[i][3] });

                //Store some metadata with the pushpin.
                pin.metadata = {
                    title: gmarkers[i][2],
                    center: map.getCenter()
                };

                //Add a click event handler to the pushpin.
                Microsoft.Maps.Events.addHandler(pin, 'click', pushpinClicked);
                map.entities.push(pin);

                locs.push(pin.getLocation());
            }
        }


        if (locs != undefined && locs.length > 1) {
            map.setView({
                bounds: Microsoft.Maps.LocationRect.fromLocations(locs)
            });
        } else if (locs.length == 1) {
            map.setView({
                center: locs[0],
                zoom: 8
            });
        }

    } else {
        $('.mapa-expediente').parent().append('<div style="text-align: center;"><img src="../../Images/mapa_no_disponible.png" /></div>');
        $('.mapa-expediente').remove();
    }

}

function pushpinClicked(e) {
    //Make sure the infobox has metadata to display.
    if (e.target.metadata) {
        //Set the infobox options with the metadata of the pushpin.
        infobox.setOptions({
            location: e.target.getLocation(),
            title: e.target.metadata.title,
            description: e.target.metadata.description,
            visible: true
        });
    }
}



var searchManager, mapaGeo;
function obtenerLatitudLongitud(ddlRegion,ddlComuna, txtUbicacion, txtLatitud, txtLongitud, divMapa) {
    $('#' + divMapa).empty();
    mapaGeo = null;
    mapaGeo = new Microsoft.Maps.Map('#' + divMapa, {
        draggable: true,
        //Hide the default navigation bar.
        showLocateMeButton: false,
        showMapTypeSelector: false,
        enableClickableLogo: false,
    });

    var query = $('#' + ddlComuna + ' option:selected').text()+', '+$('#' + ddlRegion + ' option:selected').text()+', República de Chile';
    geocodeQuery(query);
}


function geocodeQuery(query) {
    Microsoft.Maps.loadModule('Microsoft.Maps.Search', function () {
        var searchManager = new Microsoft.Maps.Search.SearchManager(mapaGeo);
        var searchRequest = {
            where: query,
            callback: function (r) {
                //Add the first result to the map and zoom into it.
                if (r && r.results && r.results.length >= 1) {
                    var locs = [];
                    var pin = new Microsoft.Maps.Pushpin(r.results[0].location, {
                        draggable: true,
                        icon: "/Images/icon-marker.png"
                    });

                    Microsoft.Maps.Events.addHandler(pin, 'dragend', function (e) { setTextLocation(e); });

                    for (var i = 0; i < r.results.length; i++) {
                        //Create a pushpin for each result. 
                        // add event dragg location
                        locs.push(r.results[i].location);
                    }
                    //Add the pins to the map
                    mapaGeo.entities.push(pin);
                    mapaGeo.setView({ bounds: r.results[0].bestView });
                    // Pintando valores.
                    document.getElementById('txtLatitud').value = r.results[0].location.latitude;
                    document.getElementById('txtLongitud').value = r.results[0].location.longitude;
                    findNameByLocation(r.results[0].location);
                }
            },
            errorCallback: function (e) {
                //If there is an error, alert the user about it.
                mostrarVentanaInformacion('No se encontraron resultados. Debe ingresar los valores manualmente (Ubicación, latitud, longitud).');
            }
        };

        //Make the geocode request.
        searchManager.geocode(searchRequest);
    });
}
function setTextLocation(event) {
    var location = event.target.getLocation();
    document.getElementById('txtLatitud').value = location.latitude;
    document.getElementById('txtLongitud').value = location.longitude;
    findNameByLocation(location);
}



function findNameByLocation(location) {
    //If search manager is not defined, load the search module.
    //Create an instance of the search manager and call the reverseGeocode function again.
    Microsoft.Maps.loadModule('Microsoft.Maps.Search', function () {
        searchManager = new Microsoft.Maps.Search.SearchManager(mapaGeo);
        //findNameByLocation(location);
    });
    var searchRequest = {
        location: location,
        callback: function (r) {
            //Tell the user the name of the result.
            document.getElementById('txtUbicacion').value = r.name;
        },
        errorCallback: function (e) {
            //If there is an error, alert the user about it.
            document.getElementById('txtUbicacion').value = "Ubicación no encontrada.";
        }
    };
    //Make the reverse geocode request.
    searchManager.reverseGeocode(searchRequest);
}

function selectedSuggestion(suggestionResult) {
    mapaGeo = new Microsoft.Maps.Map('#mapa-georreferencia', {
        draggable: true,
        //Hide the default navigation bar.
        showLocateMeButton: false,
        showMapTypeSelector: false,
        enableClickableLogo: false,
    });
    mapaGeo.setView({ bounds: suggestionResult.bestView });
    var pushpin = new Microsoft.Maps.Pushpin(suggestionResult.location,
        {
            draggable: true,
            icon: "/Images/icon-marker.png"

        });
    mapaGeo.entities.push(pushpin);

    document.getElementById('txtLatitud').value = suggestionResult.location.latitude;
    document.getElementById('txtLongitud').value = suggestionResult.location.longitude;

    findNameByLocation(suggestionResult.location);
}
