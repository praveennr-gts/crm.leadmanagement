var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": true,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
 "pdfsettings": {
    "page-height" : "8.63in",     //1107
    "page-width" : "11.13in",     //1432
    "page-count" : 2
  },
  "fonts": [ {name: 'BentonSansBook', file: 'BentonSans-Book.ttf'},
        {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'}],         
  "menu": {
    "header":false,
    "image": false,
    "text": {
      "active": true,
      "layouts":[
        {"id":0, "active":true , "name":"6 photos"},
        {"id":1, "active":false, "name":"12 photos"}
      ]
    },
    "agent": {
      "active": false,
      "availableOnPage": 1,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"}
        ]
      }
    },
    "footer": false,
    "theme": {
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"blue"},
        {"id":1, "active":false, "name":"white"}
      ]
    },
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "theme": 'content1',
    "text": 'content2',
    'textimagepagetwo': 'content2'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'bright'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.Address,
        'type': "single-row"
      },{
        'id': 1,
        'text': me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
        'type': "single-row"
      },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'height': 290
      },{
        'id': 3,
        'text': me.listingData.Bedroom,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.listingData.BathsCombined,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.IdMLS,
        'type': "single-row",
        'height': 47
      },{
        'id': 6,
        'text': "Offered for "+me.listingData.Price,
        'type': "single-row",
        'height': 47
      }];

    //load each section
    me.template.changeTextLayout("0", me, true);
    me.template.changeThemeLayout("0", me, true);
  },

  //-------------sections--------------
  changeThemeLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-theme:visible"),
      p = me.currentTemplateParams;
      me.storeImages();

    var size = [966, 1432]; 
    var images = me.renderImage(size);
    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      IMAGE: { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
      "Logo": { "url": (layout == "0") ? p.LogoURLWhite : p.LogoURLDark, "width": 359, "height" : 70 },
      "bgcolor": (layout == "0") ? '#001447' : '#FFFFFF',
      "color": (layout != "0") ? '#001447' : '#FFFFFF'
    };
    me.renderSection(section, "#themelayout1", options, "theme");
  },
  changeTextLayout : function(layout, me, add){
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-text:visible"),
      agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
      p = me.currentTemplateParams;

    switch (me.agentScheme[0]) {
      case 0:
        agent = me.template.agentOptions(me, agentData[0], false);
        break;
      case 1:
        agent = { 
          "Agent1" : {
            'name' : agentData[0].AgentName + ' & ' + agentData[1].AgentName, 
            'phone': agentAbbr(agentData[0].AgentName) + '. ' + agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + '  ' + agentAbbr(agentData[1].AgentName) + '. ' + agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '    <br />o. ' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""), 
            'email': agentData[0].AgentEmail + ' <br /> ' + agentData[1].AgentEmail,
            'width': '100%',
            'AgentAddressHTML': agentData[0].AgentAddressHTML.replace(/ <br\s*\/?>/gi,', '),
            'Agenturl': agentData[0].AgentUrl.replace(/(^\w+:|^)\/\//, '') + ' | ' + agentData[1].AgentUrl.replace(/(^\w+:|^)\/\//, '')
          }
        }
      break;
    }

    me.storeImages();
    me.storeSectionToKeep();
    switch (layout) {
      case 0:
        var size = [268, 184, "", ""]; 
        var images = me.renderImage(size);
        var options = {
            top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'6px 2px 2px 0px'},
              {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'6px 2px 2px 2px'},
              {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'6px 0px 2px 2px'}] 
                        },
            bottom: { 'images': [{height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'2px 2px 0px 0px'},
                    {height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'2px 2px 0px 2px'},
                    {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'2px 0px 0px 2px'}] 
                    },
            "agent": agent,
            "text2": me.textEditorCollection[2],
            "text3": me.textEditorCollection[3],
            "text4": me.textEditorCollection[4],
            "text5": me.textEditorCollection[5]
          };
        me.renderSection(section, "#textlayout1", options, "text");
        me.addSectionToKeep();
      break;
      case 1: 
        var size = [196, 651, "", ""]; 
        var images = me.renderImage(size);
        var options = {
            top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 2px 2px 0px'},
                  {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'0px 2px 2px 2px'},
                  {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'0px 2px 2px 2px'},
                  {height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'0px 0px 2px 2px'}] 
                        },
            middle: { 'images': [{height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'2px 2px 2px 0px'},
                  {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'2px 2px 2px 2px'},
                  {height: size[0], width: size[1], url: images[7], urlO: me.cachedImages[7],padding:'2px 2px 2px 2px'},
                  {height: size[0], width: size[1], url: images[8], urlO: me.cachedImages[8],padding:'2px 0px 2px 2px'}] 
                        },
            bottom: { 'images': [{height: size[0], width: size[1], url: images[9], urlO: me.cachedImages[9],padding:'2px 2px 0px 0px'},
                  {height: size[0], width: size[1], url: images[10], urlO: me.cachedImages[10],padding:'2px 2px 0px 2px'},
                  {height: size[0], width: size[1], url: images[11], urlO: me.cachedImages[11],padding:'2px 2px 0px 2px'},
                  {height: size[0], width: size[1], url: images[12], urlO: me.cachedImages[12],padding:'2px 0px 0px 2px'}] 
                        },
            "agent": agent,
            "text2": me.textEditorCollection[2],
            "text3": me.textEditorCollection[3],
            "text4": me.textEditorCollection[4],
            "text5": me.textEditorCollection[5],
            "text6": me.textEditorCollection[6]
          };
        me.renderSection(section, "#textlayout2", options, "text");
        me.addSectionToKeep();
      break;
    };
  },
  changeAgentLayout : function (layout, me, add) {
    var section = me.modal.find(".js-agents:visible"), options,
      agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
      layout = parseInt(layout);
    agentAbbr = function(agentabbr) {
      var str     = agentabbr;
      var matches = str.match(/\b(\w)/g);           
      var acronym = matches.join('');  
      return acronym.toLowerCase();          
    };
    var layoutName = ($('.js-activate-suboption[element="text"][active="true"]').attr("layout")) == 0 ? "#agentlayout1" : "#agentlayout2";
    switch (layout) {
      case 0:
        options = { 
          "agent": me.template.agentOptions(me, agentData[0], false) 
        };
        me.renderSection(section, layoutName, options, "agent");
        me.agentScheme[0] = parseInt(layout);
      break;
      case 1:
        options = {
            "agent": { 
              "Agent1" : {
                'name' : agentData[0].AgentName + ' & ' + agentData[1].AgentName, 
                'phone': agentAbbr(agentData[0].AgentName) + '. ' + agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + '  ' + agentAbbr(agentData[1].AgentName) + '. ' + agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '    <br />o. ' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""), 
                'email': agentData[0].AgentEmail + ' <br /> ' + agentData[1].AgentEmail,
                'width': '100%',
                'AgentAddressHTML': agentData[0].AddressStreet+' | '+agentData[0].AddressCity+' '+agentData[0].AddressState+' '+agentData[0].AddressZip,
                'Agenturl': agentData[0].AgentUrl.replace(/(^\w+:|^)\/\//, '') + ' | ' + agentData[1].AgentUrl.replace(/(^\w+:|^)\/\//, '')
              } 
            }
        };
        me.renderSection(section, layoutName, options, "agent");
        me.agentScheme[0] = parseInt(layout);
      break;
    }
  },
  agentOptions: function(me, A1, A2, image){
    modifier = function(agent){
      var AgentAddressHTML = agent.AddressStreet+' | '+agent.AddressCity+' '+agent.AddressState+' '+agent.AddressZip;
      return (agent == false) ? false : {
        'name' : agent.AgentName,
        'phone': "c. " + agent.AgentPhonePrimary.replace(/\+1/g,"") + " o. " + agent.AgentPhoneOffice.replace(/\+1/g,""),
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'AgentAddressHTML':AgentAddressHTML, 
        'Agenturl':agent.AgentUrl.replace(/(^\w+:|^)\/\//, '')
      }
    };
    return {'Agent1': modifier(A1)};
  }
}