using SharpDX.XInput;
using Tools.Enums;

namespace ToolsNugetExtensionSharpDX.XboxController
{
    public class ControllerInput
    {
        public UserIndex Index { get; set; }
        public ControllerKeys Keys { get; set; }

        public LeftRight ControllerSide => ControllerKeysTools.GetControllerSide(Keys);

        public ControllerInput()
        {
        }

        public ControllerInput(UserIndex index, ControllerKeys keys)
        {
            Index = index;
            Keys = keys;
        }

        public override string ToString()
        {
            return $"Controller{Index}.{Keys}";
        }
    }
}
