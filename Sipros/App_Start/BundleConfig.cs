using System.Web;
using System.Web.Optimization;

namespace Sipros
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new StyleBundle("~/Content/base").Include(
                "~/Scripts/jquery-ui/jquery-ui.min.css",
                "~/Scripts/bootstrap/css/bootstrap.css",
                //"~/Scripts/bootstrap-daterangepicker/daterangepicker.css",
                "~/Scripts/bootstrap-fileinput/css/fileinput.min.css",
                "~/Scripts/bootstrap-select-1.12.4/css/bootstrap-select.min.css",
                "~/Scripts/bootstrap/css/bootstrap-datetimepicker.min.css",
                "~/Scripts/bootstrap/css/bootstrap-toggle.min.css",
                //"~/Scripts/bootstrap-timepicker/bootstrap-timepicker.min.css",
                "~/Scripts/bootstrap-year-calendar-master/css/bootstrap-year-calendar.min.css",
                "~/Scripts/bootstrap-wysihtml5/bootstrap-wysihtml5.css",
                "~/Scripts/bootstrap-wysihtml5/lib/css/bootstrap3-wysiwyg5-color.css",
                "~/Scripts/font-awesome/css/font-awesome.min.css",
                //"~/Scripts/orgChart/css/jquery.orgchart.css",
                "~/Scripts/pnotify/pnotify.custom.min.css",
                //Bootstrap Datatable
                "~/Scripts/datatable/DataTables-1.10.15/css/dataTables.bootstrap.min.css",
                //"~/Scripts/datatable/DataTables-1.10.15/css/jquery.dataTables.min.css",
                "~/Scripts/datatable/AutoFill-2.2.0/css/autoFill.bootstrap.min.css",
                "~/Scripts/datatable/Buttons-1.3.1/css/buttons.bootstrap.min.css",
                "~/Scripts/datatable/ColReorder-1.3.3/css/colReorder.bootstrap.min.css",
                "~/Scripts/datatable/FixedColumns-3.2.2/css/fixedColumns.bootstrap.min.css",
                "~/Scripts/datatable/FixedHeader-3.1.2/css/fixedHeader.bootstrap.min.css",
                "~/Scripts/datatable/KeyTable-2.2.1/css/keyTable.bootstrap.min.css",
                "~/Scripts/datatable/Responsive-2.1.1/css/responsive.bootstrap.min.css",
                "~/Scripts/datatable/RowGroup-1.0.0/css/rowGroup.bootstrap.min.css",
                "~/Scripts/datatable/RowReorder-1.2.0/css/rowReorder.bootstrap.min.css",
                "~/Scripts/datatable/Scroller-1.4.2/css/scroller.bootstrap.min.css",
                "~/Scripts/datatable/Select-1.2.2/css/select.bootstrap.min.css",
                //Fin Bootstrap Datatable
                // Azure Maps css
                "~/Scripts/azure-map/atlas.min.css",
                "~/Scripts/gantt/css/style.css"
                ));

            bundles.Add(new StyleBundle("~/Content/color").Include(
                "~/Content/componente.css",
                "~/Content/progress-wizard.min.css",
                "~/Content/loading.css"
                ));

            bundles.Add(new LessBundle("~/Content/less").Include(
                "~/Content/color.less",
                "~/Content/componente.less",
                "~/Content/CirclePercentage/mixins.less",
                "~/Content/CirclePercentage/circle.less"
                ));

            bundles.Add(new LessBundle("~/Content/sistema").Include(
                "~/Content/sistema.css"
                ));

            bundles.Add(new ScriptBundle("~/bundles/base").Include(
                "~/Scripts/jquery/jquery-2.2.4.min.js",
                "~/Scripts/jquery-ui/jquery-ui.min.js",
                "~/Scripts/jquery.Rut/jquery.Rut.min.js",
                "~/Scripts/moment/moment.min.js",
                "~/Scripts/moment/moment-with-locales.min.js",
                //"~/Scripts/jquery-sortable/jquery-sortable-min.js", -> Deja de funcionar el sortable por defecto implementado.
                "~/Scripts/bootstrap/js/bootstrap.min.js",
                "~/Scripts/bootstrap/js/bootstrap-datetimepicker.min.js",
                "~/Scripts/bootstrap/js/bootstrap-toggle.min.js",
                //"~/Scripts/bootstrap-daterangepicker/daterangepicker.js",
                "~/Scripts/bootstrap-fileinput/js/fileinput.js",
                "~/Scripts/bootstrap-fileinput/js/locales/es.js",
                "~/Scripts/bootstrap-select-1.12.4/js/bootstrap-select.min.js",
                "~/Scripts/bootstrap-select-1.12.4/js/i18n/defaults-es_CL.js",
                "~/Scripts/bootstrap-timepicker/bootstrap-timepicker.min.js",
                "~/Scripts/bootstrap-year-calendar-master/js/bootstrap-year-calendar.min.js",
                "~/Scripts/bootstrap-year-calendar-master/js/languages/bootstrap-year-calendar.es.js",
                "~/Scripts/bootstrap-wysihtml5/lib/js/wysihtml5-0.3.0.js",
                "~/Scripts/bootstrap-wysihtml5/bootstrap-wysihtml5.js",
                "~/Scripts/less/less.min.js",
                //"~/Scripts/Chart/orgChart/js/jquery.orgchart.js",
                "~/Scripts/Chart/Chart.js",
                "~/Scripts/Chart/ChartColor.js",
                "~/Scripts/Chart/loader.js",
                "~/Scripts/pnotify/pnotify.custom.min.js",
                //Bootstrap Datatable
                "~/Scripts/datatable/DataTables-1.10.15/js/jquery.dataTables.min.js",
                "~/Scripts/datatable/DataTables-1.10.15/js/dataTables.bootstrap.min.js",
                "~/Scripts/datatable/AutoFill-2.2.0/js/dataTables.autoFill.min.js",
                "~/Scripts/datatable/AutoFill-2.2.0/js/autoFill.bootstrap.min.js",
                "~/Scripts/datatable/Buttons-1.3.1/js/dataTables.buttons.min.js",
                "~/Scripts/datatable/Buttons-1.3.1/js/buttons.bootstrap.min.js",
                "~/Scripts/datatable/Buttons-1.3.1/js/buttons.colVis.min.js",
                "~/Scripts/datatable/Buttons-1.3.1/js/buttons.flash.min.js",
                "~/Scripts/datatable/Buttons-1.3.1/js/buttons.html5.min.js",
                "~/Scripts/datatable/Buttons-1.3.1/js/buttons.print.min.js",
                "~/Scripts/datatable/ColReorder-1.3.3/js/dataTables.colReorder.min.js",
                "~/Scripts/datatable/FixedColumns-3.2.2/js/dataTables.fixedColumns.min.js",
                "~/Scripts/datatable/FixedHeader-3.1.2/js/dataTables.fixedHeader.min.js",
                "~/Scripts/datatable/KeyTable-2.2.1/js/dataTables.keyTable.min.js",
                "~/Scripts/datatable/Responsive-2.1.1/js/dataTables.responsive.min.js",
                "~/Scripts/datatable/Responsive-2.1.1/js/responsive.bootstrap.min.js",
                "~/Scripts/datatable/RowGroup-1.0.0/js/dataTables.rowGroup.min.js",
                "~/Scripts/datatable/RowReorder-1.2.0/js/dataTables.rowReorder.min.js",
                "~/Scripts/datatable/Scroller-1.4.2/js/dataTables.scroller.min.js",
                "~/Scripts/datatable/Select-1.2.2/js/dataTables.select.min.js",
                "~/Scripts/datatable/JSZip-3.1.3/jszip.min.js",
                "~/Scripts/datatable/pdfmake-0.1.27/build/pdfmake.min.js",
                "~/Scripts/datatable/pdfmake-0.1.27/build/vfs_fonts.js",
                "~/Scripts/datatable/Sorting/datetime-moment.js",
                //Fin Bootstrap Datatable
                "~/Scripts/azure-map/atlas.min.js",
                "~/Scripts/azure-map/azure-maps-animations.min.js",
                "~/Scripts/gantt/js/jquery.fn.gantt.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/local").Include(
                "~/Scripts/local/funciones.js",
                "~/Scripts/local/universal.js",
                "~/Scripts/local/sistema.js",
                "~/Scripts/local/azure-maps.js"
                ));

            BundleTable.EnableOptimizations = true;
        }
    }
}