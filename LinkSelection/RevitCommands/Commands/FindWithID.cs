using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using System.Windows;
using LinkSelection.View;
using LinkSelection.MyCommands;


namespace LinkSelection.RevitCommands.Commands
{
    [TransactionAttribute(TransactionMode.Manual)]

    #region
    //This Revit command search for linked element wit ID, it selects the element but due to Revit API limitations it doesn't highlight it automatically
    #endregion
    public class FindWithID : IExternalCommand
    {   

         // Thess static properties allow the usage of of UIDocument uidoc, Document doc in all instances of class
        public static UIDocument uidoc { get; set; }
        public static Document doc { get; set; }

        public static Find_ID_Window window;
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            uidoc = commandData.Application.ActiveUIDocument;
            doc = uidoc.Document;

            //Handling Window

            if (window == null || !window.IsVisible)
            {

                window = new Find_ID_Window();
                window.Closed += (s, e) => window = null;
                window.Show();
            }
            else
            {
                window.Activate();
            }


            return Result.Succeeded;
        }

        /// <summary>
        /// This Property Checks if the sent ID belongs to element in one of the links in the model,
        /// if there's no links it would show a dialogue that there's no link
        /// </summary>
        /// <param name="ID"> ID of Linked element</param>
        public static void CollectLinkedElements(string ID,string linkName)
        {   
            //select all links in the document
            try
            {
                bool x = false;
                FilteredElementCollector linkCollector = new FilteredElementCollector(doc)
               .OfClass(typeof(RevitLinkInstance));
             
               
            if (!linkCollector.Any())
            {
                TaskDialog.Show("Message", "There are no linked files in this model.");
                window.Close();
                return;
            }

                foreach (RevitLinkInstance linkInstance in linkCollector)
                {
                    
                    RevitLinkType linkType = doc.GetElement(linkInstance.GetTypeId()) as RevitLinkType;

                    // Get the name from the RevitLinkType
                    string name = linkType.Name;
                    // Get the linked document
                    Document linkDoc = linkInstance.GetLinkDocument();
                    //Skip unloaded links
                    if (linkDoc != null)
                    {
                        // Collect all elements in the linked document
                        FilteredElementCollector linkedDocCollector = new FilteredElementCollector(linkDoc)
                            .WhereElementIsNotElementType(); // Exclude element types
                        TaskDialog.Show("Debug", $"Link Name: {linkDoc.Title}\n" + $"Active Document: {linkName}\n" + $"ID to find: {ID}");
                        if (linkDoc.Title == linkName)
                        {
                            foreach (Element linkedElement in linkedDocCollector)
                        {
                            
                                if ((linkedElement.Id).IntegerValue.ToString() == ID)
                                {
                                    x = true;
                                    var reference = new Reference(linkedElement).CreateLinkReference(linkInstance);
                                    uidoc.Selection.SetReferences(new List<Reference> { reference });
                                    //Revit2022
                                    //uidoc.Selection.SetElementIds(new List<ElementId> { linkInstance.Id });


                                    //TaskDialog.Show("Debug", $"Reference ID: {reference.LinkedElementId}\n" + $"Active Document: {doc.Title}\n" + $"Name: { linkedElement.Name}");
                                    window.Close();
                                }

                            }
                        }


                    }
                }

            if (x == false)
            {
                TaskDialog.Show("Message", "No element found with this ID, Enter a valid Input");
                window.Close();
            }
        }
            catch (Exception ex)
            {
                // Show the error to the user
                TaskDialog.Show("Error", "An unexpected error occurred:\n" + ex.Message);
                window.Close();
            }
        }
        public static List<string> GetAllRevitLinkNames()
        {  List<string> linkNames = new List<string>();
            FilteredElementCollector linkCollector = new FilteredElementCollector(doc)
               .OfClass(typeof(RevitLinkInstance));

            foreach (RevitLinkInstance linkInstance in linkCollector)
            {
                Document linkDoc = linkInstance.GetLinkDocument();
               linkNames.Add( linkDoc.Title);
            }
            return linkNames;
        }



    }
}
