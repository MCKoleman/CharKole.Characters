using System;
using UnityEngine;
using CharKole.Characters;
using CharKole.GameServices;

namespace CharKole.Characters.Samples
{
    public static class Services
    {
        public static GameManagerService GameManager = ServiceLocator.Get<GameManagerService>();
        public static DataService Data = ServiceLocator.Get<DataService>();
        public static UserInputService UserInput = ServiceLocator.Get<UserInputService>();
    }
}
