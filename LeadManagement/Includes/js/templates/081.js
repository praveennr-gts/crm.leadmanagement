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
    "page-width" : "11.25in",      //1464px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "fonts":  [{name: 'GillSansLight', file: 'GillSansLight.ttf'},
            {name: 'BentonSansBold', file: 'BentonSans-Bold.ttf'},
            {name: 'BentonSansRegular', file: 'BentonSansRegular.ttf'},            
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayBold', file: 'MercuryDisplayBold.otf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}],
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
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header"        : 'content1',
    "pageoneimage"  : 'content2',
    "pageonelogo"   : 'content3',
    "pagetwoimage"  : 'content4',
    "agent"         : 'content5',
    "custom"        : 'content6'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
        //console.log('AD: '+AD+' A1: '+A1.AgentName+' A2 ' +A2.AgentName+'A3: '+me.newAgentData[3]);

        var  AgentAddressHTML = AD.AgentAddressHTML.replace(/(<|&lt;)br\s*\/*(>|&gt;)/g,' // ');
    //general parameters
    me.currentTemplateParams = {
      'LogoURLlight': me.new_companyLogo(AD, "white", false), 
      'LogoURLdark': me.new_companyLogo(AD, "black", false), 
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
      'text':me.listingData.Bedroom + ' Bedrooms, '+ me.listingData.BathsFull + ' Bathrooms, FMLS '+me.listingData.IdMLS+ ',  Listed for '+me.listingData.Price ,
      'type': "single-row",
      'color':"#041B4A",
      'fontSize': 22,
      'lineHeight':23,
      'mandatory': false
    }, {
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': 19,
      'lineHeight':20,
      'height':'120px',
      'color':"#041B4A",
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
      'text': me.listingData.AddrCity,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 7,
      'text':me.listingData.AddrState,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 8,
      'text': me.listingData.AddrZip,
      'type': "single-row",
      'mandatory': false
    },{
      'id': 9,
      'text': "JUST LISTED IN THREE Days!",
      'type': "single-row",
      'mandatory': false
    },  {
      'id': 10,
      'text': me.listingData.AddrCity +','+' '+ me.listingData.AddrState +' '+me.listingData.AddrZip,
      'type': "single-row",
      'mandatory': false
    }, {
      'id': 11,
      'text': me.listingData.Address +' '+ me.listingData.AddrCity +','+' '+ me.listingData.AddrState +' '+me.listingData.AddrZip,
      'type': "single-row",
      'mandatory': false
    }, {
      'id': 12,
      'text': "Just<br/>Listed",
      'type': "single-row",
      "lineheight":105,
      "left":75,
      "indent":40,
      'mandatory': false
    },
    {
      'id': 13,
      'text': "Just<br/>Sold",
      'type': "single-row",
      "lineheight":105,
      "left":75,
      "indent":40,
      'mandatory': false
    },
    {
      'id': 14,
      "text" : "Under<br/>Contract",
      "lineheight":105,
      "left":50,
      "indent":50,
      'mandatory': false
    },{
      'id': 15,
      'text': AgentAddressHTML,
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.pageOneImage(me); 
    me.template.pageOneLogo(me); 
    me.template.pageTwoImage(me);
    me.template.changeAgentLayout("0", me, true, "layout");
    me.template.customTextLayout(me);  
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
    
    switch (layout) {
      case "0":
        var options = {
            "text12" : me.textEditorCollection[12]  
        };
        me.textEditorCollection[9].text = "Just Listed in three days!";
        $(".js-text-filtered[data-id='9']").text("Just Listed in three days!");
        me.renderSection(section, "#headerlayout1", options, "header");
        break;
      case "1":  
        var options = {
            "text12" : me.textEditorCollection[13]  
        };
        me.textEditorCollection[9].text = "Just Sold in three days!";
        $(".js-text-filtered[data-id='9']").text("Just Sold in three days!");
        me.renderSection(section, "#headerlayout1", options, "header"); 
      break;
      case "2":  
        var options = {
            "text12" : me.textEditorCollection[14]  
        };
        me.textEditorCollection[9].text = "Under Contract in three days!";
        $(".js-text-filtered[data-id='9']").text("Under Contract in three days!");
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
      "AddrCity": me.textEditorCollection[6],
      "AddrState": me.textEditorCollection[7],
      "AddrZip": me.textEditorCollection[8],
      "text10" : me.textEditorCollection[10]
    };

    me.renderSection(true, null, options, "pageoneimage");
  },
  pageOneLogo : function(me){
    var options = {
      "logo": me.currentTemplateParams.LogoURLlight
    };
    me.renderSection(true, null, options, "pageonelogo");
  },
  pageTwoImage : function(me){
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var p = me.currentTemplateParams;
    A1 = p.Agent1, A2 = p.Agent2;
    var options = {
      "logo": me.currentTemplateParams.LogoURLlight,
      "address": me.textEditorCollection[0],
      "AddrCity": me.textEditorCollection[6],
      "AddrState": me.textEditorCollection[7],
      "AddrZip": me.textEditorCollection[8],
      "desc": me.textEditorCollection[3],
      "customTxt": me.textEditorCollection[9],
      "bedbath": me.textEditorCollection[2],
      "text11" : me.textEditorCollection[11],
      "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL)
    };

    me.renderSection(true, null, options, "pagetwoimage");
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
        var imageWidth = 130, imageHeight = 160;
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
      "logo": me.currentTemplateParams.LogoURLlight,
      "text15": me.textEditorCollection[15]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },
    agentOptions: function(me, agent, showImage, id, containerWidth){
    var imageWidth = 130, imageHeight = 160; 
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