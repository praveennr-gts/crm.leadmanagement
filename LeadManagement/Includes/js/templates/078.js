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
    "page-height" : "5.75in",     //748px
    "page-width" : "11.25in",     //1463px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSansBold', file: 'BentonSans-Bold.otf'},
            {name: 'BentonSans-Light', file: 'BentonSans-Light.otf'},
            {name: 'MercuryDisplayBold', file: 'MercuryDisplayBold.otf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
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
      "image": false,
      "text": false,
      "agent": {
        "active": true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
          ]
        }
      },
      "footer":false,
      "theme":false,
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
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    numberToWords = function(integer) {
      switch (parseInt(integer)) {
        case 0: return "zero";
        case 1: return "one";
        case 2: return "two";
        case 3: return "three";
        case 4: return "four";
        case 5: return "five";
        case 6: return "six";
        case 7: return "seven";
        case 8: return "eight";
        case 9: return "nine";
        default: return integer;
      }
    };

    var bedroomText =  (me.listingData.Bedroom>1) ? ' bedrooms • ' : ' bedroom • ',
        bedroom = numberToWords(me.listingData.Bedroom),
        bathFText = (me.listingData.BathsFull>1) ? ' FULL bathrooms • ' : ' FULL bathroom • ',
        bathF = numberToWords(me.listingData.BathsFull),
        bathHText = (me.listingData.BathsPartial>1) ? ' half bathrooms' : ' half bathroom',
        bathH = numberToWords(me.listingData.BathsPartial),
        AgentAddressHTML = AD.AgentAddressHTML.replace(/(<|&lt;)br\s*\/*(>|&gt;)/g,' // '),
        // AgentAddressHTML = AD.AddressStreet+' // '+AD.AddressCity+', '+AD.AddressState+' '+AD.AddressZip,
        propertyDescription = me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description");

    me.textEditorCollection = [{
      'id': 0,
      'text': 'UNDER CONTRACT IN 24 HOURS! • ' + me.listingData.Address  + ', ' +  me.listingData.AddrCity + ', ' + me.listingData.AddrState + ' ' + me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.AddrCity + ', ' + me.listingData.AddrState + ' ' + me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 2,
      'text': propertyDescription,
      'type': "property-description"
    },{
      'id': 3,
      'text': 'Offered for ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': AgentAddressHTML,
      'type': "single-row"
    }, {
      'id': 5,
      'text': bedroom + bedroomText + bathF + bathFText + bathH + bathHText,
      'type': 'single-row'
    }, {
      'id': 6,
      'text': 'FMLS ' + me.listingData.IdMLS,
      'type': "single-row"
    },{
      'id': 7,
      'text': 'UNDER CONTRACT IN FIVE DAYS!',
      'type': "single-row"
    }];
    //load each section
    // me.template.changeImageLayout("0", me, true); 
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout"); //agent layout has the description text
    me.template.customTextLayout(me);
  },

  //-------------sections--------------

  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content    
    switch (layout) {
      case "0":
        me.textEditorCollection[0].text = 'JUST LISTED IN 24 HOURS! • ' + me.listingData.Address  + ', ' +  me.listingData.AddrCity + ', ' + me.listingData.AddrState + ' ' + me.listingData.AddrZip;
        me.textEditorCollection[7].text = "JUST LISTED IN FIVE DAYS!";
        $(".js-text-filtered[data-id='7']").text("JUST LISTED IN FIVE DAYS!");

        var options = {
            'text0': me.textEditorCollection[0]
        };

        me.renderSection(section, "#headerlayout1", options, "header");  
        break;
      case "1":  
        me.textEditorCollection[0].text = 'JUST SOLD IN 24 HOURS! • ' + me.listingData.Address  + ', ' +  me.listingData.AddrCity + ', ' + me.listingData.AddrState + ' ' + me.listingData.AddrZip;
        me.textEditorCollection[7].text = "JUST SOLD IN FIVE DAYS!";
        $(".js-text-filtered[data-id='7']").text("JUST SOLD IN FIVE DAYS!");

        var options = {
            'text0': me.textEditorCollection[0]
        };

        me.renderSection(section, "#headerlayout1", options, "header");        
      break;
      case "2":  
        me.textEditorCollection[0].text = 'UNDER CONTRACT IN 24 HOURS! • ' + me.listingData.Address  + ', ' +  me.listingData.AddrCity + ', ' + me.listingData.AddrState + ' ' + me.listingData.AddrZip;
        me.textEditorCollection[7].text = "UNDER CONTRACT SOLD IN FIVE DAYS!";
        $(".js-text-filtered[data-id='7']").text("UNDER CONTRACT IN FIVE DAYS!");

        var options = {
            'text0': me.textEditorCollection[0]
        };

        me.renderSection(section, "#headerlayout1", options, "header");          
      break;
      }
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;
    me.storeImages();
    //          H  , W   
    // var size = [585, 1074]; 
    var size = [633, 1463]; 
    var images = me.renderImage(size);
    var options = {
      'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
      'logo': { 'url': p.LogoURLWhite}
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3],
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      'text7': me.textEditorCollection[7]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout), showTitle;

    agentAbbr = function(agentabbr) {
      var str     = agentabbr;
      var matches = str.match(/\b(\w)/g);           
      var acronym = matches.join('');  
      return acronym.toLowerCase();          
    };

    if (action == "layout") me.selectedAgentLayout = layout;
    if (action == "content") me.selectedAgentContent = layout;

    var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;

    switch (parseInt(me.selectedAgentLayout)) {
      case 0:
        options = {
          "agent": me.template.agentOptions(me, agentData[0], showImage, 0, "100%") 
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
      case 1:
        var imageWidth = 80, imageHeight = 110;
        options = {
          "agent": {
            'name' : agentData[0].AgentName + ' & ' + agentData[1].AgentName, 
            'phone': agentAbbr(agentData[0].AgentName)+'.&nbsp;'+ agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + '&nbsp;&nbsp;' + agentAbbr(agentData[1].AgentName)+'.&nbsp;'+ agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '&nbsp;&nbsp;o.&nbsp;' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""),
            'email': agentData[0].AgentEmail + ' ' + agentData[1].AgentEmail,
            'imageL': (agentData[0].AgentPhoto == undefined || agentData[0].AgentPhoto == '' || showImage == false) ? false : agentData[0].AgentPhoto,
            'imageR': (agentData[1].AgentPhoto == undefined || agentData[1].AgentPhoto == '' || showImage == false) ? false : agentData[1].AgentPhoto,
            'width': '100%',
            'imageWidth': imageWidth,
            'imageHeight': imageHeight
          }
        };
        me.renderSection(section, "#agentlayout2", options, "agent");
        break;
    }
  },

  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": p.LogoURLWhite},
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },

  agentOptions: function(me, agent, showImage, id, containerWidth){
    var imageWidth = 80, imageHeight = 110; 
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName,
        'phone': 'c.&nbsp;' + agent.AgentPhonePrimary.replace(/\+1/g,"") + '&nbsp;&nbsp;|&nbsp;o.&nbsp;' + agent.AgentPhoneOffice.replace(/\+1/g,""),
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url'  : agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return modifier(agent);
  }
}