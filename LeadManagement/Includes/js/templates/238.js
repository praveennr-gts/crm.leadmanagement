var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,               //for layouts with multiple agents(value: true or false)
  "logocolor": 'black',        
  "hasLayoutsInComponentsFolder": true,
  "menu": {
      "header":false,
      "agent": {
        "active":true, 
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
      }
  },
  "config": { //each section is inserted inside the base html at a specific position
    "text":   'content1',
    "footer":  'content2',
    "agent":  'content3',
    "header":  'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'broker':me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 2,
       'text':' TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE ',
      'type': "multiple-row"
    },{
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 4,
      'text':me.agentData.BrokerName,
      'type': "single-row"
    },{
      'id': 7,
      'text':me.listingData.Subdivision+' | '+me.listingData.AddrCity,
      'type': "single-row"
    },{
      'id': 8,
      'text':me.listingData.Bedroom+' BEDROOMS '+ ' • '+me.listingData.BathsCombined+' BATHS '+ ' • '+me.listingData.SqFeetInteriorDisplay+' SQ FT '+' • '+' MLS '+me.listingData.IdMLS,
      'type': "single-row"
    },{
      'id': 10,
      'text':' SUBJECT SUBJECT SUBJECT SUBJECT SUBJECT SUBJECT SUBJECT ',
      'type': "multiple-row"
    }];

    //load each section
    me.template.changeTextLayout("0", me, true);
     me.template.changeAgentLayout("0", me, true,'layout');
    // me.template.changeFooterLayout("0", me, true);
    // me.template.updateAgentMenu(me);
    
  },
  //-------------sections--------------
 
  // changeFooterLayout : function(layout, me, add){
  //   // layout = parseInt(layout);
  //   var section = (add == true) ? true : me.modal.find(".js-footer:visible"),
  //       p = me.currentTemplateParams,
  //       agentData = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
  //       console.log(p.Agent1)
  //   var options = {
  //     "agent": me.template.agentOptions(me, agentData, true, 148, 171, 0, 400),
  //     'logo': { 'url': p.LogoURL},
  //     'text1': me.textEditorCollection[0]
  //   };
  //   me.renderSection(section, "#footerlayout1", options, "footer");
  // },
  changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {
      "text1": me.textEditorCollection[0],
      "text2": me.textEditorCollection[1],
      "text3": me.textEditorCollection[2],
      "text4": me.textEditorCollection[3],
      "text7": me.textEditorCollection[5],
      "text8": me.textEditorCollection[6],
      "text9": me.textEditorCollection[7],
      "text10": me.textEditorCollection[8],
      
       "agent": me.template.agentOptions(me, A1, A2, me.agentScheme[0]==1)
    };
    me.renderSection(section,"#footerlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions; 
    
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

  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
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
    console.log(me.agentScheme);
  },
  agentOptions: function(me, A1, A2, image){
    var imageWidth = 130,
        imageHeight = 145;

    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
            'AgentAddressHTML': a.AgentAddressHTML,
            'AgentPhoto': image && a.AgentPhoto != '' ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
            'imageWidth': imageWidth,
            'imageHeight': imageHeight
      }
    };
    return { 'Agent1': modifier(A1), 'Agent2': modifier(A2) }
  },
  changeData: function(me, schemeNumber, layout, section, conditions){
    var p = me.currentTemplateParams,

        A1   = conditions[0] || p.Agent1 == false ? p.DefaultAgent : p.Agent1,
        A2   = conditions[1] ? p.Agent2 : false,
        img  = conditions[2] ? true : false,
        name = "#agentlayout1";

        options = me.template.agentOptions(me, A1, A2, img);      //generated JSON for the mustache template
        console.log(options);
    me.renderSection(section, name, options, "agent");            //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);              //update scheme
    me.template.updateAgentMenu(me);                              //update UI
  },
}