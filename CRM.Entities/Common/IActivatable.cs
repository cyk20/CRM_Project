using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Common
{
     public interface IActivatable
    {
        bool IsActive { get; set; }
    }
}
