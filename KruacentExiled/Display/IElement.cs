using DisplayKit.Elements;
using Exiled.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Display
{
    /// <summary>
    /// Used for more complex element
    /// </summary>
    public interface IElement : IDisposable
    {
        /// <summary>
        /// The player
        /// </summary>
        Player Player { get; }
        /// <summary>
        /// The canvas
        /// </summary>
        DisplayCanvas Canvas { get; }



    }
}
