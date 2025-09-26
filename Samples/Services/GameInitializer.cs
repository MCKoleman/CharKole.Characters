using System;
using UnityEngine;
using CharKole.Characters;
using CharKole.GameServices;

namespace CharKole.Characters.Samples
{
    public class GameInitializer : ServiceInitializer
    {
        protected override void RegisterServices()
        {
            base.RegisterServices();
            RegisterService<GameManagerService>();
            RegisterService<DataService>();
            RegisterService<UserInputService>();
        }
    }
}
