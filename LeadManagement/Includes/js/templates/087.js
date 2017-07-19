var template = {                   
  "version": 2.1,                  //version 2.1; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "4.38in",     
    "page-width" : "5.63in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
      "active":true,
      "layout":{
        "options":[
          { "id":1, "active":true, "name":"1 agent"},
          { "id":0, "active":false , "name":"2 agent"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "footer": 'content2',
    "text":   'content3',
    "textpageonetwo":   'content4',
    "textpageoneone":'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor),
      'LogoURL1': me.new_companyLogo(AD, me.template.logocolor1), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    if (A2 != false) { 
      me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
      A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1!=false){
        A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 1;
      }
    };

    numberToWords = function(integer) {
      switch (parseInt(integer)) {
        case 0: return "Zero";
        case 1: return "One";
        case 2: return "Two";
        case 3: return "Three";
        case 4: return "Four";
        case 5: return "Five";
        case 6: return "Six";
        case 7: return "Seven";
        case 8: return "Eight";
        case 9: return "Nine";
        default: return integer;
      }
    };

    var bedroomText =  (me.listingData.Bedroom>1) ? ' Bedrooms | ' : ' Bedroom | ',
        bedroom = numberToWords(me.listingData.Bedroom),
        bathF = numberToWords(me.listingData.BathsFull),
        bathHText = (me.listingData.BathsPartial>1) ? ' Baths | ' : ' Bath |  ',
        bathH = numberToWords(me.listingData.BathsPartial),
        sqft = 'Approximately ' + me.listingData.SqFeetInteriorDisplay + ' sf - living area',
        agentInfo = A1.AgentName + ' ' + A1.AgentTitle + ' | ' + A1.AgentPhonePrimary + ' | ' + A1.AgentEmail,
        parkingText = (me.listingData.DecodeParking>1) ? ' Parkings ' : ' Parking  ',
        parking = numberToWords(me.listingData.DecodeParking);





       

    me.textEditorCollection = [{
      'id': 0,
      'text': 'JUST LISTED! ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.AddrDisplay +' | '+ me.listingData.Address,
      'type': "single-row"
    },{
      'id': 2,
      'text': bedroom + bedroomText+ bathF +' and '+ bathH + bathHText,
      'type': "single-row"
    },{
      'id': 3,
      'text': 'Please contact '+ A1.AgentName+ ' if you have would like more information on this unit or are interested in selling your home.',
      'type': "property-description"
    },{
      'id': 4,
      'text': A1.AgentName +' '+A1.AgentDesignation+' | ' + A1.AgentPhonePrimary + ' | ' + A1.AgentEmail,
      'type': "single-row"
    },{
      'id': 5,
      'text': AD.AgentAddressHTML,
      'type': "property-description"
    },
    {
      'id': 6,
      'text': 'JUST LISTED! ' + me.listingData.AddrDisplay,
      'type': "single-row"
    }, {
      'id': 7,
      'text': bedroom + bedroomText+ bathF +' and '+ bathH + bathHText + parking +parkingText,
      'type': "property-description"
    }, {
      'id': 8,
      'text': 'There are many buyers looking for a home in your community.  Please contact me for a free market analysis and consultation.',
      'type': "single-row"
    },{
      'id': 9,
      'text': sqft,
      'type': "single-row"
    },{
      'id': 10,
      'text': 'Listed at ' + me.listingData.Price,
      'type': "single-row"
    }];
    //load each section
    // me.template.changeImageLayout("0", me, true); 
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeFooterLayout("0", me, true);
    me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("1", me, true, "layout"); //agent layout has the description text
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'text2': me.textEditorCollection[2]
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeFooterLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4]
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      'text7': me.textEditorCollection[7],
      'text8': me.textEditorCollection[8],
      'text9': me.textEditorCollection[9],
      'text10': me.textEditorCollection[10]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"),
        p = me.currentTemplateParams;      
         
         switch (action){
        //LAYOUT
        case "layout":
         me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A1 = p.Agent1, A2 = p.Agent2;
          //me.storeSectionToKeep();
        switch (layout) {
          case "0":
                 var options = {
                          "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL)
                        };

                me.renderSection(section, "#textpageonetwolayout1", options, "textpageonetwo");
          break;
          case "1": 

                 var options = {
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL)
                        };

                me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
        };
          me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
 updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source',  1, 'active',    false);
        me.updateMenuSettings('agent', 0, 'source');
      break;
      case '[1,0,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true ),
        modifier('content', 0, 'active',    true ),
        modifier('content', 1, 'active',    false);
        me.updateMenuSettings('agent', 0, 'content');
      break;
      case '[1,0,1]':
        modifier('layout',  0, 'active',    false);
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[1,1,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true );
      break;
      case '[1,1,1]':
        modifier('layout',  0, 'available', false),
        modifier('layout',  0, 'active',    false),
        modifier('layout',  1, 'active',    true ),
        modifier('content', 0, 'available', false),
        modifier('content', 0, 'active',    false),
        modifier('content', 1, 'active',    true );
        me.updateMenuSettings('agent', 1, 'layout');
        me.updateMenuSettings('agent', 1, 'content');
      break;
    }
  },

  agentOptions: function(me, agent,listingdata,  image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      console.log(agent)
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentDesignation + ' | ' + agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url'  : agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}