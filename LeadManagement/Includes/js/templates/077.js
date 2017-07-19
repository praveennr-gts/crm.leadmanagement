var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
 "pdfsettings": {
    "page-height" : "8.88in",     //1139
    "page-width" : "11.38in",     //1497
    "page-count" : 2
  },
  "logocolor": 'black',
  "logocolor1": 'white',
 "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.ttf'},
            {name: 'BureauBentonSansMediumSC', file: 'FontBureauBentonSansMediumSC.ttf'},
            {name: 'MercuryDisplayBoldItalic',   file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}], 
  "menu": {
    "header":{
        "active":true,
        "availableOnPage": 1,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"White logo"},
            {"id":1, "active":false, "name":"Blue logo"}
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
        }
      },
    "image": false,
    "text": false,
    "agent": {
      "active":true,
      "availableOnPage": 1,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "pageoneimageone":'content1',
    "pagetwoimageone":'content2',
    "header":'content3'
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
        'text': "offered for "+me.listingData.Price.replace(" ",""),
        'type': "single-row",
        'height': 47
      }];

    //load each section
    me.template.PageOneImageOne(me);
    me.template.changeHeaderLayout("0", me, true, "layout"); 
    me.template.changeAgentLayout("0", me, true, "layout");
  },
  //-------------sections--------------

  changeHeaderLayout : function(layout, me,  add, action) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams; 

        switch (layout) {
          case "0":
            var options = {
                'logo':  { 'url': p.LogoURL1}
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "1":  
            var options = {
                'logo': { 'url': "https://xcelerate-us.s3.amazonaws.com/logos/custom/AtlantaFineHomes/atlantasir.png"} 
            };
            me.renderSection(section, "#headerlayout1", options, "header");        
          break;
        }    
  },
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL1, "width": 359, "height" : 70 }
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },
  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-one:visible"),
    agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        p = me.currentTemplateParams;

        me.storeImages();
        agentAbbr = function(agentabbr) {
      var str     = agentabbr;
      var matches = str.match(/\b(\w)/g);           
      var acronym = matches.join('');  
      return acronym.toLowerCase();          
    };
    switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A1 = p.Agent1, A2 = p.Agent2;
        switch (layout) {
          case "0":
                 var options = {
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],
                          "Logo": { "url": p.LogoURL, "width": 359, "height" : 70 }
                        };
                me.renderSection(section, "#pagetwoimageonelayout1", options, "pagetwoimageone");
          break;
          case "1": 
                 var options = {
                          "agent": { "Agent1" : {
                            'name' : agentData[0].AgentName + ' & <br /> ' + agentData[1].AgentName, 
                            'phone': agentAbbr(agentData[0].AgentName) + '. ' + agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + '  ' + agentAbbr(agentData[1].AgentName) + '. ' + agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '    <br />o. ' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""), 
                            'email': agentData[0].AgentEmail + ' <br /> ' + agentData[1].AgentEmail,
                            'width': '100%',
                            'AgentAddressHTML': agentData[0].AgentAddressHTML.replace(/ <br\s*\/?>/gi,', '),
                            'AgentPadding': '20px 20px 0',
                            'logoPadding': '25px 40px 0'
                          } },
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],
                          "Logo": { "url": p.LogoURL, "width": 359, "height" : 70 }
                        };
                me.renderSection(section, "#pagetwoimageonelayout1", options, "pagetwoimageone");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        // me.template.updateAgentMenu(me);
      break;
    }
  },
 
  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
       

    modifier = function(agent){

      var AgentAddressHTML = agent.AddressStreet+' | '+agent.AddressCity+' '+agent.AddressState+' '+agent.AddressZip;

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName,
        'phone': "c. " + agent.AgentPhonePrimary.replace(/\+1/g,"") + " o. " + agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'AgentAddressHTML':AgentAddressHTML, 
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth,
        'agentProfile': 'Bradford Smith Group&nbsp;&nbsp;|&nbsp;&nbsp;#1 Small Team - Intown',
        'AgentPadding': '20px',
        'logoPadding': '35px 40px 25px 40px'
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}