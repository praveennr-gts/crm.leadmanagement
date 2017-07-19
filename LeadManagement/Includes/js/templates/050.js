var template = {
  "version": 2.1,                  //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0,
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in"       //1124px
  },
  "logocolor": 'white',
  "fonts": [{name: 'FreigDisProMed', file: 'FreigDisProMed.otf'},
            {name: 'GillSansLight',   file: 'GillSansLight.ttf'},
            {name: 'FreightDispProMedItlc', file: 'FreightDispProMedItlc.otf'}
            ],
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
        "active":true,
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": {       //each section is inserted inside the base html at a specific position, in this case 'content'
    "property": 'content1',
    "agent": 'content2'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0,0,0];       //as default we suppose we do not have any information available for any option
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    };

    var l = me.currentTemplateParams.Listing;
    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(l.CommentsShort, "property-description"),
      'type': "property-description"
     },{
      'id': 1,
      'text':l.Address,
      'type': "single-row"
    },{
      'id': 2,
      'text':l.Subdivision +" | "+l.AddrCity,
      'type': "single-row"
    },{
      'id': 3,
      'text':" • "+l.Bedroom+" "+(((l.Bedroom)>1) ? 'bedrooms' : 'bedroom')+" • "+l.BathsFull+" "+(((l.BathsFull)>1) ? 'bathrooms' : 'bathroom')+" • "+parseInt(l.SqFeetInteriorDisplay).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' SQ FT  '+" • "+l.Price+" • "+'MLS #' + l.IdMLS,
      'type': "single-row"
    }];

    //load each section
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true,'layout');
  },changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var options = {
        text0: me.textEditorCollection[0],
        text1: me.textEditorCollection[1],
        text2: me.textEditorCollection[2],
        text3: me.textEditorCollection[3]
    };
    me.renderSection(section, "#propertylayout1", options, "property");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions;
    console.log("changeAgentLayout :"+ section +" action :"+ action);
    switch (action){
      case "layout":
        conditions = [ me.agentScheme[2] == 1, layout == 1 && me.agentScheme[2] == 0, me.agentScheme[1] == 0];
        me.template.changeData(me, 0, layout, section, conditions);
      break;
      case "content":
        conditions = [ me.agentScheme[2] == 1, me.agentScheme[0] == 1 && me.agentScheme[2] == 0, layout == 0];
        me.template.changeData(me, 1, layout, section, conditions);
      break;
      case "source":
        conditions = [ layout == 1, me.agentScheme[0] == 1 && layout == 0, me.agentScheme[1] == 0];
        me.template.changeData(me, 2, layout, section, conditions);
      break;
    }
  },
  changeData: function(me, schemeNumber, layout, section, conditions){
    var p = me.currentTemplateParams,

        A1   = conditions[0] || p.Agent1 == false ? p.DefaultAgent : p.Agent1,
        A2   = conditions[1] ? p.Agent2 : false,
        img  = conditions[2] ? true : false,
        name = "#agentlayout1";

        options = me.template.agentOptions(me, A1, A2, img);      //generated JSON for the mustache template
        console.log("Change Data:"+options);
    me.renderSection(section, name, options, "agent");            //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);              //update scheme
    me.template.updateAgentMenu(me);                              //update UI
    console.log("schemeNumber: "+JSON.stringify(me.agentScheme));
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){
     me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
      switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('layout',  1, 'available', true );
      break;
      case '[0,0,1]':
      case '[1,0,1]':
      case '[0,1,1]':
      case '[1,1,1]':
        modifier('layout',  1, 'active', false ),
        modifier('layout',  1, 'available', false ),
        modifier('layout',  0, 'active', true);
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  0, 'active', false );
      break;
      case '[1,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  0, 'active', false )
      break;
    }
  },agentOptions: function(me, A1, A2, image){
    var imageWidth = 158,
        imageHeight = 201;        
    modifier = function(agent){
      console.log(agent);
      return (agent == false) ? false : {
        'name' : agent.AgentName,
        'phone': agent.AgentPhonePrimary,
        'title': agent.AgentTitle,
        'email': agent.AgentEmail,
        'agentaddr':agent.AgentAddressHTML,
        'websiteURL': agent.AgentUrl,
        'image': image && agent.AgentPhoto != '' ? me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true) : false,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return { 'Agent1': modifier(A1), 'Agent2': modifier(A2) }
  }
}