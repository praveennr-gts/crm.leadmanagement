var template = {
  "version": 2,
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "sections":[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"new price", "action":"layout"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"sold","action":"layout"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Editable","action":"layout"},
                 { "id":3, "active":false, "class":"js-activate-suboption", "type":"header", "name":"color logo","action":"layout"}
              ]
           }
        ]
     },
     {//image
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts": false
           }
        ]
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"source",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"listing agent","action":"source"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"current agent","action":"source"}
              ]
           }
        ]
     },
     {//footer
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//themes
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
       },
       {//page
          "active":false,
          "subsections":[
             {
                "title":"floorplan",
                "layouts":false
             }
          ],
          "name": "page"
        }
  ],
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "image":  'content4',
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false;
    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1
    }; 

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content
    switch (layout) {
      case "0":
        var options = {
          title: 'New Price', bgcolor: '#B2111A', color: '#FFF'
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "1":
        var options = {
          title: 'Sold!', bgcolor: '#B2111A', color: '#FFF'
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "2":
        var options = {
          bgcolor: '#FFF', color: '#000',
          text6: {'id': 6, 'text': p.Listing.AddrDisplay , 'words': 4 , 'wordsPerLine': 4}
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "3":
        var options = {
          bgcolor: '#FFF', color: '#000',logo: 'https://xcelerate-us.s3.amazonaws.com/logos/custom/hgchristie/hgchristie-logo-red.png' , text: 'Compliments of ' + p.Agent1.AgentName       
        };
        me.renderSection(section, "#headerlayout2", options, "header");
      break;
    }
  },
  changeAgentLayout : function (layout, me, add, action) {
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
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var l = me.currentTemplateParams.Listing, words = 40;
    
    var options = {
       text3: {'id': 0, 'text': (me.getEditorText({'id': 0, 'words': words}) != '') ? me.getEditorText({'id': 0, 'words': words}) : l.CommentsLong, 'words': words , 'wordsPerLine': 8 ,'SeoURL': l.SeoURL },
       text4: {'id': 4, 
               'bedroom': l.Bedroom,
               'baths':   l.BathsFull,
               'price':   l.Price,
               'charges': l.RealEstateTaxMonthly,
               'type':    l.DecodePropertyType,
               'surface': l.SqFeetInteriorDisplay + ' sq. ft.',
               'mls':     l.IdMLS,
               'BuiltYear': l.BuiltYear,}
    };

    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-image:visible");
    var p = me.currentTemplateParams;
    me.storeImages();

    //          H  , W   , h  , w 
    var size = [400, 568, 118, 189]; 
    var images = me.renderImage(size);

    var options = {
           text1: { 'id': 1, 'text': p.Listing.Address, 'width': 300},
           text2: { 'id': 2, 'text': p.Listing.AddrCity, 'width': 400},
           text5: { 'id': 5, 'price': p.Listing.Price},
           IMAGE: { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] , SeoURL: p.Listing.SeoURL },
           small: { 'images': [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], containerwidth:size[3],                  padding: '0 4px 0 0', SeoURL: p.Listing.SeoURL},
                              {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], containerwidth:size[3]+1, padding: '0 4px 0 4px', SeoURL: p.Listing.SeoURL},
                              {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], containerwidth:size[3]+1, padding: '0 0 0 4px', SeoURL: p.Listing.SeoURL}] 
                      }
        };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
        modifier('layout',  1, 'available', true );
    }
    console.log(me.agentScheme);
  },

  agentOptions: function(me, A1, image){
    var imageWidth = 100,
        imageHeight = 120,
        FacebookUrl = me.currentTemplateParams.DefaultAgent.FacebookUrl,
        InstagramUrl = me.currentTemplateParams.DefaultAgent.InstagramUrl,
        LinkedInUrl = me.currentTemplateParams.DefaultAgent.LinkedInUrl,
        TwitterUrl = me.currentTemplateParams.DefaultAgent.TwitterUrl
    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
            'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
            'AgentUrl': a.AgentUrl,
            'AdvertiserName': a.AdvertiserName,
            'imageWidth': imageWidth,
            'imageHeight': imageHeight,
            'FacebookUrl': (FacebookUrl) ? FacebookUrl : false,
            'InstagramUrl': (InstagramUrl) ? InstagramUrl : false,
            'LinkedInUrl': (LinkedInUrl) ? LinkedInUrl : false,
            'TwitterUrl': (TwitterUrl) ? TwitterUrl : false
      }
    };
    return { 'Agent1': modifier(A1) }
  },
  
  changeData: function(me, schemeNumber, layout, section, conditions){
    var p = me.currentTemplateParams,
        A1   = conditions[0] || p.Agent1 == false ? p.DefaultAgent : p.Agent1,    
        img  = conditions[2] ? true : false,
        name = "#agentlayout1";
        options = me.template.agentOptions(me, A1, img);      //generated JSON for the mustache template

    me.renderSection(section, name, options, "agent");            //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);              //update scheme
    me.template.updateAgentMenu(me);                              //update UI
  },
  
  textEditor : function(e, me){
    var el = $(e.currentTarget),
        content = '',
        listingData = me.listingData;
    var x = [], y = [], i;

    $.each($(".js-property-details tr"), function(index, value ) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for ( i=0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
        '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
            '<div class="js-add-info add-info">Add new</div>' +
            '<div class="wrap-btn">' +
                '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
            '</div>' +
            '<div class="js-info-overlay info-overlay">'+
              '<div><input name="name" type="text" placeholder="Name"></div>' +
              '<div><input name="value" type="text" placeholder="Value"></div>' +
              '<div>' +
                '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
                '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
              '</div>' +
            '</div>'
        '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
        $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function () {
        $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function () {
        $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function () {
        var content = '',i = 0,j = 0,x = [],y = [],color;
        $.each($(".js-editing-textarea > div"), function(index, value ) {
          if ($(value).find('input').val() != ''){
            x[index] = $(value).find('input').val();
            y[index] = $(value).find('label').text().toUpperCase();
          };
        });
        $(".js-edit-box").remove();
        for ( i=0; i < x.length; i++) {
          color =  (i % 2 === 0)  ? '#796F6E' : '#958A88';
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td height="20" width="173" align="left" style="padding:12px 15px; letter-spacing: 1pt;">'+y[i]+'</td><td height="20" width="175" align="left" style="padding:12px 15px; border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 21px;">'+ x[i] +'</td></tr>' : '';
        };
        $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 10){
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function () {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">'+ name +'</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function () {
      $(".js-info-overlay").hide();
    });
  }

}