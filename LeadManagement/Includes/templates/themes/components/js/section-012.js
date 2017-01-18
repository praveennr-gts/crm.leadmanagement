var s = {
    handleCustomLayouts : function(o){
        var me = o.me, modal = o.modal, Mustache = o.Mustache, api = o.api, add = o.add,
        iframe = modal.find(".js-edit-zone").contents();

        switch(o.id){
            case 'custom-1':
                var template = "#agent-edit";
                modal.find(".js-edit-placeholder").append(Mustache.render($(template).html()));
                modal.find(".js-agents-list > input").select2({ 
                    "data": api.getViewCache("agents-data"), 
                    "placeholder": me.placeholderText 
                }).on('change', function(){
                    var id = this.value, i,
                        agents = api.getViewCache("agents");
                    var obj = agents.filter(function (obj) {
                        return obj.IdAgent == id;
                    });
                    var a = obj[0]; //selected agent
                    me.placeholderText = a.AgentNameFirst + ' ' + a.AgentNameLast;
                    iframe.find('.js-editable-section.active > table').replaceWith(me.agentDataGeneration(a, '#custom-agent-section'));
                });
                me.cancelSaveEvents('agent', iframe.find(".js-editable-section.active"), null, add);
            break;
        }
    }
}
