define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //atlanta
    
    var dashboardview = {};
    var leaddetailview = {};

    dashboardview.getYapmoFeedData = function () {
        var data = [];
        data.push({
            url: "https://atlantafinehomes2.yapmo.com/posts.json?v=1",
            type: "yapmo",
            cb: function (response) {

                console.log(response);
                //return;

                return $.map(response, function (item) {
                    var description = "";
                    try{
                        description = item["content"]["form"]["body"]["value"];
                    } catch (ex) {
                        console.log(item);
                    }
                    return {
                        icon: "https://atlantafinehomes2.yapmo.com/" + item["loop_icon"],
                        avatar:item["user_avatar_src"]? "https://atlantafinehomes2.yapmo.com/" + item["user_avatar_src"]:"",
                        author: item["display_user_name"],
                        profilelink:"https://atlantafinehomes2.yapmo.com/members/"+item["user_id"]+"/profiles",
                        description: description,
                        link: "https://atlantafinehomes2.yapmo.com/posts/" + item["post_id"],
                        publishedDate: item["created_timestamp"],
                        loopname: item["loop_name"],
                        foldername: item["folder_name"],
                        looplink: "https://atlantafinehomes2.yapmo.com/loops/" + item["loop_id"] + "/posts",
                        folderlink:"https://atlantafinehomes2.yapmo.com/folders/"+item["folder_id"]+"/posts",
                        title: item.title
                    };
                });
            }
        });       
        return data;
    };
   
    leaddetailview.showReferralInfo = function () {
        return true;        
    };
    dashboardview.getRssFeedData = function () {
        var data = [];
        data.push({
            url: "http://feeds.feedburner.com/inmannews",
            type: "rss",
            cb: function (response) {
                return $.map(response, function (item) {
                    var thumbnail = {};
                    if (item["media:content"]) {
                        thumbnail["title"] = item["media:content"][0]["media:title"][0];
                        thumbnail["url"] = item["media:thumbnail"][0]["$"]["url"];
                    } else {
                        thumbnail = null;
                    }
                    return {
                        iconclass: "dark",
                        icon: "includes/icon/inman.png",
                        author: item["dc:creator"],
                        description: item.description,
                        link: item.link,
                        publishedDate: item.pubDate,
                        title: item.title,
                        thumbnail: thumbnail
                    };
                });
            }
        });
        data.push({
            url: "http://www.sothebysrealty.com/extraordinary-living-blog/feed/",
            type: "rss",
            cb: function (response) {
                return $.map(response, function (item) {
                    var thumbnail = {};
                    if (item["media:content"]) {
                        thumbnail["title"] = item["media:content"][0]["media:title"][0];
                        thumbnail["url"] = item["media:thumbnail"][0]["$"]["url"];
                    } else {
                        thumbnail = null;
                    }
                    return {
                        iconclass: "",
                        icon: "includes/icon/sothebys.png",
                        author: item["dc:creator"],
                        description: item.description,
                        link: item.link,
                        publishedDate: item.pubDate,
                        title: item.title,
                        thumbnail: thumbnail
                    };
                });
            }
        });
        return data;
    };
    
    return {
        leaddetailview:leaddetailview,
        dashboardview: dashboardview
    };
});