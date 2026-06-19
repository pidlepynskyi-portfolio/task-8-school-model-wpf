using System.Collections.Generic;

namespace SchoolApp.Utilites
{
    public class HeaderForTreeItemGroup
    {
        public int GroupId { get; set; }  
        public string Header { get; set; } 
        public List<object> Nodes { get; set; } 
    }
}
