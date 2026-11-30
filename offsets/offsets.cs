// Growtopia x64 offsets - generated 2026-11-30 17:41:08Z
public static class Offsets {
    public const Int64 SendPacket = 0xC57A90; // SendPacket(int type, std::string* text, ENetPeer* peer) - pr
    public const Int64 SendPacketRaw = 0xC57BB0; // SendPacketRaw(int type, void* data, int len, ENetPeer* peer,
    public const Int64 ProcessTankUpdatePacket = 0xB520B0; // incoming PACKET_* dispatcher
    public const Int64 VariantListSerializeFromMem = 0x12D1700; // VariantList::SerializeFromMem
    public const Int64 PacketTypeDispatcher = 0xA22370; // 
    public const Int64 PacketLengthValidator = 0xC54B20; // 
    public const Int64 TrackPacketSender = 0xB87820; // 
    public const Int64 ENetHostConnectSetup = 0xA21F50; // 
    public const Int64 PlayerItems_AddItem = 0xC5C9F0; // 
    public const Int64 PlayerItems_HaveRoomForItem = 0xC5DB80; // 
    public const Int64 PlayerItems_RemoveItem = 0xC5F300; // 
    public const Int64 InventoryIllegalItemPurge = 0xC5F450; // 
    public const Int64 ItemsDatLoader = 0xC73A40; // 
    public const Int64 ItemValidator = 0xC734E0; // 
    public const Int64 ItemHashCheck = 0xC45040; // 
    public const Int64 ItemSurfaceRender = 0xA538D0; // 
    public const Int64 ChooseVisual = 0xC93EA0; // 
    public const Int64 World_Load = 0x148F0E0; // 
    public const Int64 WorldVersionCheck = 0xB520B0; // 
    public const Int64 TileExtraParser = 0xC85370; // 
    public const Int64 WhiteDoorLookup = 0x148E8E0; // 
    public const Int64 TilesheetLoader = 0xA42A80; // 
    public const Int64 BgItemMapValidator = 0xC74280; // 
    public const Int64 NetAvatar_OnAvatarBePaintBalled = 0xAFB940; // 
    public const Int64 PunchHackDetector = 0xB004E0; // 
    public const Int64 PunchNoTileHandler = 0x9C02C0; // 
    public const Int64 HarvestInteraction = 0xA2B060; // 
    public const Int64 CameraManager = 0xA3EEB0; // 
    public const Int64 DialogBuilder = 0xD10A90; // 
    public const Int64 BannerDialogBuilder = 0xD8DAF0; // 
    public const Int64 EnableAllButtonsEntity = 0x122A650; // 
    public const Int64 Controller_PushController = 0xDA2790; // 
    public const Int64 Controller_PopController = 0xDA2570; // 
    public const Int64 Controller_PushChildController = 0x10A9D40; // 
    public const Int64 Controller_OnActivate = 0xDEB8E0; // 
    public const Int64 Controller_Deactivate = 0xDEB520; // 
    public const Int64 Controller_Release = 0x9957F0; // 
    public const Int64 UIController_OnActivate = 0x10FECB0; // 
    public const Int64 UIController_OnDeactivate = 0x10FF2A0; // 
    public const Int64 UIController_RemoveScreenView = 0x10FF520; // 
    public const Int64 ParticleEmitter_GetPaintballColor = 0xE3A9C0; // 
    public const Int64 RTFont_GetColorFromString = 0xD7B380; // 
    public const Int64 ResourceManager_GetSurfaceResource = 0x1298620; // 
    public const Int64 VideoModeManager_SetVideoMode = 0xDDBA90; // 
    public const Int64 VideoModeManager_SetFullscreen = 0xDDB3A0; // 
    public const Int64 VideoModeManager_AddVideoMode = 0xDD8CD0; // self-naming anchor: AddVideoMode logs its own name once; a 5
    public const Int64 VideoModeManager_GetCustomVideoModes = 0xDD9290; // 
    public const Int64 VideoModeManager_OnWMSize = 0xDDB470; // 
    public const Int64 IAPManager_LoadCurrenciesConfig = 0x11DCAB0; // 
    public const Int64 IAPManager_ctor = 0x11E92F0; // 
    public const Int64 App_Kill = 0x994660; // 
    public const Int64 StoreBuyPacketPath = 0xD898D0; // 
    public const Int64 TileCoordinateHandler = 0x9BE870; // 
    public const Int64 LogDisplayEntityBuilder = 0x122E240; // NOT LogToConsole: the sole owner of this string also refs Ge
    public const Int64 ItemRendererXmlLoader = 0xFEFD30; // parses GameData/ItemRenderers/*.xml: ItemRenderer/StateMachi
    public const Int64 BattlePetConfigLoader = 0xBDF570; // 
    public const Int64 OwlsOfAthenaPets_RenderPet = 0x786130; // 
    public const Int64 Flying2Pets_RenderPet = 0x8FC130; // 
    public const Int64 Scepter_RenderPet = 0x6AE840; // 
    public const Int64 OwlsOfAthenaPets_OnRespawned = 0x771310; // 
    public const Int64 Flying2Pets_OnRespawned = 0x8E6D40; // 
    public const Int64 FactionIconLoader = 0xAF5F40; // 
    public const Int64 TextOverlayActionHandler = 0xB4EE40; // msg|/file|/imageFile|/delayMS| overlay+audio handler
    public const Int64 InventoryTabUI = 0x10CD2C0; // growid|/tabblocks|/tabseeds|/taball| inventory tabs
    public const Int64 CaptchaInputDialog = 0xD1FF00; // 
    public const Int64 WorldTileMap = 0xC9B740; // the tile-map container: dimensions + tile count
    public const Int64 TileLookupGuard = 0x9D5CB0; // tile lookup / punch target resolution
    public const Int64 TilesheetPageLoader = 0xD222B0; // tile sheet texture loader
    public const Int64 WorldValidation = 0x1116790; // world validation pass
    public const Int64 WeaponDamageTierText = 0xC21EC0; // weapon damage tier description
    public const Int64 GrowtorialButton = 0xCD5E40; // 
    public const Int64 WorldLockText = 0xB077F0; // 
    public const Int64 SeedTreeItemPath = 0xD008D0; // 
    public const Int64 TileDefinitionsLoader = 0xC40520; // 
    public const Int64 WeatherEffectText = 0xC19610; // 
    public const Int64 ItemEffectVariantDispatcher = 0xB122C0; // second On* dispatcher (43 handlers): item/cosmetic effect va
    public const Int64 OnDeathEquipTagHandler = 0xFF6690; // also OnEquipTag; death + equip-tag handling
    public const Int64 OnDisconnectedHandler = 0xB47AA0; // 
    public const Int64 OnErrorFinishHandler = 0xA81B00; // also OnFinish
    public const Int64 OnOverMoveHandler = 0x1206940; // also OnOverEnd; hover/drag move
    public const Int64 OnEventHandler = 0x1087BB0; // 
    public const Int64 OnRenderHandler = 0x1277620; // 
    public const Int64 OnFakeScrollToEntity = 0x1269650; // 
    public const Int64 OnButtonSelectedHandler = 0xD25B40; // 
    public const Int64 TradeHandler = 0xD9CEF0; // 
    public const Int64 TradeOtherPlayerGuard = 0xD9B7B0; // 
    public const Int64 StateMachineTransitions = 0x104FF60; // item-renderer state-machine transitions
    public const Int64 AnimCurveKeyFrameParser = 0x102BEE0; // animation curve/keyframe parser
    public const Int64 SpriteAnimStateParser = 0x1032E80; // sprite animation: playOnState/isLoop
    public const Int64 AnimTimeParser = 0x102D9D0; // 
    public const Int64 ParticleEmitterParser = 0xE3A9C0; // particle emitter definitions
    public const Int64 RendererConditionParser = 0x10523A0; // state-machine <Condition> evaluation
    public const Int64 SpriteRenderParser = 0x8EC900; // 
    public const Int64 LoginPacketBuilder = 0xDEDC20; // 
    public const Int64 TileActionBuilder = 0xB02940; // 
    public const Int64 DialogButtonBuilder = 0x110F0E0; // 
    public const Int64 NetAvatarSpawnHandler = 0xB4D330; // 
    public const Int64 GameUpdatePacketSerializer = 0xA244A0; // 
    public const Int64 NetAvatarNetIDEmitter = 0xB4A2A0; // 
    public const Int64 IAPPurchaseValidation = 0xD363B0; // 
    public const Int64 OnVariantDispatcher = 0xB41430; // 
    public const Int64 PunchAction = 0xE08EB0; // 
    public const Int64 GetApp = 0x9911F0; // leaf without unwind data; not a .pdata entry
    public const Int64 GetClient = 0xA21F30; // kAppClientOffset = 0xAD0 (derived)
    public const Int64 GetPacketProcessor = 0xB3C030; // kAppPacketProcessorOffset = 0x1218 (derived)
    public const Int64 GetLocalAvatar = 0xB3C390; // kPacketProcessorLocalAvatarOffset = 0x1D0 (derived)
    public static readonly (uint Table, string Name, uint Rva)[] Bindings = {
        (0x01E05030, "_G", 0x01614820),
        (0x01E05030, "package", 0x0161FBE0),
        (0x01E05030, "coroutine", 0x01614E90),
        (0x01E05030, "table", 0x01615E00),
        (0x01E05030, "io", 0x01617610),
        (0x01E05030, "os", 0x01618200),
        (0x01E05030, "string", 0x0161C180),
        (0x01E05030, "math", 0x0161D940),
        (0x01E05030, "utf8", 0x0161CAE0),
        (0x01E05030, "debug", 0x0161ED80),
        (0x01E05CD0, "assert", 0x016137B0),
        (0x01E05CD0, "collectgarbage", 0x01614160),
        (0x01E05CD0, "dofile", 0x01613720),
        (0x01E05CD0, "error", 0x01613E70),
        (0x01E05CD0, "getmetatable", 0x01613EF0),
        (0x01E05CD0, "ipairs", 0x016144E0),
        (0x01E05CD0, "loadfile", 0x01614530),
        (0x01E05CD0, "load", 0x01613620),
        (0x01E05CD0, "next", 0x016143E0),
        (0x01E05CD0, "pairs", 0x01614440),
        (0x01E05CD0, "pcall", 0x01613950),
        (0x01E05CD0, "print", 0x01613AE0),
        (0x01E05CD0, "warn", 0x01613BD0),
        (0x01E05CD0, "rawequal", 0x01614000),
        (0x01E05CD0, "rawlen", 0x01614050),
        (0x01E05CD0, "rawget", 0x016140B0),
        (0x01E05CD0, "rawset", 0x01614100),
        (0x01E05CD0, "select", 0x01613890),
        (0x01E05CD0, "setmetatable", 0x01613F50),
        (0x01E05CD0, "tonumber", 0x01613C80),
        (0x01E05CD0, "tostring", 0x01613AB0),
        (0x01E05CD0, "type", 0x01614380),
        (0x01E05CD0, "xpcall", 0x016139F0),
        (0x01E06100, "create", 0x01614950),
        (0x01E06100, "resume", 0x016148A0),
        (0x01E06100, "running", 0x01614B30),
        (0x01E06100, "status", 0x01614A50),
        (0x01E06100, "wrap", 0x016149B0),
        (0x01E06100, "yield", 0x01614A20),
        (0x01E06100, "isyieldable", 0x01614AC0),
        (0x01E06100, "close", 0x01614B60),
        (0x01E06300, "concat", 0x01615440),
        (0x01E06300, "insert", 0x01614EE0),
        (0x01E06300, "pack", 0x01615670),
        (0x01E06300, "unpack", 0x01615720),
        (0x01E06300, "remove", 0x01615070),
        (0x01E06300, "move", 0x016151F0),
        (0x01E06300, "sort", 0x01615810),
        (0x01E06490, "close", 0x016166A0),
        (0x01E06490, "flush", 0x01616450),
        (0x01E06490, "input", 0x01615E50),
        (0x01E06490, "lines", 0x01615FC0),
        (0x01E06490, "open", 0x01616790),
        (0x01E06490, "output", 0x01615EE0),
        (0x01E06490, "popen", 0x016168D0),
        (0x01E06490, "read", 0x016160E0),
        (0x01E06490, "tmpfile", 0x016169B0),
        (0x01E06490, "type", 0x01616560),
        (0x01E06490, "write", 0x016161B0),
        (0x01E06550, "read", 0x01616150),
        (0x01E06550, "write", 0x01616220),
        (0x01E06550, "lines", 0x01615F70),
        (0x01E06550, "flush", 0x016164E0),
        (0x01E06550, "seek", 0x01616290),
        (0x01E06550, "close", 0x01616630),
        (0x01E06550, "setvbuf", 0x01616380),
        (0x01E065E0, "__gc", 0x01616730),
        (0x01E065E0, "__close", 0x01616730),
        (0x01E065E0, "__tostring", 0x016165D0),
        (0x01E06950, "clock", 0x01617F70),
        (0x01E06950, "date", 0x01617820),
        (0x01E06950, "difftime", 0x01617C30),
        (0x01E06950, "execute", 0x01617D70),
        (0x01E06950, "exit", 0x01617CF0),
        (0x01E06950, "getenv", 0x01617F30),
        (0x01E06950, "remove", 0x01617DE0),
        (0x01E06950, "rename", 0x01617E40),
        (0x01E06950, "setlocale", 0x01617C80),
        (0x01E06950, "time", 0x01617AA0),
        (0x01E06950, "tmpname", 0x01617EC0),
        (0x01E06BE0, "byte", 0x01618720),
        (0x01E06BE0, "char", 0x01618840),
        (0x01E06BE0, "dump", 0x01618920),
        (0x01E06C20, "format", 0x01618E50),
        (0x01E06C20, "gmatch", 0x01618AF0),
        (0x01E06C20, "gsub", 0x01618C00),
        (0x01E06C20, "len", 0x01618250),
        (0x01E06C20, "lower", 0x01618410),
        (0x01E06C80, "rep", 0x01618590),
        (0x01E06C80, "reverse", 0x01618370),
        (0x01E06C80, "sub", 0x01618280),
        (0x01E06C80, "upper", 0x016184D0),
        (0x01E06C80, "pack", 0x01619690),
        (0x01E06C80, "packsize", 0x01619D60),
        (0x01E06C80, "unpack", 0x01619F00),
        (0x01E072D0, "offset", 0x0161C6F0),
        (0x01E072D0, "codepoint", 0x0161C3C0),
        (0x01E072D0, "char", 0x0161C5D0),
        (0x01E072D0, "len", 0x0161C250),
        (0x01E072D0, "codes", 0x0161C870),
        (0x01E073F0, "abs", 0x0161CB60),
        (0x01E073F0, "acos", 0x0161CC90),
        (0x01E073F0, "asin", 0x0161CC60),
        (0x01E073F0, "atan", 0x0161CCC0),
        (0x01E073F0, "ceil", 0x0161CE00),
        (0x01E073F0, "cos", 0x0161CC00),
        (0x01E073F0, "deg", 0x0161D1D0),
        (0x01E073F0, "exp", 0x0161D1A0),
        (0x01E073F0, "tointeger", 0x0161CD20),
        (0x01E073F0, "floor", 0x0161CD80),
        (0x01E073F0, "fmod", 0x0161CE80),
        (0x01E073F0, "ult", 0x0161D090),
        (0x01E073F0, "log", 0x0161D0E0),
        (0x01E073F0, "max", 0x0161D2F0),
        (0x01E073F0, "min", 0x0161D250),
        (0x01E073F0, "modf", 0x0161CF80),
        (0x01E073F0, "rad", 0x0161D210),
        (0x01E073F0, "sin", 0x0161CBD0),
        (0x01E073F0, "sqrt", 0x0161D050),
        (0x01E073F0, "tan", 0x0161CC30),
        (0x01E073F0, "type", 0x0161D390),
        (0x01E07670, "debug", 0x0161E9E0),
        (0x01E07670, "getuservalue", 0x0161DB40),
        (0x01E07670, "gethook", 0x0161E860),
        (0x01E07670, "getinfo", 0x0161DC40),
        (0x01E07670, "getlocal", 0x0161E0D0),
        (0x01E07670, "getregistry", 0x0161DA80),
        (0x01E07670, "getmetatable", 0x0161DAA0),
        (0x01E07670, "getupvalue", 0x0161E3C0),
        (0x01E07670, "upvaluejoin", 0x0161E550),
        (0x01E07670, "upvalueid", 0x0161E4D0),
        (0x01E07670, "setuservalue", 0x0161DBC0),
        (0x01E07670, "sethook", 0x0161E670),
        (0x01E07670, "setlocal", 0x0161E250),
        (0x01E07670, "setmetatable", 0x0161DAE0),
        (0x01E07670, "setupvalue", 0x0161E440),
        (0x01E07670, "traceback", 0x0161EBD0),
        (0x01E07670, "setcstacklimit", 0x0161ECA0),
        (0x02294980, "CreateContext", 0x015E7FA0),
        (0x02294980, "LoadFontFace", 0x015E80C0),
        (0x02294980, "RegisterTag", 0x015E8200),
        (0x022949C0, "contexts", 0x015E8300),
        (0x022949C0, "key_identifier", 0x015E8340),
        (0x022949C0, "key_modifier", 0x015E8380),
        (0x02294A00, "red", 0x015EA090),
        (0x02294A00, "green", 0x015EA0E0),
        (0x02294A00, "blue", 0x015EA130),
        (0x02294A00, "alpha", 0x015EA180),
        (0x02294A00, "rgba", 0x015EA1D0),
        (0x02294A60, "red", 0x015EA250),
        (0x02294A60, "green", 0x015EA2B0),
        (0x02294A60, "blue", 0x015EA310),
        (0x02294A60, "alpha", 0x015EA370),
        (0x02294A60, "rgba", 0x015EA3D0),
        (0x02294AC0, "red", 0x015EAAA0),
        (0x02294AC0, "green", 0x015EAAF0),
        (0x02294AC0, "blue", 0x015EAB40),
        (0x02294AC0, "alpha", 0x015EAB90),
        (0x02294AC0, "rgba", 0x015EABE0),
        (0x02294B20, "red", 0x015EAC70),
        (0x02294B20, "green", 0x015EACE0),
        (0x02294B20, "blue", 0x015EAD50),
        (0x02294B20, "alpha", 0x015EADC0),
        (0x02294B20, "rgba", 0x015EAE30),
        (0x02294B80, "AddEventListener", 0x015EB780),
        (0x02294B80, "CreateDocument", 0x015EBC90),
        (0x02294B80, "LoadDocument", 0x015EBDA0),
        (0x02294B80, "Render", 0x015EBE90),
        (0x02294B80, "UnloadAllDocuments", 0x015EBEC0),
        (0x02294B80, "UnloadDocument", 0x015EBEE0),
        (0x02294B80, "Update", 0x015EBF20),
        (0x02294B80, "OpenDataModel", 0x015EB330),
        (0x02294B80, "ProcessMouseMove", 0x015EB370),
        (0x02294B80, "ProcessMouseButtonDown", 0x015EB3F0),
        (0x02294B80, "ProcessMouseButtonUp", 0x015EB450),
        (0x02294B80, "ProcessMouseWheel", 0x015EB4B0),
        (0x02294B80, "ProcessMouseLeave", 0x015EB520),
        (0x02294B80, "IsMouseInteracting", 0x015EB550),
        (0x02294B80, "ProcessKeyDown", 0x015EB580),
        (0x02294B80, "ProcessKeyUp", 0x015EB5E0),
        (0x02294B80, "ProcessTextInput", 0x015EB640),
        (0x02294CA0, "dimensions", 0x015EBF50),
        (0x02294CA0, "documents", 0x015EBFC0),
        (0x02294CA0, "dp_ratio", 0x015EC030),
        (0x02294CA0, "focus_element", 0x015EC070),
        (0x02294CA0, "hover_element", 0x015EC0D0),
        (0x02294CA0, "name", 0x015EC130),
        (0x02294CA0, "root_element", 0x015EC190),
        (0x02294D70, "PullToFront", 0x015ECE60),
        (0x02294D70, "PushToBack", 0x015ECE80),
        (0x02294D70, "Show", 0x015ECEA0),
        (0x02294D70, "Hide", 0x015ECF20),
        (0x02294D70, "Close", 0x015ECF40),
        (0x02294D70, "CreateElement", 0x015ECF60),
        (0x02294D70, "CreateTextNode", 0x015ED0D0),
        (0x02294E40, "AddEventListener", 0x015EDAB0),
        (0x02294E40, "AppendChild", 0x015EDD10),
        (0x02294E40, "Blur", 0x015EDE10),
        (0x02294E40, "Click", 0x015EDE30),
        (0x02294E40, "DispatchEvent", 0x015EDE50),
        (0x02294E40, "Focus", 0x015EE3A0),
        (0x02294E40, "GetAttribute", 0x015EE3C0),
        (0x02294E40, "GetElementById", 0x015EE4B0),
        (0x02294E40, "GetElementsByTagName", 0x015EE5A0),
        (0x02294E40, "QuerySelector", 0x015EE8B0),
        (0x02294E40, "QuerySelectorAll", 0x015EE9A0),
        (0x02294E40, "Matches", 0x015EECB0),
        (0x02294E40, "HasAttribute", 0x015EED80),
        (0x02294E40, "HasChildNodes", 0x015EEE50),
        (0x02294E40, "InsertBefore", 0x015EEE80),
        (0x02294E40, "IsClassSet", 0x015EEFA0),
        (0x02294E40, "RemoveAttribute", 0x015EF070),
        (0x02294E40, "RemoveChild", 0x015EF130),
        (0x02294E40, "ReplaceChild", 0x015EF1A0),
        (0x02294E40, "ScrollIntoView", 0x015EF2D0),
        (0x02294E40, "SetAttribute", 0x015EF300),
        (0x02294E40, "SetClass", 0x015EF470),
        (0x02294FB0, "attributes", 0x015EF560),
        (0x02294FB0, "child_nodes", 0x015EF5D0),
        (0x02294FB0, "class_name", 0x015EF640),
        (0x02294FB0, "client_left", 0x015EF700),
        (0x02294FB0, "client_height", 0x015EF760),
        (0x02294FB0, "client_top", 0x015EF7C0),
        (0x02294FB0, "client_width", 0x015EF820),
        (0x02294FB0, "first_child", 0x015EF880),
        (0x02294FB0, "id", 0x015EF8E0),
        (0x02294FB0, "inner_rml", 0x015EF940),
        (0x02294FB0, "last_child", 0x015EF9F0),
        (0x02294FB0, "next_sibling", 0x015EFA50),
        (0x02294FB0, "offset_height", 0x015EFAB0),
        (0x02294FB0, "offset_left", 0x015EFB10),
        (0x02294FB0, "offset_parent", 0x015EFB70),
        (0x02294FB0, "offset_top", 0x015EFBD0),
        (0x02294FB0, "offset_width", 0x015EFC30),
        (0x02294FB0, "owner_document", 0x015EFC90),
        (0x02294FB0, "parent_node", 0x015EFCF0),
        (0x02294FB0, "previous_sibling", 0x015EFD50),
        (0x02294FB0, "scroll_height", 0x015EFDB0),
        (0x02294FB0, "scroll_left", 0x015EFE10),
        (0x02294FB0, "scroll_top", 0x015EFE70),
        (0x02294FB0, "scroll_width", 0x015EFED0),
        (0x02294FB0, "style", 0x015EFF30),
        (0x02294FB0, "tag_name", 0x015EFFA0),
        (0x02295160, "class_name", 0x015F0000),
        (0x02295160, "id", 0x015F00F0),
        (0x02295160, "inner_rml", 0x015F01E0),
        (0x02295160, "scroll_left", 0x015F02E0),
        (0x02295160, "scroll_top", 0x015F0350),
        (0x02295290, "current_element", 0x015F2300),
        (0x02295290, "type", 0x015F2360),
        (0x02295290, "target_element", 0x015F2540),
        (0x02295290, "parameters", 0x015F25A0),
        (0x022952E0, "DotProduct", 0x015F3330),
        (0x022952E0, "Normalise", 0x015F33A0),
        (0x022952E0, "Rotate", 0x015F3450),
        (0x02295320, "x", 0x015F3520),
        (0x02295320, "y", 0x015F3570),
        (0x02295320, "magnitude", 0x015F35C0),
        (0x02295390, "x", 0x015F3E20),
        (0x02295390, "y", 0x015F3E70),
        (0x02295390, "magnitude", 0x015F3EC0),
        (0x02295420, "disabled", 0x015F49F0),
        (0x02295420, "name", 0x015F4A40),
        (0x02295420, "value", 0x015F4AF0),
        (0x02295460, "disabled", 0x015F4BB0),
        (0x02295460, "name", 0x015F4C20),
        (0x02295460, "value", 0x015F4D10),
        (0x022954A0, "Select", 0x015F5160),
        (0x022954A0, "SetSelection", 0x015F5180),
        (0x022954A0, "GetSelection", 0x015F51D0),
        (0x022954E0, "checked", 0x015F52B0),
        (0x022954E0, "maxlength", 0x015F53A0),
        (0x022954E0, "size", 0x015F54A0),
        (0x022954E0, "max", 0x015F5590),
        (0x022954E0, "min", 0x015F5680),
        (0x022954E0, "step", 0x015F5770),
        (0x02295550, "checked", 0x015F5860),
        (0x02295550, "maxlength", 0x015F59C0),
        (0x02295550, "size", 0x015F5AC0),
        (0x02295550, "max", 0x015F5BB0),
        (0x02295550, "min", 0x015F5CB0),
        (0x02295550, "step", 0x015F5DB0),
        (0x022955C0, "Add", 0x015F6390),
        (0x022955C0, "Remove", 0x015F6540),
        (0x022955C0, "RemoveAll", 0x015F6690),
        (0x02295650, "Select", 0x015F6BF0),
        (0x02295650, "SetSelection", 0x015F6C10),
        (0x02295650, "GetSelection", 0x015F6C60),
        (0x02295690, "cols", 0x015F6D40),
        (0x02295690, "maxlength", 0x015F6D90),
        (0x02295690, "rows", 0x015F6DE0),
        (0x02295690, "wordwrap", 0x015F6E30),
        (0x022956E0, "cols", 0x015F6E80),
        (0x022956E0, "maxlength", 0x015F6EE0),
        (0x022956E0, "rows", 0x015F6F40),
        (0x022956E0, "wordwrap", 0x015F6FA0),
    };
}
