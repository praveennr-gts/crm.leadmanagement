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
      "agent": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header"        : 'content1',
    "pageoneimage"  : 'content2',
    "pageonelogo"   : 'content3',
    "pagetwoimage"  : 'content4'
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
      'height':'100px',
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
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.pageOneImage(me); 
    me.template.pageOneLogo(me); 
    me.template.pageTwoImage(me); 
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

  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
      var imageWidth = 180,
        imageHeight = 190;
       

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
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, false),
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
