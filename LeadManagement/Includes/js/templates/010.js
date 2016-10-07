var template = {
  "version": 2.1,               
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": false,
  "pdfsettings": {
    "page-height" : "5.63in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": {
        "active":false,
        "content":{
          "options":[
            {"id":0, "active":true , "name":"standard a"},
            {"id":1, "active":false, "name":"standard b"}
          ]
        },
      },
      "footer":false,
      "theme": {
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"marine blue"},
          {"id":1, "active":false, "name":"burgundy"},
          {"id":2, "active":false, "name":"wine berry"}
        ]
      },
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "image":  'content2',
    "text":   'content3',
    "agent":  'content3',
    "custom": 'content4'
    
  },
  //-------------render--------------
  render : function (me) {
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor),
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.AddrDisplay,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': me.agentData.AgentAddressHTML,
      'type': "multiple-rows"
    }];

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout"); //agent layout has the description text
    me.template.customTextLayout(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    //          H  , W   
    var size = [623, 1124]; 
    var images = me.renderImage(size);
    var options = {
      'image': { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] }
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text2': me.textEditorCollection[2]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout), showTitle;

    var showingAgent = function(){
      showShowingAgentText ? 
          $.extend(agentData[id], {'ShowingAgent': true}) :
          $.extend(agentData[id], {'ShowingAgent': false});
    };

    if (action=="content") me.selectedAgentContent = layout;

    if (id != undefined){
      if (selectedAgentData != undefined) {
        $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
        agentData[id] = selectedAgentData;
      };
      showingAgent();
    };

    if (parseInt(me.selectedAgentContent) == 0) {
      showTitle = false;
      me.template.menu.agent.content.options[0].active = true;
      me.template.menu.agent.content.options[1].active = false;
    } else {
      showTitle = true;
      me.template.menu.agent.content.options[0].active = false;
      me.template.menu.agent.content.options[1].active = true;
    };

    options = {
      "agent": me.template.agentOptions(me, agentData[0], showTitle, 80, 102, 0) 
    };
    me.renderSection(section, "#agentlayout1", options, "agent");
    me.addAgentEditButtons();
  },
  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { 'url': p.LogoURL },
      "text3": me.textEditorCollection[3]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },
  agentOptions: function(me, agent, showTitle, imageWidth, imageHeight, id){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': showTitle ? agent.AgentTitle : false, 
        'email': agent.AgentEmail, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '') ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true)
      }
    };
    return modifier(agent);
  }
}