using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Display
{
    /// <summary>
    /// Class that can have its content updated
    /// </summary>
    public interface IUpdatable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns>true if the content is not up to date ; false otherwise</returns>
        bool NeedUpdate();
        /// <summary>
        /// Update the content
        /// </summary>
        void Update();
    }
}
