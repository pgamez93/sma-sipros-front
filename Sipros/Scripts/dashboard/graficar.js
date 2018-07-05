////////////**********************Creación de Gráficas *****************************/////////////////////////

//La lectura de los datos de los archivos json
var loadcsv=d3.dsv(",", "text/plain; charset=windows-1252");

queue()
    .defer(loadcsv("datos_sipros.csv").get)
    .defer(d3.json, "Scripts/geojson/lim2.json")
    .await(grafica);

 
///////////////**********Función para Graficar**********/////////////////////////
function grafica(error, datosJson,limRegion){

     //***************** Definición de los colores y tamaño****************************//
    // variables para guardar el ancho de las cajas blancas (columnas del boostrap)
    var width=document.getElementById('columna3').offsetWidth-30; // ancho por año
    var widthmap=document.getElementById('columna2').offsetWidth-30; //ancho ubicación del mapa
    var heightmap=773; //alto para la ubicación del mapa
    var width3=document.getElementById('columna3').offsetWidth-30; //ancho por región, comuna
    var width2=document.getElementById('columna1').offsetWidth-30;
    


    // Variables adicionales para el ancho de las filas, cantidad y  degradado de los colores
    // colores para la variable por región y denuncias por comuna.
    var height=357; // alto de la variable por región y de la variable por comuna.
    var gap = 2;
    var count = 17;
    var spaceForScales = 30;

    //******************************** Colores***************************//
    // color para el elemento no seleccionado en el mapa 
    var color_noselect="#ccc";
    // degradado manual de los colores para la variable por región y comuna
    var degradadocolores=["#5E9ED6"];
    var colorbarra=["#5E9ED6"];
    // color mapa selección y no selección.
    var colormap=[color_noselect,"#5E9ED6"]; //primer color corresponde al de selección y el otro gris.

    //  variable para la dimension del mapa (centrar).
    var scale=1;
    var offset=[0,0]
    var projection=d3.geo.mercator().scale(scale).translate(offset)
    var path=d3.geo.path().projection(projection);
    var b  = path.bounds(limRegion),
        s = 1. / Math.max((b[1][0] - b[0][0]) / widthmap, (b[1][1] - b[0][1]) / heightmap),
        t = [(widthmap - s * (b[1][0] + b[0][0])) / 2, (heightmap - s * (b[1][1] + b[0][1])) / 2];              
    projection.scale(s).translate(t);

    
   //**********************************Definición de funciones extras *****************************************/


    //Función para hacer el ancho responsive de cada uno de los gráficos. 
    //Responsive los diagramas ante las diferentes pantallas.

    window.onresize = function(event) {
        var newWidth = document.getElementById('columna1').offsetWidth-30;
        barraxaño.width(newWidth)
        tabla_resumen.width(newWidth);

        var newWidth2 = document.getElementById('columna4').offsetWidth-30;
        tabla_resumen_pdc.width(newWidth2);

        var newWidth3 =document.getElementById('columna3').offsetWidth-30;
        barraxregion.width(newWidth3);
        barraxcomuna.width(newWidth3);
        barraxcategoria.width(newWidth3);
        barraxsubcategoria.width(newWidth3);

        var newWidthmap = document.getElementById('columna2').offsetWidth-30;
        var newHeightmap =773;
        CLChart.width(newWidthmap);
        CLChart.height(newHeightmap);
        var  s = 1. / Math.max((b[1][0] - b[0][0]) / newWidthmap, (b[1][1] - b[0][1]) / newHeightmap),
        t = [(newWidthmap - s * (b[1][0] + b[0][0])) / 2, (newHeightmap - s * (b[1][1] + b[0][1])) / 2];

        // Update para la projección del mapa.
        projection.scale(s).translate(t);

        dc.renderAll();
    };

    // función en caso de que no hayan datos o se haga mala la selección
     function nodatos(chart) {
      var haydatos = (chart.data() === 0);
      if (haydatos){
       alert("No hay datos para su selección, click en 'Aceptar' para que la página sea recargada");
       dc.filterAll(); 
       dc.redrawAll();
       $("#colregion").show();
       $("#colcomuna").hide();
       $("#colcategoria").show();
       $("#colsubcat").hide();
    }}

    // Ajuste para el reset no haga conflicto con el resto de las gráficas    
    $("#reset").click(function() {
        dc.filterAll();
        //dc.redrawAll();
        dc.renderAll();
        $("#colregion").show();
        $("#colcomuna").hide();
        $("#colcategoria").show();
        $("#colsubcat").hide();
    });
    
    // Funciones  Filtros
    function filtro_barras(grupo) {
        return {
            all:function () {
                return grupo.all().filter(function(d) {
                    return d.value.exceptionCount !== 0;
                    });
            }
        };
    }
    
    function Tops(grupo) {
    return {
        all: function () {
            return grupo.top(16);
            }
        };
    }

    
    function reflect_filters(targets) {
            var recursionGuard = false;
            if(!Array.isArray(targets))
                targets = [targets];
            return function(chart) {
                if(recursionGuard)
                    return;
                recursionGuard = true;
                targets.forEach(function(target) {
                    target.replaceFilter(chart.filters() ? [chart.filters()] : null);
                });
                recursionGuard = false;
            }
        }
    
    function remove_empty_bins(source_group) {
        function non_zero_pred(d) {
            return Math.abs(d.value.exceptionCount) > 0.0001;
        }
        return {
        top: function(n) {
        return source_group.top(Infinity).filter(non_zero_pred).slice(0, n);
        }
    };
}
//*Para la fecha */
    n =  new Date();
    y = n.getFullYear();
    m = n.getMonth() + 1;
    d = n.getDate();
    document.getElementById("date").innerHTML = d + "-" + m + "-" + y+ ' a las 5 a.m.';

    
      

    //******** Incorporación de los datos json a una variable *****/
    var datosProjects=datosJson;
    
    // creación de una instancia crossfilter
     var ndx= crossfilter(datosProjects);


    //*************************** Dimensiones **********************// 
     var roldim = ndx.dimension(function(d){return d["Rol"];});
     var anoindim = ndx.dimension(function(d){return d["AñoInicioProc"]});
     var unidadfisiddim=ndx.dimension(function(d){return d['UnidadFiscalizableId']})
     var estadopdcdim=ndx.dimension(function(d){return d['EstadoAprobacionPdC']})
     var estadodim=ndx.dimension(function(d){return d['EstadoProcesoSancionInterno']})
     var regiondim = ndx.dimension(function(d){return d["Región"];});
     var regiondim2= ndx.dimension(function(d){return d["Región"];});
     var regiondimmap=ndx.dimension(function(d){return d["Región"];}); 
     var comunadim = ndx.dimension(function(d){return d["Comuna"] ;});
     var comunadim2 = ndx.dimension(function(d){return d["Comuna"].trim();});
     var subcategoriadim = ndx.dimension(function(d){return d["Subcategoría"];});
     var subcategoriadim2 = ndx.dimension(function(d){return d["Subcategoría"].trim();});
     var categoriadim = ndx.dimension(function(d){return d["Categoría"];});
     var categoriadim2= ndx.dimension(function(d){return d["Categoría"];});
     
     var reducerbyrol=reductio().exception(function(d){return d["Rol"];}).exceptionCount(true);
     var reducerbyufid=reductio().exception(function(d){return d['UnidadFiscalizableId'];}).exceptionCount(true);
     var reducerbyrol_uf=reductio();
     reducerbyrol_uf.value("nrol").exception(function(d){return d["Rol"];}).exceptionCount(true);
     reducerbyrol_uf.value("nuf").exception(function(d){return d['UnidadFiscalizableId'];}).exceptionCount(true);

     var reducerpdcbyrol=reductio().filter(function(d){return d["EstadoAprobacionPdC"]!=='No presenta PdC'}).exception(function(d){return d["Rol"];}).exceptionCount(true);

    //*************************** Grupos  ***************************//
    // se definen los grupos
      var all=ndx.groupAll();
      reducerbyrol(all);

      var numxuf=unidadfisiddim.groupAll().reduceCount();
      reducerbyufid(numxuf);

      var numxrol=roldim.group();
      reducerbyrol(numxrol);
      var total=numxrol.size();

      var numxanoin=anoindim.group();
      reducerbyrol(numxanoin);

      var numxregion=regiondim.group();
      reducerbyrol_uf(numxregion);

      var numxregionm=regiondimmap.group();
      reducerbyrol_uf(numxregionm);
    
      var numxregion2=regiondim2.group();
     
      var numxregionall=regiondim2.groupAll().reduceCount();
      reducerbyrol(numxregionall);
    
      var numxcomunaall=comunadim.groupAll().reduceCount();
      reducerbyrol(numxcomunaall);
    
      var numxcomuna=comunadim.group();
      reducerbyrol(numxcomuna).order(function(d){return d.exceptionCount});
    
      var numxcomuna2=comunadim2.group();

      var numxcategoria=categoriadim.group();
    
      var numxcategoria2=categoriadim2.group();
    
      var numxcategoriall=categoriadim2.groupAll().reduceCount();
      reducerbyrol(numxcategoriall);

      var numxcategoria2g=categoriadim2.group();
      reducerbyrol(numxcategoria2g);

      var numxsubcategoriall=subcategoriadim.groupAll().reduceCount();
      reducerbyrol(numxsubcategoriall);
    
      var numxsubcat=subcategoriadim.group();
      reducerbyrol(numxsubcat).order(function(d){return d.exceptionCount});
    
      var numxsubcat2=subcategoriadim2.group();

      var numxestado=estadodim.group();
      reducerbyrol(numxestado);

      var numxestadopdc=estadopdcdim.group();
      reducerpdcbyrol(numxestadopdc);
      
      //grupos adicionales
      var top16comuna=Tops(numxcomuna);
      var top16nonull=filtro_barras(top16comuna);

      var top16subc=Tops(numxsubcat);
      var top16nonullsubc=filtro_barras(top16subc);

 


 //************************* Graficas ***********************************//   
     // variables para guardar el ancho de las cajas blancas (columnas chart-wrapper)
     var width=document.getElementById('columna1').offsetWidth-30;
     var widthmap=document.getElementById('columna2').offsetWidth-30;
     var heightmap=773;
     var width3=document.getElementById('columna3').offsetWidth-30;
     var width2=document.getElementById('columna4').offsetWidth-30;

    // Barra por año.
    var barraxaño = dc.barChart("#barra-año");
    barraxaño
    .width(width)
    .height(250)
    .margins({top: 15, left: 0, right: 10, bottom: 20})
    .dimension(anoindim)
    .group(numxanoin)
    .valueAccessor(function(d){return d.value.exceptionCount})
    .label(function (p) {return p.y})
    .title(function(d){
        return ["Año: "+ d.key,
                "# Procedimientos Sancionatorios: "+d.value.exceptionCount
        ].join('\n')
    })
    .x(d3.scale.ordinal())
    .xUnits(dc.units.ordinal)
    .elasticY(true)
    .elasticX(true)
    .clipPadding(20)
    .colors(colorbarra) 
    .yAxis().ticks(0);


    // // Mapa de Regiones
    var CLChart = dc.geoChoroplethChart("#cl-chart");
    CLChart.width(widthmap)
    .height(heightmap)
    .dimension(regiondimmap)
    .group(numxregionm)
    .overlayGeoJson(limRegion["features"], "Region", function (d) {
			return d.properties.Region;
		})
    .projection(projection)
    .colorAccessor(function(d){
      return d ? d.nrol.exceptionCount : null;
    })
    .title(function(d){
        var arr=["Región: "+ d.key];
        if (d.value)
            arr.push(
                 "# Procedimientos Sancionatorios: "+d.value.nrol.exceptionCount,
                 "# Unidades Fiscalizables con Procedimientos: "+d.value.nuf.exceptionCount
            );
        return arr.join('\n');
    })
    .colors(colormap)
 


    // Barra por región
    var barraxregion = dc.rowChart("#barra-region");
    barraxregion
    .width(width3)
    .height(height)
    .margins({top: 0, left: 0, right: 10, bottom: 0})
    .dimension(regiondim)
    .group(numxregion)
    .valueAccessor(function(d){return d.value.nrol.exceptionCount})
    .ordering(function(d){return -d.value.nrol.exceptionCount})
    .label(function(d){return d.key.trim()})
    .title(function(d){return d.value.nrol.exceptionCount + " ("+(d.value.nrol.exceptionCount/ numxregionall.value().exceptionCount * 100).toFixed(1) +"%)"})
    .renderTitle(true)
    .renderTitleLabel(true)
    .titleLabelOffsetX(0)
    .labelOffsetX(0)
    .elasticX(true)
    .fixedBarHeight((height - (count + 1) * gap - spaceForScales) / count)
    .colorAccessor(function(d,i) { return i; })
    .colors(d3.scale.ordinal().range(degradadocolores))
    .xAxis().ticks(0);

    // Barra por comuna
    var barraxcomuna = dc.rowChart("#barra-comuna");
    barraxcomuna
    .width(width3)
    .height(height)
    .margins({top: 0, left: 0, right: 10, bottom: 0})
    .dimension(comunadim)
    .group(top16nonull)
    .valueAccessor(function(d){return d.value.exceptionCount})
    .ordering(function(d){return -d.value.exceptionCount})
    .label(function(d){return d.key.trim()})
    .title(function(d){return d.value.exceptionCount + " ("+(d.value.exceptionCount/ numxcomunaall.value().exceptionCount * 100).toFixed(1) +"%)"})
    .renderTitle(true)
    .renderTitleLabel(true)
    .titleLabelOffsetX(0)
    .labelOffsetX(0)
    .elasticX(true)
    .fixedBarHeight((height - (count + 1) * gap - spaceForScales) / count)
    .colorAccessor(function(d,i) { return i; })
    .colors(d3.scale.ordinal().range(degradadocolores))
    .xAxis().ticks(0);

    //Barra por categoría
    var barraxcategoria = dc.rowChart("#barra-categoria");
    barraxcategoria
    .width(width3)
    .height(height)
    .margins({top: 0, left: 0, right: 10, bottom: 0})
    .dimension(categoriadim)
    .group(numxcategoria2g)
    .valueAccessor(function(d){return d.value.exceptionCount})
    .ordering(function(d){return -d.value.exceptionCount})
    .label(function(d){return d.key.trim()})
    .title(function(d){return d.value.exceptionCount + " ("+(d.value.exceptionCount/ numxcategoriall.value().exceptionCount * 100).toFixed(1) +"%)"})
    .renderTitle(true)
    .renderTitleLabel(true)
    .titleLabelOffsetX(0)
    .labelOffsetX(0)
    .elasticX(true)
    .fixedBarHeight((height - (count + 1) * gap - spaceForScales) / count)
    .colorAccessor(function(d,i) { return i; })
    .colors(d3.scale.ordinal().range(degradadocolores))
    .xAxis().ticks(0);

    // Barra por subcategoría
    var barraxsubcategoria = dc.rowChart("#barra-subcategoria");
    barraxsubcategoria
    .width(width3)
    .height(height)
    .margins({top: 0, left: 0, right: 10, bottom: 0})
    .dimension(subcategoriadim)
    .group(top16nonullsubc)
    .valueAccessor(function(d){return d.value.exceptionCount})
    .ordering(function(d){return -d.value.exceptionCount})
    .label(function(d){return d.key.trim()})
    .title(function(d){return d.value.exceptionCount + " ("+(d.value.exceptionCount/ numxsubcategoriall.value().exceptionCount * 100).toFixed(1) +"%)"})
    .renderTitle(true)
    .renderTitleLabel(true)
    .titleLabelOffsetX(0)
    .labelOffsetX(0)
    .elasticX(true)
    .fixedBarHeight((height - (count + 1) * gap - spaceForScales) / count)
    .colorAccessor(function(d,i) { return i; })
    .colors(d3.scale.ordinal().range(degradadocolores))
    .xAxis().ticks(0);

    // Display Medidas Provisionales
    var DisProS=dc.numberDisplay("#nro-mp");
    DisProS.valueAccessor(function(d){
        return d.exceptionCount; })
		        .group(all).formatNumber(d3.format(".0f"));

    // Display Porcentaje de las MP
    var DisPorcentaje=dc.numberDisplay("#porc-mp");   
    DisPorcentaje.group(all)
                 .valueAccessor(function(d){return d.exceptionCount/total ;})
                 .formatNumber(d3.format(",.2%"));

    // Display Unidades Fiscalizables
    var DisUF=dc.numberDisplay("#nro-uf");
    DisUF.group(numxuf)
        .valueAccessor(function(d){
                    return d.exceptionCount; })
        .formatNumber(d3.format(".0f"));
   
    // Dropdown Widget
    //Menú para Región
    var regionselect=dc.selectMenu("#mregion");
    regionselect.dimension(regiondim2)
                    .group(numxregion2)
                    .title(function(d){ return d.key;})
                    .promptText('Todas las Seleccionadas');
    
    // Menú para comuna
    var comunaselect=dc.selectMenu("#mcomuna");
    comunaselect.dimension(comunadim2)
                    .group(numxcomuna2)
                    .title(function(d){return d.key})
                    .promptText('Todas las Seleccionadas')
                    .multiple(true);
                        

    // Menú para categoría
    var catselect=dc.selectMenu("#mcat");
    catselect.dimension(categoriadim2)
                .group(numxcategoria2)
                .title(function(d){return d.key})
                .promptText('Todas las Seleccionadas')

            
    // Menú para subcategoría
    var subcatselect=dc.selectMenu("#msubcat");
    subcatselect.dimension(subcategoriadim2)
                .group(numxsubcat2)
                .title(function(d){return d.key})
                .promptText('Todas las Seleccionadas')
                .multiple(true);

    // Tabla 
    var colspan = null;
    var tabla_resumen=dc.dataTable("#tabla_resumen")

    tabla_resumen.width(width)
                 .height(150)
                 .dimension(remove_empty_bins(numxestado))
                 .group(function(d){return "Estados"})
                 .showGroups(false)
                 .size(Infinity)
                 .columns([function (d) { return d.key },
                           function (d) { return d.value.exceptionCount }])
                 .sortBy(function (d) { return d.value.exceptionCount })
                 .order(d3.descending)


    // Tabla PDC
    var colspan2 = null;
    var tabla_resumen_pdc=dc.dataTable("#tabla_resumen_pdc")
    tabla_resumen_pdc.width(width2)
                 .height(200)
                 .dimension(remove_empty_bins(numxestadopdc))
                 .group(function(d){return "Programas de Cumplimientos"})
                 .size(Infinity)
                 .columns(                  
                          [function (d) { if(d.key!=='No presenta PdC') {return d.key} },
                           function (d) { if(d.key!=='No presenta PdC') {return d.value.exceptionCount} }])
                 .sortBy(function (d) { return d.value.exceptionCount })
                 .order(d3.descending);

                         



    // Creación de la Tabla Descarga
     var table=dc.dataTable("tabla-filtrada");
     table.width(1600)
          .height(800)
          .dimension(roldim)
          .group(function(d) {return d.value})
          .showGroups(false)
          .columns(
              [{
                label: "Expediente",
                format: function(d){return d.Rol;}  
              },
              {
                  label: "Nombre UF",
                  format: function(d){return d.UnidadFiscalizable;}
              },
              {
                  label: "Razón Social",
                  format: function(d){return d['Razón Social'].trim();}
              },
              {
                  label: "Estado PdC",
                  format: function(d){return d['EstadoAprobacionPdC'].trim();}
              },
              {
                  label: "Estado",
                  format: function (d) { return d['EstadoProcesoSancionInterno'].trim(); }
              },
              {
                  label: "Año",
                  format: function(d){return d.AñoInicioProc;}
              },
              {
                  label:"Región",
                  format: function(d){return d.Región;}
              },
              {
                  label:"Comuna",
                  format: function(d){return d.Comuna;}
              },
              {
                  label:"Categoría",
                  format:function(d){return d.Categoría;}
              },
              {
                  label:"Subcategoría",
                  format:function(d){return d.Subcategoría.trim();}
              },
              ]
          );

    /***** Descargar la tabla ******/
   d3.select('#download')
    .on('click', function() {
        if(d3.select('#download-type input:checked').node().value==='table') {
            var data = roldim.top(Infinity);
            data = data.map(function(d) {
                var row = {};
                table.columns().forEach(function(c) {
                    row[table._doColumnHeaderFormat(c)] = table._doColumnValueFormat(c, d);
                });
                return row;
            });
        } 
        else {
           var data = datosProjects;
           data = data.map(function(d) {
           var row = {};
           table.columns().forEach(function(c) {
                    row[table._doColumnHeaderFormat(c)] = table._doColumnValueFormat(c, d);
                });
           return row;});
        }
        var blob = new Blob([d3.csv.format(data)], {type: "text/csv;charset=utf-8"});
        saveAs(blob, 'data.csv');
    });

    
    

    
//  /**** Arreglo para tooltips de los rowcharts ***/

barraxregion.on('renderlet', function(chart) {
        chart.selectAll('g.row')
            .on('mouseover', function(d) {chart.selectAll('title').text(["Región: "+ d.key,
                "# Medidas Provisionales: "+d.value.nrol.exceptionCount,
                "Porcentaje: "+(d.value.nrol.exceptionCount/ numxregionall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
            })
            .on('click', function(d) {
                chart.selectAll('title').text(["Región: "+ d.key,
                "# Medidas Provisionales: "+d.value.nrol.exceptionCount,
                "Porcentaje: "+(d.value.nrol.exceptionCount/ numxregionall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
            })
            .on('mouseout', function(d) {
                chart.selectAll('title').text('');
            });
    });

barraxcomuna.on('renderlet', function(chart) {
       chart.selectAll('g.row')
           .on('mouseover', function(d) {
               chart.selectAll('title').text(["Comuna: "+ d.key,
               "# Medidas Provisionales: "+d.value.exceptionCount,
               "Porcentaje: "+(d.value.exceptionCount/ numxcomunaall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
           })
           .on('click', function(d) {
               chart.selectAll('title').text(["Comuna: "+ d.key,
               "# Medidas Provisionales: "+d.value.exceptionCount,
               "Porcentaje: "+(d.value.exceptionCount/ numxcomunaall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
           })
           .on('mouseout', function(d) {
               chart.selectAll('title').text('');
           });
    });

barraxcategoria.on('renderlet', function(chart) {
        chart.selectAll('g.row')
            .on('mouseover', function(d) {
                chart.selectAll('title').text(["Categoría: "+ d.key,
                "# Medidas Provisionales: "+d.value.exceptionCount,
                "Porcentaje: "+(d.value.exceptionCount/ numxcategoriall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
            })
            .on('click', function(d) {
                chart.selectAll('title').text(["Categoría: "+ d.key,
                "# Medidas Provisionales: "+d.value.exceptionCount,
                "Porcentaje: "+(d.value.exceptionCount/ numxcategoriall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
            })
            .on('mouseout', function(d) {
                chart.selectAll('title').text('');
            });
    });

barraxsubcategoria.on('renderlet', function(chart) {
       chart.selectAll('g.row')
           .on('mouseover', function(d) {
               chart.selectAll('title').text(["Subcategoría: "+ d.key,
               "# Medidas Provisionales: "+d.value.exceptionCount,
               "Porcentaje: "+(d.value.exceptionCount/ numxsubcategoriall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
           })
           .on('click', function(d) {
               chart.selectAll('title').text(["Subcategoría: "+ d.key,
               "# Medidas Provisionales: "+d.value.exceptionCount,
               "Porcentaje: "+(d.value.exceptionCount/ numxsubcategoriall.value().exceptionCount * 100).toFixed(1) +"%"].join('\n'))
           })
           .on('mouseout', function(d) {
               chart.selectAll('title').text('');
           });
    });

    var filterKeys = [];
    tabla_resumen.on('pretransition', function (table) {
            table.selectAll('td.dc-table-column')
     				.on('click',function(d){    
                    if(filterKeys.indexOf(d.key)===-1){
                      filterKeys.push(d.key)
                     }
                    else{
                      filterKeys = filterKeys.filter(k => k != d.key);
                      }
                    if(filterKeys.length === 0){
                      estadodim.filter(null);
                      }
                    else {
	                    estadodim.filterFunction(function(d) {
                        return filterKeys.indexOf(d) !== -1;
                      })
                    }
                    dc.redrawAll();
                     
         });
         table.selectAll('tr.dc-table-row')
                       .classed('bg-info', function(d) {
	                       return filterKeys.indexOf(d.key)!==-1;
                       });
    });


    
    
 

    var filterKeys1 = [];    
    tabla_resumen_pdc.on('pretransition', function (table) {
            var grouprow = table.selectAll('tr.dc-table-group').classed('info', true);
            // fetch previous colspan only once
            if(colspan2 === null) {
              colspan2 = +grouprow.select('td').attr('colspan') - 1;
            }
            // reduce colspan of group label by 1
            grouprow.selectAll('td.dc-table-label')
            	.attr('colspan', colspan2);
            // for each row, join td's to a single-element array
            // containing the sum. this is a trick to only create a child element once
            var sum = grouprow.selectAll('td.sum').data(function(d) {
              return [d.values.map(function(d) {
                return d.value.exceptionCount;
              }).reduce(function(a, b) {
                return a+b;
              })];
            });
            sum.enter().append('td').attr('class', 'sum');
            sum.text(function(d) { return d; });

            table.selectAll('td.dc-table-column')
     				.on('click',function(d){
                    if(filterKeys1.indexOf(d.key)===-1)
                      filterKeys1.push(d.key);
                    else
                      filterKeys1 = filterKeys1.filter(k => k != d.key);
                    if(filterKeys1.length === 0)
                      estadopdcdim.filter(null);
                    else 
	                    estadopdcdim.filterFunction(function(d) {
                        return filterKeys1.indexOf(d) !== -1;
                      })
                    dc.redrawAll();  
        });
        table.selectAll('tr.dc-table-row')
                       .classed('bg-info', function(d) {
	                       return filterKeys1.indexOf(d.key)!==-1;
                       });
        });


    //Arreglos de algunos efectos e implementación
    
    barraxregion.on('filtered', reflect_filters(CLChart))
    CLChart.on('filtered', reflect_filters(barraxregion))    
    
    /**** Sobreponer gráficos ****/
    // Region <-->Comuna
    regionselect.on('postRender', function(){
        $("#mregion select[class=dc-select-menu]").change(function(){
           var seleccion1 =$(this).val();
           if(seleccion1 !=""){
                $("#colregion").hide();
                $("#colcomuna").show();
             }else
            { var seleccioncomuna= $("#mcomuna select[class=dc-select-menu]").val();
                if (seleccioncomuna[0]===""){
                $("#colcomuna").hide();
                $("#colregion").show();
                }
               }
        })
    }
    )

    comunaselect.on('postRender', function(){
        $("#mcomuna select[class=dc-select-menu]").change(function(){
        var selecciona = $(this).val();
        if(selecciona[0]!=""){
          $("#colregion").hide();
          $("#colcomuna").show();
        }
        else{
            var seleccionregion=$("#mregion select[class=dc-select-menu]").val();
            if(seleccionregion===""){
                $("#colregion").show();
                $("#colcomuna").hide();
            }
            }
            })
        })

    //Categoria <--> SubCategoria
    catselect.on('postRender', function(){
        $("#mcat select[class=dc-select-menu]").change(function(){
           var seleccion1 =$(this).val();
           if(seleccion1 !=""){
                $("#colcategoria").hide();
                $("#colsubcat").show();
             }else
            {var seleccionsub= $("#msubcat select[class=dc-select-menu]").val();
                if (seleccionsub[0]===""){
                $("#colsubcat").hide();
                $("#colcategoria").show();
                }
            }
        })
    }
    )

    subcatselect.on('postRender', function(){
        $("#msubcat select[class=dc-select-menu]").change(function(){
        var selecciona = $(this).val();
        if(selecciona[0]!=""){
          $("#colcategoria").hide();
          $("#colsubcat").show()
          
        }
        else{
            var seleccioncat=$("#mcat select[class=dc-select-menu]").val();    
            if(seleccioncat===""){
                $("#colcategoria").show();
                $("#colsubcat").hide();
               }
            }
        })
    });

// Ajuste para el reset no haga conflicto con el resto de las gráficas    
        $("#reset").click(function(){
            estadodim.filter(null);
            estadopdcdim.filter(null);
            dc.filterAll(); 
            dc.redrawAll();
            $("#colregion").show();
            $("#colcomuna").hide();
            $("#colcategoria").show();
            $("#colsubcat").hide();
            $('#tabla_resumen_pdc tr.dc-table-row').removeClass('bg-info')
            $('#tabla_resumen tr.dc-table-row').removeClass('bg-info')
         })    

  
  
 
DisProS.on('pretransition', nodatos);
dc.renderAll();

};


