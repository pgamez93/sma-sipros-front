
var gmarkers = [];
//var map = null;

function setearLatitudLongitud(latitud, longitud, divMapa) {
    console.log('setearLatitudLongitud ---> latitud = ' + latitud + ' // longitud = ' + longitud + 'divMapa = ' + divMapa);
    setearValorDefectoMapa(divMapa);
    añadirPuntoMapa(latitud, longitud, '', "/Images/icon-marker.png", 0);
    cargarMapa(divMapa);
}

function setearValorDefectoMapa(divMapa) {
    console.log('setearValorDefectoMapa --> ' + divMapa);
    gmarkers = [];
    $('#' + divMapa).empty();
}

function añadirPuntoMapa(latitud, longitud, unidadFiscalizableNombre, iconoMapa, unidadFiscalizableId) {
    console.log('añadirPuntoMapa -> latitud ->' + latitud + '//longitud ->' + longitud + '//unidadFiscalizableNombre ->' + unidadFiscalizableNombre + '//iconoMapa->' + iconoMapa + '// unidadFiscalizableId -> ' + unidadFiscalizableId);

    var puntoMapa = [];
    puntoMapa.push(parseFloat(latitud.replace(/,/, '.')));
    puntoMapa.push(parseFloat(longitud.replace(/,/, '.')));
    puntoMapa.push(unidadFiscalizableNombre);
    puntoMapa.push(unidadFiscalizableId != 0 ? 'http://www.sma.gob.cl/images/iconos/maker/icon-marker.png' : (iconoMapa == null ? '/Images/icon-marker.png' : iconoMapa));
    puntoMapa.push(unidadFiscalizableId);
    gmarkers.push(puntoMapa);
}


function testMethod (){
    console.log('test load script maps ' + gmarkers.length);
}

var infobox;
function cargarMapa() {

    console.log('cargar mapa de mierda');
    var idMapa = "mapa-georreferencia";
    if ($('#map-simple-desktop').is(":visible")) {
        idMapa = "map-simple-desktop";
    } else if ($('#mapa-expediente-denuncia').is(":visible")) {
        idMapa = "mapa-expediente-denuncia";
    }

    if (gmarkers.length == 0) return;
        
    var map = new Microsoft.Maps.Map(document.getElementById(idMapa), {
        center: new Microsoft.Maps.Location(-33.44013046984926, -70.65530508756638),
        showLocateMeButton: false,
        showMapTypeSelector: false,
        enableClickableLogo: false,
        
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
        } else if(locs.length == 1) {
            map.setView({
                center: locs[0],
                zoom: 8
            });
        }

    }else {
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
function obtenerLatitudLongitud(ddlComuna, txtUbicacion, txtLatitud, txtLongitud, divMapa) {
    mapaGeo = new Microsoft.Maps.Map('#' + divMapa, {
        draggable: true,
        //Hide the default navigation bar.
        showLocateMeButton: false,
        showMapTypeSelector: false,
        enableClickableLogo: false,
    });

    //Make a request to geocode New York, NY.
    geocodeQuery($('#' + ddlComuna + ' option:selected').text() + ', CL');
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
                    //Determine a bounding box to best view the results.
                    var bounds;
                    if (r.results.length == 1) {
                        bounds = r.results[0].bestView;
                    } else {
                        //Use the locations from the results to calculate a bounding box.
                        bounds = Microsoft.Maps.LocationRect.fromLocations(locs);
                    }
                    mapaGeo.setView({ bounds: bounds});
                }
            },
            errorCallback: function (e) {
                //If there is an error, alert the user about it.
                alert("No se encontraron resultados.");
            }
        };

        //Make the geocode request.
        searchManager.geocode(searchRequest);
    });
}
function setTextLocation(event) {
    var location = event.target.getLocation();
    var lat = location.latitude;
    var lon = location.longitude;
    document.getElementById('txtLatitud').value = location.latitude;
    document.getElementById('txtLongitud').value = lon;
    findNameByLocation(location);
}



function findNameByLocation(location) {
    //If search manager is not defined, load the search module.
    if (!searchManager) {
        //Create an instance of the search manager and call the reverseGeocode function again.
        Microsoft.Maps.loadModule('Microsoft.Maps.Search', function () {
            searchManager = new Microsoft.Maps.Search.SearchManager(mapaGeo);
            findNameByLocation(location);
        });
    } else {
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
}
