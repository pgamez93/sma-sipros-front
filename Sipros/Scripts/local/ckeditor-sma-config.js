CKEDITOR.on('instanceReady', function (ck) {
    ck.editor.removeMenuItem('table');
});

CKEDITOR.on('dialogDefinition', function (evt) {
    var dialog = evt.data;
    if (dialog.name == 'table') {
        var def = evt.data.definition;
        def.removeContents('advanced');
        var infoTab = def.getContents('info');
        infoTab.remove('txtCaption');
        infoTab.remove('txtSummary');
        infoTab.remove('txtHeight');
        infoTab.remove('selHeaders');
        infoTab.remove('cmbAlign');
        infoTab.get('txtBorder')["default"] = "1";
        infoTab.get('txtCellPad')["default"] = "5";
        infoTab.get('txtCellSpace')["default"] = "0";
        def.onShow = function () {
            var border = this.getContentElement('info', 'txtBorder');
            var cellPad = this.getContentElement('info', 'txtCellPad');
            var cellSpace = this.getContentElement('info', 'txtCellSpace');
            border.disable();
            cellPad.disable();
            cellSpace.disable();
        }
    }
});

function updateValueInstanceCkeditor() {
    for (instance in CKEDITOR.instances) {
        CKEDITOR.instances[instance].updateElement();
    }
}