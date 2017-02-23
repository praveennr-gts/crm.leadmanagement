var s = {
    handleCustomLayouts : function(o){
        var me = o.me,
            modal = o.modal,
            Mustache = o.Mustache,
            api = o.api,
            add = o.add,
            iframe = modal.find(".js-edit-zone").contents();
            mainEl = o.mainEl;

        switch(o.id){
            case 'custom-1':
                me.editAgentCommon('#custom-agent-section', false);
                me.cancelSaveEvents('text', iframe.find(".js-editable-section.active"), mainEl.html(), add);
            break;
        }
    }
}
