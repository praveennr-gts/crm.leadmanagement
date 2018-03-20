# Lead Management - development environment setup

[![N|Solid](http://static-cms-production-4.gabriels.net/images/v_4_5_0_5/localimagereader.ashx?imageurl=%2Fsiteresources%2Fmy%20folder%2Flogo%2Fgts_logo.gif&option=N&bypassglobalproxy=true&w=1600&permitphotoenlargement=false)](http://www.gabriels.net)

### Prerequisites
- Clone the CRM Resources repository on your local machine https://git.gtsro.gabriels.net/CRM/CRM.git
- Follow the steps listed here https://confluence.gabriels.net/display/TECH/CRM for compiling the SASS resources

### Installation
- Create a new website in IIS(e.g. local.xcelerate.crm.gabriels.net) pointing to lead management .net application
https://www.screencast.com/t/J7rqOHoqY
- Create a virtual folder called "includes" that will point to the CRM resources folder that was cloned during the prerequisites step
https://www.screencast.com/t/m80H8kNyXB
- Add the new hostname to the website bindings
https://www.screencast.com/t/GnSIo1812Jg
- Edit the  windows hosts file and add the mapping bellow
127.0.0.1     local.xcelerate.crm.gabriels.net

### Running
- In order to run the application in debug mode, you need to open visual studio in "administrator" mode and hit F5
    
    
