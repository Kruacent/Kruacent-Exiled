using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Display
{
    /// <summary>
    /// Class that can have its content updated with a parameter <see cref="T"/>
    /// </summary>
    public interface IUpdatable<T>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns>true if the content is not up to date ; false otherwise</returns>
        bool NeedUpdate(T param);
        /// <summary>
        /// Update the content
        /// </summary>
        void Update(T param);
    }
}
