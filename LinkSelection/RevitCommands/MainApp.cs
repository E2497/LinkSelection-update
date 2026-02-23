using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace LinkSelection.RevitCommands
{
    public class MainApp : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)

        { 
            String tabName = "KAITECH-BD-R08";
            string panelName = "General";


            // Create a new tab in the Revit Ribbon
            try { 

                application.CreateRibbonTab(tabName);               
                }

            catch(Exception){

                }


            // Define the path of the Add-In DLL
            string path = Assembly.GetExecutingAssembly().Location;


            List<RibbonPanel>panels= application.GetRibbonPanels(tabName);
            RibbonPanel panel = panels.FirstOrDefault(p => p.Name == panelName);

            // Create a new Ribbon Panel under the "Personal Use" tab
            if (panel == null)
            {
                panel = application.CreateRibbonPanel(tabName, panelName);

            }
             
           

            PushButtonData buttonData01 = new PushButtonData(
                "BoxLinkItem",         // Unique button ID
                "Link Box",              // Button text
                path,                       // Path to the DLL
                "LinkSelection.RevitCommands.Commands.BoxLinkItem");  // Full class name of the command
                buttonData01.ToolTip = "Create a Section Box around Element from link";


            PushButtonData buttonData02 = new PushButtonData(
                "FindWithID",         // Unique button ID
                "Select with ID",              // Button text
                path,                       // Path to the DLL
                "LinkSelection.RevitCommands.Commands.FindWithID"); // Full class name of the command
                buttonData02.ToolTip = "Find Element from link with ID";

            PushButtonData buttonData03 = new PushButtonData(
                "ShowLinkedID",         // Unique button ID
                "ID of Selection",              // Button text
                path,                       // Path to the DLL
                "LinkSelection.RevitCommands.Commands.ShowLinkedID"); // Full class name of the command
                buttonData03.ToolTip = "Find ID of Element from link";

            PushButton pushButton01 = panel.AddItem(buttonData01) as PushButton;
            panel.AddSeparator();
            PushButton pushButton02 = panel.AddItem(buttonData02) as PushButton;
            panel.AddSeparator();
            PushButton pushButton03 = panel.AddItem(buttonData03) as PushButton;





            pushButton01.LargeImage = GetImageSource("LinkSelection.Resources.Box.png");
            pushButton02.LargeImage = GetImageSource("LinkSelection.Resources.Search.png");
            pushButton03.LargeImage = GetImageSource("LinkSelection.Resources.ID.png");

            return Result.Succeeded;
        }
        private ImageSource GetImageSource(string imagePath)
        {
            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(imagePath);
            PngBitmapDecoder decoder = new PngBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.Default);

            return decoder.Frames[0];
        }

    }
}
