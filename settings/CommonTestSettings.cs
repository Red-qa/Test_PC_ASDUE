using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_PC_ASDUE.settings
{
   public class CommonTestSettings
    {
        public static TimeSpan INIT_TIMEOUT_SEC = TimeSpan.FromSeconds(10);
        public static TimeSpan IMPLICIT_TIMEOUT_SEC = TimeSpan.FromSeconds(10);

        public const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";

        public const string install_asdue = @"C:\Test\PC_DCS_OPCv5.0.msi";
        public const string install_dotnet6 = @"C:\Program Files (x86)\MIR\Net6\dotnet-sdk-6.0.401-win-x86.exe";

        public const string WindowAppDriverID = @"C:\Program Files (x86)\Windows Application Driver\WinAppDriver.exe";

    }
    public class ErrorStrings
    {
        public const string ElementNotVisible = "An element command could not be completed because the element is not pointer- or keyboard interactable.";
        public const string NoSuchElement = "An element could not be located on the page using the given search parameters.";
        public const string NoSuchWindow = "Currently selected window has been closed";
        public const string StaleElementReference = "An element command failed because the referenced element is no longer attached to the DOM.";
        public const string UnimplementedCommandLocator = "Unexpected error. Unimplemented Command: {0} locator strategy is not supported";
        public const string UnimplementedCommandTimeoutType = "Unexpected error. Unimplemented Command: {0} timeout type is not supported";
        public const string XPathLookupError = "Invalid XPath expression: {0} (XPathLookupError)";

        public const string ActionsNoSuchElement = "specified in the Actions origin is unknown or does not exist";
        public const string ActionsNullElement = "element is not an Object that represents a web element";
        public const string ActionsStaleElementReference = "specified in the Actions origin is no longer valid";
        public const string ActionsUnimplementedPointerType = "Currently only pen and touch pointer input source types are supported";
        public const string ActionsUnimplementedMultiPen = "Currently only a single (non-concurrent) pen input is supported";

        public const string ActionsArgumentButton = "\"button\" in a pointer action JSON payload is undefined or is not an Integer greater than or equal to 0";
        public const string ActionsArgumentDuration = "\"duration\" in a pointer action JSON payload is not an Integer greater than or equal to 0";
        public const string ActionsArgumentOrigin = "\"origin\" in a action JSON payload is not equal to \"viewport\" or \"pointer\" and element is not an Object that represents a web element";
        public const string ActionsArgumentParameterHeight = "\"height\" attribute is not a floating point value greater or equal to 1";
        public const string ActionsArgumentParameterWidth = "\"width\" attribute is not a floating point value greater or equal to 1";
        public const string ActionsArgumentParameterMissingWidthOrHeight = "\"width\" and \"height\" attributes need to be specified together";
        public const string ActionsArgumentParameterPressure = "\"pressure\" attribute is not a floating point value between 0 and 1";
        public const string ActionsArgumentParameterTiltX = "\"tiltX\" attribute is not an integer value between -90 and 90";
        public const string ActionsArgumentParameterTiltY = "\"tiltY\" attribute is not an integer value between -90 and 90";
        public const string ActionsArgumentParameterTwist = "\"twist\" attribute is not an integer value between 0 and 359";
    }
}
