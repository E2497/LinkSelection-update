using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using LinkSelection.View;
using LinkSelection.ViewModel;
using System.Linq.Expressions;

namespace LinkSelection.RevitCommands.Commands
{
    #region
    //This Command is for Selection Elements from links
    //First you get the refrences selcted then you loop through get each element ID and hen showing them in WPF Window
    #endregion
    [TransactionAttribute(TransactionMode.ReadOnly)]
    
    public class ShowLinkedID : IExternalCommand
    {
        public static ElementIDWindow window;
        public static UIDocument uidoc { get; set; }
        public static Document doc { get; set; }
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            uidoc = commandData.Application.ActiveUIDocument;
            doc = uidoc.Document;

            // ICollection<Reference> selectedLinkObj = uidoc.Selection.PickObjects(ObjectType.LinkedElement, "Select linked elements")
            //REVIT 2022
            try
            {
                ICollection<Reference> selectedLinkObj = uidoc.Selection.GetReferences();

                if (selectedLinkObj.Count == 0)
                {
                    TaskDialog.Show("Revit", "You haven't selected any elements.");
                }
                else
                {   //If Selection is not null we start calling the method that collects the IDs
                    //Here we set the view model for the window to show the IDs, this is not the best method to send the data to the wiindow but I didn't want to compilcate the class at this point
                    var vm = new ShowIDViewModel();
                    vm.LoadData(selectedLinkObj);
                    window = new ElementIDWindow
                    {
                        DataContext = vm
                    };
                    window.ShowDialog();
                }

               
            }

            catch(Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to process : {ex.Message}");
            }
            return Result.Succeeded;
        }
        

        /// <summary>
        /// This methods takes the selected refrence and returns It's ID to be shown in the window
        /// </summary>
        /// <param name="selectedLinkObj"> this is the selected element in revit</param>
        /// <returns></returns>
        public  string LinkedObjects(IEnumerable<Reference> selectedLinkObj)
        {
           string ID = "N/A";
           StringBuilder IDBuilder = new StringBuilder();
            
            foreach (Reference refr in selectedLinkObj)
            {   
                try
                {
                    RevitLinkInstance linkInstance = doc.GetElement(refr) as RevitLinkInstance;
                
                if (linkInstance != null)
                {
                    Document linkedDoc = linkInstance.GetLinkDocument();
                    ElementId id = linkedDoc.GetElement(refr.LinkedElementId).Id;
                    IDBuilder.Append($"{id.IntegerValue}");
                    IDBuilder.Append("\n");

                    }
                //User might select Element from Live Model
                else
                {
                    ElementId id = refr.ElementId;
                        //we append the IDs of each element to string Builder
                    IDBuilder.Append($"{id.IntegerValue}");
                    IDBuilder.Append("\n");

                    }
                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Error", $"Failed to process element: {ex.Message}");
                }
            }
            ID= IDBuilder.ToString();
            return ID;
        }

       
    }
}
