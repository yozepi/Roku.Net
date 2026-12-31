using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yozepi.Roku
{
    /// <summary>
    /// The remote control keys that can be sent to a Roku.
    /// See <see href="https://developer.roku.com/dev/docs/external-control-api#keypress-key-values">Keypress key values</see> in the Roku documentation.
    /// </summary>
    public enum CommandKeys
    {

        //Navigation
        /// <summary>
        /// Goes to the Home screen.
        /// </summary>
        Home,

        /// <summary>
        /// Moves left.
        /// </summary>
        Left,

        /// <summary>
        /// Moves right.
        /// </summary>
        Right,

        /// <summary>
        /// Moves down.
        /// </summary>
        Down,

        /// <summary>
        /// Moves up.
        /// </summary>
        Up,

        /// <summary>
        /// Goes back to the previous screen.
        /// </summary>
        Back,

        /// <summary>
        /// Selects the highlighted item (the OK button). To complete a keyboard entry, use <see cref="Enter"/>.
        /// </summary>
        Select,

        //video manipulation
        /// <summary>
        /// Rewinds.
        /// </summary>
        Rev,

        /// <summary>
        /// Fast-forwards.
        /// </summary>
        Fwd,

        /// <summary>
        /// Plays or pauses.
        /// </summary>
        Play,

        /// <summary>
        /// Replays the last few seconds.
        /// </summary>
        InstantReplay,

        /// <summary>
        /// Shows information or options (the * button).
        /// </summary>
        Info,

        //Editing
        /// <summary>
        /// Deletes the previous character in a keyboard entry field.
        /// </summary>
        Backspace,

        /// <summary>
        /// Completes a keyboard entry field, such as a search field. This is not the same as <see cref="Select"/>.
        /// </summary>
        Enter,

        //Search
        /// <summary>
        /// Presses the microphone or magnifying glass button, which makes the Roku listen for a voice command.
        /// </summary>
        Search,

    }
}
