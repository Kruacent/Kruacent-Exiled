using DisplayKit.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Display
{
    public interface IElementPackage
    {
        /// <summary>
        /// Creates a ready to use <see cref="DisplayElement"/>
        /// </summary>
        /// <param name="displayCanvas"></param>
        /// <returns>return a display element for this <see cref="IElementPackage"/></returns>
        DisplayCanvas Create();
    }
}
