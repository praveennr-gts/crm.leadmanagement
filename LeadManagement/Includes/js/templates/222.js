var template = {                   //Warburg Listing Announcement
  "version": 2.1,
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,                   
    "text": 0                      
  },
  "imageasbackground": false,
  "multipleagents": true, 
  "hasLayoutsInComponentsFolder": true,
  "headerOptionsContent" : 0,
  "headerOptionsLayout" : 0,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},{name: 'FreigSanMedSC', file: 'FreigSanMedSC.otf'}],
  "menu": {
    "header":{
      "active":true,
      "content":{
        "options":[
            {"id":0, "active":false , "name":"New Listing Eblast"},
            {"id":1, "active":true, "name":"Open House"}
          ]
      },
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"Light"},
          {"id":1, "active":false, "name":"Dark"}
        ]
      }
    },
    "image":false,
    "text":false,
    "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"one agent"},
            {"id":1, "active":false, "name":"two agents"},
            {"id":2, "active":false, "name":"three agents"}
          ]
        },
        "content":false,
        "source":false
      },
    "theme":false,
    "page":false
  },
  "config": { 
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "footer": 'content4' 
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent
  
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

    //console.log("me.."+ JSON.stringify(me.listingData));
    var date1="", date2="", time1="", p = me.currentTemplateParams, OpenHouse;
       
    if(p.Listing.OpenHouseTime != '' && p.Listing.OpenHouseTime != null)
    {
      time1 = ""+p.Listing.OpenHouseTime;
    }
    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    if(p.Listing.OpenHouseDate != '' && p.Listing.OpenHouseDate != null)
      {
        date1 = p.Listing.OpenHouseDate;
        var date1_split = date1.split("/");
        date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+", "+date1_split[2];
      }
    if(date1 != '' && time1 != '')   
      OpenHouse = date1 +', '+ time1;

    me.textEditorCollection = [{
      'id': 0,
      'neighborhood' : me.listingData.Neighborhood,
      'address': me.listingData.Address,
      // 'type': "single-row"
    }, {
      'id': 1,
      'neighborhood' : me.listingData.Neighborhood,
      'address': me.listingData.Address,
      'openhouse': OpenHouse
      // 'type': "single-row"
    }, {
      'id': 2,
      'bedroom': me.listingData.Bedroom,
      'baths':   me.listingData.BathsFull,
      'totalRooms': parseInt(me.listingData.BathsFull) + parseInt(me.listingData.Bedroom),
      'price':   me.listingData.Price,
      'tax': me.listingData.RealEstateTaxAnnual,
      'cc': (me.listingData.MonthlyCCMaintainence != '') ? me.listingData.MonthlyCCMaintainence : ' - ',
      'type':    me.listingData.DecodePropertyType,
      'surface': me.listingData.SqFeetInteriorDisplay.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ","),
      'amenities': me.listingData.Inclusions.split(",").join(";<br>") ,
      'mls':     me.listingData.IdMLS,
      'chargesText': ((me.listingData.DecodePropertyType == "Condominium" || me.listingData.DecodePropertyType == "Condo") ? 'Common Charge' : ((me.listingData.DecodePropertyType == "Coop" || me.listingData.DecodePropertyType == "Cooperative" || me.listingData.DecodePropertyType == "Co-op") ? 'Maintenance' : false)),
      'bedroomText': ((me.listingData.Bedroom)>1) ? 'Beds' : 'Bed',
      'bathText': ((me.listingData.BathsFull)>1) ? 'Baths' : 'Bath'
    }, {
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'width': 400,
      'SeoURL': me.listingData.SeoURL,
      'AddrDisplay': me.listingData.AddrDisplay
     }];

     me.template.headerOptionsLayout = 0;
     me.template.headerOptionsContent = 0;
    //load each section
    me.template.changeHeaderLayout("0", me, true, "content"); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeFooterLayout("0", me, true);

  },
  changeHeaderLayout : function(layout, me, add, action) {    
    var section = (add == true) ? true : me.modal.find(".js-header:visible");

     switch (action){
      //LAYOUT
      case "layout":
        switch (layout) {
          case "0":
            me.template.headerOptionsLayout = 0;
            me.template.updateHeaderMenu(me,section);
          break;
          case "1":
            me.template.headerOptionsLayout = 1;
            me.template.updateHeaderMenu(me,section);
          break;
        }
        break;
      //CONTENT
      case "content":
        switch (layout) {
          case "0":
                me.template.headerOptionsContent = 0;
                me.template.updateHeaderMenu(me,section);
          break;
          case "1":
                me.template.headerOptionsContent = 1;
                me.template.updateHeaderMenu(me,section);
          break;
        }
      break;
    }
  },
  updateHeaderMenu : function(me, section){

    var optionsLayout = {
      title: (me.template.headerOptionsContent == 0)? "New Listing." : "Open House.",
      text0: (me.template.headerOptionsContent == 0)? me.textEditorCollection[0] : me.textEditorCollection[1]
    };

    var optionsContent = {
        bgColor: (me.template.headerOptionsLayout == 0)? "#fcf8f5" : "#7B716F",
        txtColor1: (me.template.headerOptionsLayout == 0)? "#7B716F": "#FFF",
        txtColor2: "#bebcb3"
    };

    var options = $.extend(optionsContent, optionsLayout);

    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var options = {
       text2: me.textEditorCollection[2],
       text3: me.textEditorCollection[3]
     };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeFooterLayout : function(layout, me, add) {
    var section = add;
    var options = {
        logo: "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-red.png",
     };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },
  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout);

    var showingAgent = function(){
      showShowingAgentText ? 
          $.extend(agentData[id], {'ShowingAgent': true}) :
          $.extend(agentData[id], {'ShowingAgent': false});
    };

    if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
    if (action=="content") me.selectedAgentContent = layout;

    if (id != undefined){
      if (selectedAgentData != undefined) {
        $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
        agentData[id] = selectedAgentData;
      };
      showingAgent();
    };

    var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
    switch (parseInt(me.selectedAgentLayout)) {
        case 0:
          options = { 
            "Agent1": me.template.agentOptions(me, agentData[0], showImage, 115, 135, 0, 400) 
          };

          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case 1:
          options = {
                "Agent1": me.template.agentOptions(me, agentData[0], showImage, 115, 135, 0, 537), 
                "Agent2": me.template.agentOptions(me, agentData[1], showImage, 115, 135, 1, 537) 
          }; 
          //console.log("options2.."+JSON.stringify(options));
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case 2:
          options = {
              "Agent1": me.template.agentOptions(me, agentData[0], showImage, 115, 135, 0, 355),
              "Agent2": me.template.agentOptions(me, agentData[1], showImage, 115, 135, 1, 354),
              "Agent3": me.template.agentOptions(me, agentData[2], showImage, 115, 135, 2, 355)
          }; 

          me.renderSection(section, "#agentlayout2", options, "agent");
        break;
    }
    me.addAgentEditButtons();
  },
  agentOptions: function(me, agent, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'AgentName' : agent.AgentName, 
        'AgentPhonePrimary': (((agent.AgentPhonePrimary.replace(/\+1/g,"").toString()).length) > 0) ? 'O: '+ agent.AgentPhonePrimary.replace(/\+1/g,"") + ((((agent.AgentPhoneOffice.replace(/\+1/g,"").toString()).length) > 0) ? ' | M: '+(agent.AgentPhoneOffice.replace(/\+1/g,"").toString()) : '' ): '', 
        'AgentTitle': agent.AgentTitle, 
        'AgentEmail': agent.AgentEmail, 
        'AgentPhoto': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  },
}