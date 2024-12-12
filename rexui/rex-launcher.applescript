-- Placeholder for XML content
set manifestXML to "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
set manifestXML to manifestXML & "<OfficeApp xmlns=\"http://schemas.microsoft.com/office/appforoffice/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:bt=\"http://schemas.microsoft.com/office/officeappbasictypes/1.0\" xmlns:ov=\"http://schemas.microsoft.com/office/taskpaneappversionoverrides\" xsi:type=\"TaskPaneApp\">"
set manifestXML to manifestXML & "<Id>b7ad5607-af1e-4fa8-b30f-a6903e175b89</Id>"
set manifestXML to manifestXML & "<Version>1.0.0.0</Version>"
set manifestXML to manifestXML & "<ProviderName>VisionX</ProviderName>"
set manifestXML to manifestXML & "<DefaultLocale>en-US</DefaultLocale>"
set manifestXML to manifestXML & "<DisplayName DefaultValue=\"ReX TDE\"/>"
set manifestXML to manifestXML & "<Description DefaultValue=\"IDE to build template!\"/>"
set manifestXML to manifestXML & "<IconUrl DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/logo-32.png\"/>"
set manifestXML to manifestXML & "<HighResolutionIconUrl DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/logo-64.png\"/>"
set manifestXML to manifestXML & "<SupportUrl DefaultValue=\"https://github.com/manikBS\"/>"
set manifestXML to manifestXML & "<AppDomains>"
set manifestXML to manifestXML & "<AppDomain>https://github.com/manikBS</AppDomain>"
set manifestXML to manifestXML & "</AppDomains>"
set manifestXML to manifestXML & "<Hosts>"
set manifestXML to manifestXML & "<Host Name=\"Workbook\"/>"
set manifestXML to manifestXML & "<Host Name=\"Document\"/>"
set manifestXML to manifestXML & "<Host Name=\"Presentation\"/>"
set manifestXML to manifestXML & "</Hosts>"
set manifestXML to manifestXML & "<DefaultSettings>"
set manifestXML to manifestXML & "<SourceLocation DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/#/tde\"/>"
set manifestXML to manifestXML & "</DefaultSettings>"
set manifestXML to manifestXML & "<Permissions>ReadWriteDocument</Permissions>"
set manifestXML to manifestXML & "<VersionOverrides xmlns=\"http://schemas.microsoft.com/office/taskpaneappversionoverrides\" xsi:type=\"VersionOverridesV1_0\">"
set manifestXML to manifestXML & "<Hosts>"
set manifestXML to manifestXML & "<Host xsi:type=\"Workbook\">"
set manifestXML to manifestXML & "<DesktopFormFactor>"
set manifestXML to manifestXML & "<GetStarted>"
set manifestXML to manifestXML & "<Title resid=\"GetStarted.Title\"/>"
set manifestXML to manifestXML & "<Description resid=\"GetStarted.Description\"/>"
set manifestXML to manifestXML & "<LearnMoreUrl resid=\"GetStarted.LearnMoreUrl\"/>"
set manifestXML to manifestXML & "</GetStarted>"
set manifestXML to manifestXML & "<FunctionFile resid=\"Commands.Url\"/>"
set manifestXML to manifestXML & "<ExtensionPoint xsi:type=\"PrimaryCommandSurface\">"
set manifestXML to manifestXML & "<OfficeTab id=\"TabHome\">"
set manifestXML to manifestXML & "<Group id=\"CommandsGroup\">"
set manifestXML to manifestXML & "<Label resid=\"CommandsGroup.Label\"/>"
set manifestXML to manifestXML & "<Icon>"
set manifestXML to manifestXML & "<bt:Image size=\"16\" resid=\"Icon.16x16\"/>"
set manifestXML to manifestXML & "<bt:Image size=\"32\" resid=\"Icon.32x32\"/>"
set manifestXML to manifestXML & "<bt:Image size=\"80\" resid=\"Icon.80x80\"/>"
set manifestXML to manifestXML & "</Icon>"
set manifestXML to manifestXML & "<Control xsi:type=\"Button\" id=\"TaskpaneButton\">"
set manifestXML to manifestXML & "<Label resid=\"TaskpaneButton.Label\"/>"
set manifestXML to manifestXML & "<Supertip>"
set manifestXML to manifestXML & "<Title resid=\"TaskpaneButton.Label\"/>"
set manifestXML to manifestXML & "<Description resid=\"TaskpaneButton.Tooltip\"/>"
set manifestXML to manifestXML & "</Supertip>"
set manifestXML to manifestXML & "<Icon>"
set manifestXML to manifestXML & "<bt:Image size=\"16\" resid=\"Icon.16x16\"/>"
set manifestXML to manifestXML & "<bt:Image size=\"32\" resid=\"Icon.32x32\"/>"
set manifestXML to manifestXML & "<bt:Image size=\"80\" resid=\"Icon.80x80\"/>"
set manifestXML to manifestXML & "</Icon>"
set manifestXML to manifestXML & "<Action xsi:type=\"ShowTaskpane\">"
set manifestXML to manifestXML & "<TaskpaneId>ButtonId1</TaskpaneId>"
set manifestXML to manifestXML & "<SourceLocation resid=\"Taskpane.Url\"/>"
set manifestXML to manifestXML & "</Action>"
set manifestXML to manifestXML & "</Control>"
set manifestXML to manifestXML & "</Group>"
set manifestXML to manifestXML & "</OfficeTab>"
set manifestXML to manifestXML & "</ExtensionPoint>"
set manifestXML to manifestXML & "</DesktopFormFactor>"
set manifestXML to manifestXML & "</Host>"
set manifestXML to manifestXML & "</Hosts>"
set manifestXML to manifestXML & "<Resources>"
set manifestXML to manifestXML & "<bt:Images>"
set manifestXML to manifestXML & "<bt:Image id=\"Icon.16x16\" DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/logo-16.png\"/>"
set manifestXML to manifestXML & "<bt:Image id=\"Icon.32x32\" DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/logo-32.png\"/>"
set manifestXML to manifestXML & "<bt:Image id=\"Icon.80x80\" DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/logo-80.png\"/>"
set manifestXML to manifestXML & "</bt:Images>"
set manifestXML to manifestXML & "<bt:Urls>"
set manifestXML to manifestXML & "<bt:Url id=\"GetStarted.LearnMoreUrl\" DefaultValue=\"https://go.microsoft.com/fwlink/?LinkId=276812\"/>"
set manifestXML to manifestXML & "<bt:Url id=\"Taskpane.Url\" DefaultValue=\"https://d1ky8bh11jlyuq.cloudfront.net/#/tde\"/>"
set manifestXML to manifestXML & "</bt:Urls>"
set manifestXML to manifestXML & "<bt:ShortStrings>"
set manifestXML to manifestXML & "<bt:String id=\"GetStarted.Title\" DefaultValue=\"Get started with your sample add-in!\"/>"
set manifestXML to manifestXML & "<bt:String id=\"CommandsGroup.Label\" DefaultValue=\"Templating\"/>"
set manifestXML to manifestXML & "<bt:String id=\"TaskpaneButton.Label\" DefaultValue=\"ReX TDE\"/>"
set manifestXML to manifestXML & "</bt:ShortStrings>"
set manifestXML to manifestXML & "<bt:LongStrings>"
set manifestXML to manifestXML & "<bt:String id=\"GetStarted.Description\" DefaultValue=\"Add-ins loaded succesfully. Go to the HOME tab and click the 'ReX TDE' button to get started.\"/>"
set manifestXML to manifestXML & "<bt:String id=\"TaskpaneButton.Tooltip\" DefaultValue=\"Click to open ReX TDE\"/>"
set manifestXML to manifestXML & "</bt:LongStrings>"
set manifestXML to manifestXML & "</Resources>"
set manifestXML to manifestXML & "</VersionOverrides>"
set manifestXML to manifestXML & "</OfficeApp>"

-- Define app types and allow user to select app type
set appTypeList to {"Word", "Excel", "PowerPoint"}
set appType to (choose from list appTypeList with prompt "Select the app type:" default items "Word")
if appType is false then
	display dialog "No app type selected. Exiting." buttons {"OK"} default button 1
	return
end if

-- Define target folder paths based on app type
set targetFolder to ""
if appType is "Word" then
	set targetFolder to POSIX path of ("/Users/USERNAME/Library/Containers/com.microsoft.Word/Data/Documents/wef")
else if appType is "Excel" then
	set targetFolder to POSIX path of ("/Users/USERNAME/Library/Containers/com.microsoft.Excel/Data/Documents/wef")
else if appType is "PowerPoint" then
	set targetFolder to POSIX path of ("/Users/USERNAME/Library/Containers/com.microsoft.PowerPoint/Data/Documents/wef")
end if

-- Define the full path for the manifest file in the target folder
set manifestFilePath to targetFolder & "/manifest.xml"

-- Write the manifest content directly to the target folder
set manifestFilePath to targetFolder & "/manifest.xml"
try
	do shell script "echo " & quoted form of manifestXML & " > " & quoted form of manifestFilePath with administrator privileges
	display dialog "Manifest file created successfully at: " & manifestFilePath
on error errMsg
	display dialog "Error creating manifest file: " & errMsg
end try