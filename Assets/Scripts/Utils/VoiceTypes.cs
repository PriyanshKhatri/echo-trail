// Assets/Scripts/Utils/VoiceTypes.cs
public enum VoiceCommand
{
    None,

    // --- Core Game Flow ---
    Start,          // "start", "begin", "play"
    Quit,           // "quit"
    Exit,           // alternate "exit"
    Retry,          // ⭐ "retry", "restart"

    // --- Movement ---
    Walk,           // "walk", "move", "forward"
    Run,            // "run"
    Back,           // "go back"

    // --- Orientation ---
    TurnLeft,       // "turn left"
    TurnRight,      // "turn right"
    TurnAround,     // "turn around"

    // --- Actions ---
    Jump,           // "jump"
    Crawl,          // "crawl"
    PickUpKey,      // "pick key"
    UseKey,         // "use key"

    // --- Assistance ---
    Help,           // "help"
    Repeat          // used inside tutorial only
}
