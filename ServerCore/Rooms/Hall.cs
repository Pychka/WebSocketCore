using AdditionalHelpers;

namespace ServerCore.Rooms;

public partial class Hall(string name, ILogService logService) : Room(name, logService);