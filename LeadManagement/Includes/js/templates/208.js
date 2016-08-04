var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": false,
  "sections":[
   {//header
      "active":true,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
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
            "layouts":false
         }
      ]
   },
   {//agent
      "active":false,
      "subsections":[
         {
            "title":"content",
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-content", "type":"agent", "name":"standard a"},
               { "id":1, "active":false, "class":"js-agent-content", "type":"agent", "name":"standard b"}
            ]
         },
         {
            "title":"source",
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"listing agent"},
               { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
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
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"theme", "name":"marine blue"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"burgundy"},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"wine berry"}
            ]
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
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        // console.log(listingData);
        var reg1 = /<\/?[^>]+(>|$)/g ; //empty html tags
        main.find($(".js-property-description")).html(listingData.CommentsLong.replace(reg1, ""));

        el = main.find(".js-property-address2");
          if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity+","+listingData.AddrStateAbbr+" "+listingData.AddrZip);

        el = main.find(".address");
        el.empty();
        (listingData.Address != '' && listingData.Address != null) ? el.text(listingData.Address) : el.remove();

        // el = main.find(".address");
        // el.empty();
        // (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text("Price: " + listingData.Price) : el.remove();
        
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS) : el.remove();
        
        el = main.find(".bedrooms");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text("Bedrooms: " + listingData.Bedroom) : el.remove();
        
        el = main.find(".baths");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text("Bathroom: " + listingData.BathsCombined) : el.remove();
        
        el = main.find(".built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text("Year Built: " + listingData.BuiltYear) : el.remove(); 
        
        el = main.find(".sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.remove(); 
        
        el = main.find(".openhouse");
        el.empty();
        var date1="",date2="",time1="";
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        if(listingData.OpenHouseDate != '' && listingData.OpenHouseDate != null) {
            date1 = listingData.OpenHouseDate;
            var date1_split = date1.split("/");
            date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1];
          }
        if(listingData.OpenHouseDate2 != '' && listingData.OpenHouseDate2 != null) {
            date2 = listingData.OpenHouseDate2;
            var date2_split = date2.split("/");
            date2 = "- "+date2_split[1];
          }
        if(listingData.OpenHouseTime != '' && listingData.OpenHouseTime != null) {
            time1 = ", "+listingData.OpenHouseTime;
          }
        if(date1 != '' || date2 != '' || time1 != '')   
        el.html("Open House: <br />"+date1+date2+time1);

      el = main.find($(".js-agent-phoneM"));
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('Cell:' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phoneO"));
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('Office:' + agentData.AgentPhoneOffice);
        };
                
         var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

        el = main.find(".js-agent-offcaddr");
        el.empty();
        (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null)? el.text(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, "")): el.remove(); 

        el = main.find(".js-agent-offcname");
        el.empty();
        (listingData.AdvertiserName != '' && listingData.AdvertiserName != null)? el.text(listingData.AdvertiserName): el.remove(); 

          el = main.find($(".js-agent-address"));
        el.empty();
        if (agentData.AgentAddressHTML != '' && el != undefined && agentData.AgentAddressHTML != null) {
            el.append(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };

        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text( listingData.BathsCombined) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty(); 
        
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay + ' sq.ft.'): el.empty(); 

        var content = '';
        var x = ['Bedrooms:', 'Bathrooms:', listingData.SqFeetInteriorDisplay,'Year Built:'];
        var y = [listingData.Bedroom, listingData.BathsCombined, 'sq. ft.', listingData.BuiltYear];

        for ( i=0; i < x.length; i++) {
          switch(x[i]) {
            case 'INTERIOR AREA':
              units = 'SF';
            break;
            case 'LAND AREA':
              units = 'Acres';
            break;
            default:
              units = '';
          };
          content += (y[i] != '' && y[i] != null) ? '<tr><td >'+ x[i] +'</td><td style="word-break: break-word;">'+ y[i] + ' ' + units +'</td></tr>' : '';   
        };

        main.find(".js-property-details").html(content);

        me.companyLogo(me.agentData, ".js-header-logo", "black");

        me.addAgentData(agentData);
   },
  textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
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
            '<div class="js-edit-box edit-box small" style="min-height: 120px;"">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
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
              var content = '';
              var i = 0;
              var j = 0;
              var x = [];
              var y = [];
            $.each($(".js-editing-textarea > div"), function(index, value ) {
              if ($(value).find('input').val() != ''){
                x[index] = $(value).find('input').val();
                y[index] = $(value).find('label').text().toUpperCase();
              };
            });
            $(".js-edit-box").remove();
            for ( i=0; i < x.length; i++) {
              content += (x[i] != '' && x[i] != null) ? '<tr><td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;" width="50%">'+ y[i] +'</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;" width="48%">'+ x[i] + '</td></tr>' : '';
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
            $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">'+ name +' :</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
          };
          overlay.find("input").val('');
          overlay.hide();
        });

        $('.js-cancel-adding').on('click', function () {
          $(".js-info-overlay").hide();
        });
        
   },
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td>'+
           '<table cellpadding="0" cellspacing="0" border="0" width="600" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
              '<tr>'+
                 '<td>'+
                    '<table cellpadding="0" cellspacing="0" border="0" width="600">'+
                       '<tr>'+
                          '<td width="100%" height="15" bgcolor="#501e2f" style="background-color:#501e2f; line-height:15px; font-size:15px;">&nbsp;</td>'+
                       '</tr>'+                       
                       '<tr>'+
                          '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-top:3px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-big-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="350" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                       '</tr>'+                       
                       '<tr>'+
                          '<td width="600" height="82" bgcolor="#fbecd6" style="background-color:#fbecd6;"><img style="display:block; color:#501e2f; font-family:  &#39;Georgia&#39;, &#39;Times New Roman &#39;, &#39;sans-serif &#39;; font-size: 30px;" src="https://s3.amazonaws.com/gtsmedia/[1cc97332-9ae4-473d-8b9a-9f6abe14e972]bhhsnj_OpenHouse.jpg" title="bhhsnj_OpenHouse.jpg" border="0" width="600" height="82" alt="Open House"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td>'+
                             '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                '<tr>'+
                                   '<td valign="top" style="vertical-align:top;">'+
                                      '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                         '<tr>'+
                                            '<td class="openhouse"  width="370" style="padding-left:50px; padding-right:30px; padding-top:30px; color:#333333; font-size: 13px; line-height:1.4; font-weight:bold;font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;;">'+
                                            '</td>'+
                                         '</tr>'+
                                         '<tr>'+
                                            '<td width="100%" height="4" style="line-height:4px; font-size:4px;">&nbsp;</td>'+
                                         '</tr>'+
                                         '<tr>'+
                                            '<td width="370" style="padding-left:50px; padding-right:30px; padding-bottom:20px; color:#333333; font-size: 13px; line-height:1.4; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;;font-weight:bold;">'+
                                               '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                                 '<tr>'+
                                                  '<td style="font-style:italic;font-weight:normal;font-family: Georgia, Times New Roman, serif; font-size:16px; color:#501e2f;"><p><span class="address"></span><br>'+
                                                  '<span class="js-property-address2"></span></p></td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                    '<td width="100%" height="4" style="line-height:4px; font-size:4px;">&nbsp;</td>'+
                                                 '</tr>'+
                                                  '<tr>'+
                                                   '<td class="js-property-description" style="font-weight:normal;padding-top:6px"></td>'+
                                                  '</tr>'+
                                                  '<tr>' +
                                                    '<td style="color:#333333; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 0px 0 0px;line-height:1.35" width="100%"><p><strong>Bedrooms: <span style="color:#333333;" class="js-property-bedroom"></span> <br /> Bathrooms: <span style="color:#333333;" class="js-property-bathroom"></span><br /><span style="color:#333333;" class="js-property-sqft"></span><br />Year Built: <span style="color:#333333;" class="js-property-built"></p></strong></td>'+
                                                  '</tr>' +
                                                  '<tr>'+
                                                   '<td class="price" style="font-size:18px; color:#501e2f;padding-top:7px;">$0</td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                    '<td width="100%" height="4" style="line-height:4px; font-size:4px;">&nbsp;</td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                   '<td class="mls" style="font-size:10px;font-weight:normal;padding-top:7px;"></td>'+
                                                  '</tr>'+
                                               '</table>'+
                                            '</td>'+
                                         '</tr>'+
                                      '</table>'+
                                   '</td>'+
                                   '<td valign="top" style="vertical-align:top;">'+
                                      '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                         '<tr>'+
                                            '<td class="js-header-logo" width="230" style="text-align:center; padding-top:24px; padding-right:10px; padding-bottom:30px;"></td>'+
                                         '</tr>'+
                                         '<tr>'+
                                            '<td width="220" style="text-align:center; padding-bottom:20px;">'+
                                               '<table width="200" cellpadding="0" cellspacing="0" border="0">'+
                                                  '<tr>'+
                                                     '<td class="js-agent-photo" height="89" align="center" style="text-align:center;"></td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                     '<td height="8"></td>'+
                                                  '</tr>'+
                                                  '<tr>'+
                                                     '<td>'+
                                                        '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                                           '<tr>'+
                                                              '<td width="5" height="5"><img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="5" height="5"></td>'+
                                                              '<td width="100%">'+
                                                                 '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                                                    '<tr>'+
                                                                       '<td style="color:#501e2f; font-size: 12px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; font-weight:bold; text-align:center;" class="js-agent-name"></td>'+
                                                                    '</tr>'+
                                                                    // '<tr>'+
                                                                    //    '<td height="2"></td>'+
                                                                    // '</tr>'+
                                                                    '<tr>'+
                                                                      '<td style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;">'+
                                                                        '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-title" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-phoneM" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-phoneO" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-offcname" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-offcaddr" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-email" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+
                                                                           '<tr>'+
                                                                            '<td class="website" style="color:#000000; font-size: 10px; line-height: 125%; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;"> </td>'+
                                                                           '</tr>'+ 
                                                                          '</table>'+
                                                                       '</td>'+
                                                                    '</tr>'+
                                                                    '<tr>'+
                                                                       '<td height="16"></td>'+
                                                                    '</tr>'+
                                                                    '<tr>'+
                                                                      '<td width="100%" height="24" align="center" style="text-align:center;"><a href="#" class="fburl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Facebook"  /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="twitterurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="instaurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#000000;" alt="Visit me on Instagram" /></a></td>'+
                                                                    '</tr>'+
                                                                 '</table>'+
                                                              '</td>'+
                                                              '<td width="5" height="5"><img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="5" height="5"></td>'+
                                                           '</tr>'+
                                                        '</table>'+
                                                     '</td>'+
                                                  '</tr>'+
                                               '</table>'+
                                            '</td>'+
                                         '</tr>'+
                                      '</table>'+
                                   '</td>'+
                                '</tr>'+
                             '</table>'+
                          '</td>'+
                       '</tr>'+
                    '</table>'+
                    '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                       '<tr>'+
                          '<td width="100%" height="15" style="line-height:15px; font-size:15px;">&nbsp;</td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td>'+
                             '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                                '<tr>'+
                                  '<td height="25" width="108"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="108" />'+
                                  '</td>'+
                                  '<td height="25" style="border-right:1px solid #cdcdcd;" width="95"><a  track-click="false" href="https://www.facebook.com/sharer/sharer.php?u={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Facebook Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[ed300ca2-8851-4ed1-9086-33288d231931]facebook.jpg" style="display:block;" width="95" /></a>'+
                                  '</td>'+
                                  '<td height="25" style="border-right:1px solid #cdcdcd;" width="91"><a  track-click="false" href="https://twitter.com/home?status={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Tweet" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[14933b21-0859-437f-8601-aea5c2091493]twitter.jpg" style="display:block;" width="91" /> </a>'+
                                  '</td>'+
                                  '<td height="25" style="border-right:1px solid #cdcdcd;" width="89"><a  track-click="false" href="https://www.linkedin.com/shareArticle?mini=true&url={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Linkedin Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[b52fa68c-2f2e-4559-8a91-fc88fb5cc972]linkedin.jpg" style="display:block;" width="89" /> </a>'+
                                  '</td>'+
                                  '<td height="25" width="105"><a track-click="false" href="mailto:?&subject=&body={CampaignPublicAccessUrl}" style="color: #444444;"><img alt="Forward" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[95a3a4f4-3e27-426f-8b51-b4ff42749083]mail.jpg" style="display:block;" width="105" /> </a>'+
                                  '</td>'+
                                  '<td height="25" width="109"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="109" />'+
                                  '</td>'+
                                '</tr>'+
                             '</table>'+
                          '</td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td width="100%" height="10" style="line-height:10px; font-size:10px;">&nbsp;</td>'+
                       '</tr>'+
                    '</table>'+
                    '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
                       '<tr>'+
                          '<td height="10"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;; text-align:center;" class="js-agent-address">'+
                          '</td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td height="2"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: &#39;Arial&#39;,&#39;Helvetica&#39;,&#39;sans-serif&#39;;" class="js-footer2"></td>'+
                       '</tr>'+
                       '<tr>'+
                          '<td height="15"></td>'+
                       '</tr>'+
                    '</table>'+
                 '</td>'+
              '</tr>'+
           '</table>'+

      '</td>'+
   '</tr>'+
'</table>'
}
