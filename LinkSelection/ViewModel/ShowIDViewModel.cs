using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinkSelection.RevitCommands;
using LinkSelection.RevitCommands.Commands;

namespace LinkSelection.ViewModel
{
    #region
    //Here's a standard impelmentation for View Model in WPF, to send the ID of revit element to the window to show it to the user
    #endregion
    public class ShowIDViewModel 
    {
        private string _Id ;
        public string ID 
        {
            get { return _Id; }
            set
            {
                _Id = value;
                
            }
        }

        public void LoadData(IEnumerable<Reference> selectedLinkObj)
        {
            ShowLinkedID s = new ShowLinkedID();
            ID = s.LinkedObjects(selectedLinkObj);
        }

        
    }
}
