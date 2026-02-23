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
using System.Linq.Expressions;





namespace LinkSelection.RevitCommands.Commands
{
    [TransactionAttribute(TransactionMode.Manual)]
    #region
    //This Revit command allows the user to select a linked element and create a section box around it 
    #endregion
    public class BoxLinkItem : IExternalCommand
    {
        public static UIDocument uidoc { get; set; }
        public static Document doc { get; set; }
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            uidoc = commandData.Application.ActiveUIDocument;
            doc = uidoc.Document;

            //Getting the username of the user
            Autodesk.Revit.ApplicationServices.Application app = commandData.Application.Application;
            string revitUser = app.Username;


            //Return user selection
            //ICollection<Reference> selectedLinkObj = uidoc.Selection.PickObjects(ObjectType.LinkedElement, "Select linked elements");
            try {
                ICollection<Reference> selectedLinkObj = uidoc.Selection.GetReferences();
                //Set min and max value to compare to them
                XYZ minPoint = new XYZ(double.MaxValue, double.MaxValue, double.MaxValue);
                XYZ maxPoint = new XYZ(double.MinValue, double.MinValue, double.MinValue);
                //Check if the useer selection is valid and that he selected anything
                if (selectedLinkObj != null && selectedLinkObj.Count > 0)
                {
                    foreach (Reference refr in selectedLinkObj)
                    {
                        //Get link instanse the the selected element belongs to
                        RevitLinkInstance linkInstance = doc.GetElement(refr) as RevitLinkInstance;

                        // Get the Document object that represents the linked Revit model
                        Document linkedDoc = linkInstance.GetLinkDocument();
                        // Get the actual element inside the linked document using the LinkedElementId
                        Element Object = linkedDoc.GetElement(refr.LinkedElementId);

                        BoundingBoxXYZ BB = Object.get_BoundingBox(doc.ActiveView);

                        //if the user selected a grid or level bounding box will give null
                        if (BB == null)
                            continue;
                        minPoint = new XYZ(
                        Math.Min(minPoint.X, BB.Min.X) - 0.5,
                        Math.Min(minPoint.Y, BB.Min.Y) - 0.5,
                        Math.Min(minPoint.Z, BB.Min.Z) - 0.5);

                        // Update maxPoint
                        maxPoint = new XYZ(
                            Math.Max(maxPoint.X, BB.Max.X) + 0.5,
                            Math.Max(maxPoint.Y, BB.Max.Y) + 0.5,
                            Math.Max(maxPoint.Z, BB.Max.Z) + 0.5);

                    }
                    //if minpoint is the same this means no selection was valid to have bounding box
                    if (minPoint.X == double.MaxValue)
                    {
                        TaskDialog.Show("Warning", "No valid 3D elements found in selection.");
                        return Result.Failed;
                    }
                    else
                    {
                        BoundingBoxXYZ overallBoundingBox = new BoundingBoxXYZ
                        {
                            Min = minPoint,
                            Max = maxPoint
                        };
                        CreateView(revitUser, overallBoundingBox);
                    }



                }
                else
                {
                    TaskDialog.Show("Error", "Nothing selected");
                }
                

            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to process : {ex.Message}");
            }

            return Result.Succeeded;

        } 

        /// <summary>
        /// This Method takes the bounding box and username,It create 3D view with bounding box around selected element
        /// the normal revit behavior is that when you create section box it activates the default 3D,
        /// this method checks for default 3Ds incase of central it would be the 3D with username,
        /// if not found itt will create a view named 3D for link,
        /// it will also check if the active view is 3D the box will be created on active view
        /// </summary>
        /// <param name="username"> the user name if the current revit user</param>
        /// <param name="BB"> the bounding box of the element</param>
        public void CreateView(string username, BoundingBoxXYZ BB)
        {
            String user3D = "{3D - " + username + "}";
            //checks if active view is 3D if true the box will be created on active view
            try { 
            Autodesk.Revit.DB.View activeView = uidoc.ActiveView;
            View3D view3d;
            // Check if the active view is a 3D view
            if (activeView is View3D view3D && !view3D.IsTemplate)
            {
                view3d = (View3D)uidoc.ActiveView;
            }
            else
            {
                //if this a central model 3Dmodel should be the one with the user username
                //if it's local it would be {3D}
                //if the user didn't create default 3D view the addin will create a custom view
                FilteredElementCollector collector = new FilteredElementCollector(doc).OfClass(typeof(View3D));

                view3d = view3d = collector
                .WhereElementIsNotElementType()
                .Cast<View3D>()
                .Where(v => !v.IsTemplate)
                .FirstOrDefault(v => v.Name.Equals(user3D))
                ?? collector
                .WhereElementIsNotElementType()
                .Cast<View3D>()
                .Where(v => !v.IsTemplate)
                .FirstOrDefault(v => v.Name.Equals("{3D}"))
                 ?? collector
                .WhereElementIsNotElementType()
                .Cast<View3D>()
                .Where(v => !v.IsTemplate)
                .FirstOrDefault(v => v.Name.Equals("3D for Link Element"));


                if (view3d == null)
                {
                    // Find the ViewFamilyType for 3D views
                    ViewFamilyType viewFamilyType = new FilteredElementCollector(doc)
                        .OfClass(typeof(ViewFamilyType))
                        .Cast<ViewFamilyType>()
                        .FirstOrDefault(x => x.ViewFamily == ViewFamily.ThreeDimensional);

                    // Get its ElementId
                    ElementId viewFamilyTypeId = viewFamilyType.Id;
                    using (Transaction t = new Transaction(doc, "Create View"))
                    {
                        t.Start();
                        // Now use it to create the 3D view
                        view3d = View3D.CreateIsometric(doc, viewFamilyTypeId);
                        view3d.Name = "3D for Link Element";
                        t.Commit();

                    }


                }
            }

                uidoc.ActiveView = view3d;
                //Start transaction set active view and create section box
                using (Transaction t = new Transaction(doc, "Crop View"))
            {
                t.Start();
                    
                    view3d.IsSectionBoxActive = true;
                    view3d.SetSectionBox(BB);
                    t.Commit();


            }
        }
            catch(Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to process : {ex.Message}");
            }
        }
    }
        



}

