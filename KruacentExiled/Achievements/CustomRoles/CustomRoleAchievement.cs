using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.CR.ClassD;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Achievements.CustomRoles
{
    public abstract class CustomRoleAchievement<T> : Achievement where T : KECustomRole
    {
        /// <summary>
        /// The <see cref="KECustomRole"/> used in this <see cref="Achievement"/>
        /// </summary>
        protected T CustomRole => KECustomRole.Get<T>();

    }
}
