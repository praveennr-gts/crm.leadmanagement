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
                //agent related modifiers
                modal.find(".js-edit-placeholder").append(Mustache.render($("#agent-edit").html()));
                modal.find(".js-agents-list > input").select2({ 
                    "data": api.getViewCache("agents-data"), 
                    "placeholder": me.placeholderText 
                }).on('change', function(){
                    var html = mainEl.find('.js-text');        //keep the changes done in the text editor
                    var id = this.value, i,
                        agents = api.getViewCache("agents");
                    var obj = agents.filter(function (obj) {
                        return obj.IdAgent == id;
                    });
                    var a = obj[0];                              //selected agent
                    me.placeholderText = a.AgentNameFirst + ' ' + a.AgentNameLast;
                    iframe.find('.js-editable-section.active > table').replaceWith(me.agentDataGeneration(a, '#custom-agent-section'));
                    // mainEl.find('.js-text').parent().html(html); //restore the text section
                });

                // //text related modifiers
                // originalHtml = mainEl.find('.js-text').html(),
                // modal.find(".js-edit-placeholder").append(Mustache.render($("#text-edit").html(), {
                //     'html' : originalHtml
                // }));

                // CKEDITOR.once('instanceCreated', function(e){
                //     me.CKEeditor = e.editor;
                //     e.editor.on('change', function(ev){
                //         mainEl.find('.js-text').html(ev.editor.getData());
                //     });
                // });
                // CKEDITOR.replace("textarea-edit", { customConfig: '../ckeditor/config_generate-template.js'});

                me.cancelSaveEvents('text', iframe.find(".js-editable-section.active"), mainEl.html(), add);
            break;
        }
    }
}
