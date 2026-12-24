using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NcmToolManager.Library.Models
{
    public class SerialModel
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public int ToolId { get; set; }
        // Null when the tool is not issued to any user.
        public int? UserId { get; set; }

        public SerialModel() { }
        public SerialModel(string serialNumber, int toolId)
        {
            SerialNumber = serialNumber;
            ToolId = toolId;
        }
    }
}
