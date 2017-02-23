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
                me.editAgentCommon('#custom-agent-section', true);
                originalHtml = mainEl.find('.js-text').html(),
                modal.find(".js-edit-placeholder").append(Mustache.render($("#text-edit").html(), {
                    'html' : originalHtml
                }));
                CKEDITOR.once('instanceCreated', function(e){
                    me.CKEeditor = e.editor;
                    e.editor.on('change', function(ev){
                        mainEl.find('.js-text').html(ev.editor.getData());
                    });
                });
                CKEDITOR.replace("textarea-edit", { customConfig: '../ckeditor/config_generate-template.js'});
                
                me.cancelSaveEvents('text', iframe.find(".js-editable-section.active"), mainEl.html(), add);
            break;
        }
    }
}
