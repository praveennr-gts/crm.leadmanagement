var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": { //resolution 130.2
    "page-height" : "5.75in",    //749px
    "page-width" : "8.75in",      //1139px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "fonts": [{name: 'GillSansLightItalic', file: 'GillSansLightItalic.ttf'},
            {name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
             {name: 'GillSansMt', file: 'GillSansMt.ttf'},
            {name: 'GillSansLight', file: 'GillSansLight.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'},
            {name: 'MinionProRegular', file: 'MinionProRegular.otf'},
            {name: 'MinionProBldIt', file: 'MinionProBoldItalic.ttf'}],
  "menu": {
      "cover":false,
      "header":{
        "active":true,
        "availableOnPage": 1,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"Just Listed"},
            {"id":1, "active":false, "name":"Just Sold"},
            {"id":2, "active":false, "name":"Under Contract"}
          ]
        }
      },
      "text":false,
      "agent": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header" :   'content1',
    "pagetwoimage" :   'content2',
    "pagetwotext"  :   'content3'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
        //console.log('AD: '+AD+' A1: '+A1.AgentName+' A2 ' +A2.AgentName+'A3: '+me.newAgentData[3]);
    //general parameters
    me.currentTemplateParams = {
      'LogoURLlight': me.new_companyLogo(AD, "white", true), 
      'LogoURLdark': me.new_companyLogo(AD, "black", true), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 1,
      'text': me.listingData.AddressDisplay,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 2,
      'height':'30px',
      'width':600,
      'text':me.listingData.Bedroom + ' BEDROOM, '+ me.listingData.BathsFull + ' BATHROOM, FMLS '+me.listingData.IdMLS+ ',  OFFERED FOR '+me.listingData.Price ,
      'type': "single-row",
      'color':"#242021",
      'fontSize': 19,
      'lineHeight':22,
      'mandatory': false
    }, {
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': 19,
      'lineHeight':23,
      'height':'165px',
      'width':600,
      'color':"#424042",
      'mandatory': false
    },{
      'id': 4,
      'text': me.listingData.AddrDisplay,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 5,
      'text': "Offered for "+me.listingData.Price,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 6,
      'text': "BRADFORD SMITH GROUP",
      'type': "single-row",
      'mandatory': false
    },{
      'id': 7,
      'text': "We were able to put this One River Place residence under contract in four days.",
      'type': "multiple-row",
      'mandatory': false
    }, {
      'id': 8,
      'text': "Just<br/>Listed",
      'type': "single-row",
      'mandatory': false
    }, {
      'id': 9,
      'text': "Just<br/>Sold",
      'type': "single-row",
      'mandatory': false
    }, {
      'id': 10,
      'text': "Under<br/>Contract",
      'type': "single-row",
      'mandatory': false
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    //me.template.pageOneImage(me); 
    me.template.pageTwoImage(me); 
    me.template.pageTwoText(me); 
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content    
    switch (layout) {
      case "0":
        var options = {
           "logo": me.currentTemplateParams.LogoURLdark,
            "address": me.textEditorCollection[0],
            "title": me.textEditorCollection[4],
            "price": me.textEditorCollection[5],
            "text6" : me.textEditorCollection[6],
            "text8" : me.textEditorCollection[8]
        };
        me.renderSection(section, "#headerlayout1", options, "header");
        break;
      case "1":  
        var options = {
           "logo": me.currentTemplateParams.LogoURLdark,
            "address": me.textEditorCollection[0],
            "title": me.textEditorCollection[4],
            "price": me.textEditorCollection[5],
            "text6" : me.textEditorCollection[6],
            "text8" : me.textEditorCollection[9]
        };
        me.renderSection(section, "#headerlayout1", options, "header");        
      break;
      case "2":  
        var options = {
           "logo": me.currentTemplateParams.LogoURLdark,
            "address": me.textEditorCollection[0],
            "title": me.textEditorCollection[4],
            "price": me.textEditorCollection[5],
            "text6" : me.textEditorCollection[6],
            "text8" : me.textEditorCollection[10]
        };
        me.renderSection(section, "#headerlayout1", options, "header");        
      break;
      }
  },
  pageOneImage : function(me){
    var options = {
      "logo": me.currentTemplateParams.LogoURLdark,
      "address": me.textEditorCollection[0],
      "title": me.textEditorCollection[4],
      "price": me.textEditorCollection[5],
      "text6" : me.textEditorCollection[6]
    };
    me.renderSection(true, null, options, "pageoneimage");
  },

  pageTwoImage : function(me){
    var options = {
      "logo": me.currentTemplateParams.LogoURLlight,
      "address": me.textEditorCollection[1]
    };
    me.renderSection(true, null, options, "pagetwoimage");
  },

  pageTwoText : function(me){
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var p = me.currentTemplateParams;
    A1 = p.Agent1, A2 = p.Agent2;
    var options = {
      "logo": me.currentTemplateParams.LogoURLlight,
      "desc": me.textEditorCollection[3],
      "bedbath": me.textEditorCollection[2],
      "text7" : me.textEditorCollection[7],
      "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL)
    };
        
    me.renderSection(true, null, options, "pagetwotext");
  },

  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
       

    modifier = function(agent){
       var agentName1Abbr = "", agentNameAbbr = [];
        (/\s/.test($.trim(agent.AgentName))) ? agentNameAbbr = $.trim(agent.AgentName).split(' ') : agentNameAbbr.push($.trim(agent.AgentName));
       for (var i = 0; i < agentNameAbbr.length ; i++) {
         agentName1Abbr += agentNameAbbr[i].charAt(0);
       }

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'agentNameAbbr': agentName1Abbr.toLowerCase(),
        'phone': agent.AgentPhonePrimary,
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'AgentAddressHTML': agent.AgentAddressHTML, 
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  }
  
}