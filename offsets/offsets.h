// Growtopia x64 offsets - generated 2026-12-05 14:52:34Z
// image base 0x140000000  build hash e68dc8d94c5332ea
#pragma once
namespace gt {
    constexpr uintptr_t kSendPacket = 0x00C57A90; // SendPacket(int type, std::string* text, ENetPeer* peer) - pr
    constexpr uintptr_t kSendPacketRaw = 0x00C57BB0; // SendPacketRaw(int type, void* data, int len, ENetPeer* peer,
    constexpr uintptr_t kProcessTankUpdatePacket = 0x00B520B0; // incoming PACKET_* dispatcher
    constexpr uintptr_t kVariantListSerializeFromMem = 0x012D1700; // VariantList::SerializeFromMem
    constexpr uintptr_t kPacketTypeDispatcher = 0x00A22370; // 
    constexpr uintptr_t kPacketLengthValidator = 0x00C54B20; // 
    constexpr uintptr_t kTrackPacketSender = 0x00B87820; // 
    constexpr uintptr_t kENetHostConnectSetup = 0x00A21F50; // 
    constexpr uintptr_t kPlayerItems_AddItem = 0x00C5C9F0; // 
    constexpr uintptr_t kPlayerItems_HaveRoomForItem = 0x00C5DB80; // 
    constexpr uintptr_t kPlayerItems_RemoveItem = 0x00C5F300; // 
    constexpr uintptr_t kInventoryIllegalItemPurge = 0x00C5F450; // 
    constexpr uintptr_t kItemsDatLoader = 0x00C73A40; // 
    constexpr uintptr_t kItemValidator = 0x00C734E0; // 
    constexpr uintptr_t kItemHashCheck = 0x00C45040; // 
    constexpr uintptr_t kItemSurfaceRender = 0x00A538D0; // 
    constexpr uintptr_t kChooseVisual = 0x00C93EA0; // 
    constexpr uintptr_t kWorld_Load = 0x0148F0E0; // 
    constexpr uintptr_t kWorldVersionCheck = 0x00B520B0; // 
    constexpr uintptr_t kTileExtraParser = 0x00C85370; // 
    constexpr uintptr_t kWhiteDoorLookup = 0x0148E8E0; // 
    constexpr uintptr_t kTilesheetLoader = 0x00A42A80; // 
    constexpr uintptr_t kBgItemMapValidator = 0x00C74280; // 
    constexpr uintptr_t kNetAvatar_OnAvatarBePaintBalled = 0x00AFB940; // 
    constexpr uintptr_t kPunchHackDetector = 0x00B004E0; // 
    constexpr uintptr_t kPunchNoTileHandler = 0x009C02C0; // 
    constexpr uintptr_t kHarvestInteraction = 0x00A2B060; // 
    constexpr uintptr_t kCameraManager = 0x00A3EEB0; // 
    constexpr uintptr_t kDialogBuilder = 0x00D10A90; // 
    constexpr uintptr_t kBannerDialogBuilder = 0x00D8DAF0; // 
    constexpr uintptr_t kEnableAllButtonsEntity = 0x0122A650; // 
    constexpr uintptr_t kController_PushController = 0x00DA2790; // 
    constexpr uintptr_t kController_PopController = 0x00DA2570; // 
    constexpr uintptr_t kController_PushChildController = 0x010A9D40; // 
    constexpr uintptr_t kController_OnActivate = 0x00DEB8E0; // 
    constexpr uintptr_t kController_Deactivate = 0x00DEB520; // 
    constexpr uintptr_t kController_Release = 0x009957F0; // 
    constexpr uintptr_t kUIController_OnActivate = 0x010FECB0; // 
    constexpr uintptr_t kUIController_OnDeactivate = 0x010FF2A0; // 
    constexpr uintptr_t kUIController_RemoveScreenView = 0x010FF520; // 
    constexpr uintptr_t kParticleEmitter_GetPaintballColor = 0x00E3A9C0; // 
    constexpr uintptr_t kRTFont_GetColorFromString = 0x00D7B380; // 
    constexpr uintptr_t kResourceManager_GetSurfaceResource = 0x01298620; // 
    constexpr uintptr_t kVideoModeManager_SetVideoMode = 0x00DDBA90; // 
    constexpr uintptr_t kVideoModeManager_SetFullscreen = 0x00DDB3A0; // 
    constexpr uintptr_t kVideoModeManager_AddVideoMode = 0x00DD8CD0; // self-naming anchor: AddVideoMode logs its own name once; a 5
    constexpr uintptr_t kVideoModeManager_GetCustomVideoModes = 0x00DD9290; // 
    constexpr uintptr_t kVideoModeManager_OnWMSize = 0x00DDB470; // 
    constexpr uintptr_t kIAPManager_LoadCurrenciesConfig = 0x011DCAB0; // 
    constexpr uintptr_t kIAPManager_ctor = 0x011E92F0; // 
    constexpr uintptr_t kApp_Kill = 0x00994660; // 
    constexpr uintptr_t kStoreBuyPacketPath = 0x00D898D0; // 
    constexpr uintptr_t kTileCoordinateHandler = 0x009BE870; // 
    constexpr uintptr_t kLogDisplayEntityBuilder = 0x0122E240; // NOT LogToConsole: the sole owner of this string also refs Ge
    constexpr uintptr_t kItemRendererXmlLoader = 0x00FEFD30; // parses GameData/ItemRenderers/*.xml: ItemRenderer/StateMachi
    constexpr uintptr_t kBattlePetConfigLoader = 0x00BDF570; // 
    constexpr uintptr_t kOwlsOfAthenaPets_RenderPet = 0x00786130; // 
    constexpr uintptr_t kFlying2Pets_RenderPet = 0x008FC130; // 
    constexpr uintptr_t kScepter_RenderPet = 0x006AE840; // 
    constexpr uintptr_t kOwlsOfAthenaPets_OnRespawned = 0x00771310; // 
    constexpr uintptr_t kFlying2Pets_OnRespawned = 0x008E6D40; // 
    constexpr uintptr_t kFactionIconLoader = 0x00AF5F40; // 
    constexpr uintptr_t kTextOverlayActionHandler = 0x00B4EE40; // msg|/file|/imageFile|/delayMS| overlay+audio handler
    constexpr uintptr_t kInventoryTabUI = 0x010CD2C0; // growid|/tabblocks|/tabseeds|/taball| inventory tabs
    constexpr uintptr_t kCaptchaInputDialog = 0x00D1FF00; // 
    constexpr uintptr_t kWorldTileMap = 0x00C9B740; // the tile-map container: dimensions + tile count
    constexpr uintptr_t kTileLookupGuard = 0x009D5CB0; // tile lookup / punch target resolution
    constexpr uintptr_t kTilesheetPageLoader = 0x00D222B0; // tile sheet texture loader
    constexpr uintptr_t kWorldValidation = 0x01116790; // world validation pass
    constexpr uintptr_t kWeaponDamageTierText = 0x00C21EC0; // weapon damage tier description
    constexpr uintptr_t kGrowtorialButton = 0x00CD5E40; // 
    constexpr uintptr_t kWorldLockText = 0x00B077F0; // 
    constexpr uintptr_t kSeedTreeItemPath = 0x00D008D0; // 
    constexpr uintptr_t kTileDefinitionsLoader = 0x00C40520; // 
    constexpr uintptr_t kWeatherEffectText = 0x00C19610; // 
    constexpr uintptr_t kItemEffectVariantDispatcher = 0x00B122C0; // second On* dispatcher (43 handlers): item/cosmetic effect va
    constexpr uintptr_t kOnDeathEquipTagHandler = 0x00FF6690; // also OnEquipTag; death + equip-tag handling
    constexpr uintptr_t kOnDisconnectedHandler = 0x00B47AA0; // 
    constexpr uintptr_t kOnErrorFinishHandler = 0x00A81B00; // also OnFinish
    constexpr uintptr_t kOnOverMoveHandler = 0x01206940; // also OnOverEnd; hover/drag move
    constexpr uintptr_t kOnEventHandler = 0x01087BB0; // 
    constexpr uintptr_t kOnRenderHandler = 0x01277620; // 
    constexpr uintptr_t kOnFakeScrollToEntity = 0x01269650; // 
    constexpr uintptr_t kOnButtonSelectedHandler = 0x00D25B40; // 
    constexpr uintptr_t kTradeHandler = 0x00D9CEF0; // 
    constexpr uintptr_t kTradeOtherPlayerGuard = 0x00D9B7B0; // 
    constexpr uintptr_t kStateMachineTransitions = 0x0104FF60; // item-renderer state-machine transitions
    constexpr uintptr_t kAnimCurveKeyFrameParser = 0x0102BEE0; // animation curve/keyframe parser
    constexpr uintptr_t kSpriteAnimStateParser = 0x01032E80; // sprite animation: playOnState/isLoop
    constexpr uintptr_t kAnimTimeParser = 0x0102D9D0; // 
    constexpr uintptr_t kParticleEmitterParser = 0x00E3A9C0; // particle emitter definitions
    constexpr uintptr_t kRendererConditionParser = 0x010523A0; // state-machine <Condition> evaluation
    constexpr uintptr_t kSpriteRenderParser = 0x008EC900; // 
    constexpr uintptr_t kLoginPacketBuilder = 0x00DEDC20; // 
    constexpr uintptr_t kTileActionBuilder = 0x00B02940; // 
    constexpr uintptr_t kDialogButtonBuilder = 0x0110F0E0; // 
    constexpr uintptr_t kNetAvatarSpawnHandler = 0x00B4D330; // 
    constexpr uintptr_t kGameUpdatePacketSerializer = 0x00A244A0; // 
    constexpr uintptr_t kNetAvatarNetIDEmitter = 0x00B4A2A0; // 
    constexpr uintptr_t kIAPPurchaseValidation = 0x00D363B0; // 
    constexpr uintptr_t kOnVariantDispatcher = 0x00B41430; // 
    constexpr uintptr_t kPunchAction = 0x00E08EB0; // 
    constexpr uintptr_t kGetApp = 0x009911F0; // leaf without unwind data; not a .pdata entry
    constexpr uintptr_t kGetClient = 0x00A21F30; // kAppClientOffset = 0xAD0 (derived)
    constexpr uintptr_t kGetPacketProcessor = 0x00B3C030; // kAppPacketProcessorOffset = 0x1218 (derived)
    constexpr uintptr_t kGetLocalAvatar = 0x00B3C390; // kPacketProcessorLocalAvatarOffset = 0x1D0 (derived)

    struct Binding { const char* name; unsigned int rva; };
    struct BindingTable { unsigned int rva; const Binding* rows; int count; };
    constexpr Binding kBind0[] = {
        {"_G", 0x01614820},
        {"package", 0x0161FBE0},
        {"coroutine", 0x01614E90},
        {"table", 0x01615E00},
        {"io", 0x01617610},
        {"os", 0x01618200},
        {"string", 0x0161C180},
        {"math", 0x0161D940},
        {"utf8", 0x0161CAE0},
        {"debug", 0x0161ED80},
    };
    constexpr Binding kBind1[] = {
        {"assert", 0x016137B0},
        {"collectgarbage", 0x01614160},
        {"dofile", 0x01613720},
        {"error", 0x01613E70},
        {"getmetatable", 0x01613EF0},
        {"ipairs", 0x016144E0},
        {"loadfile", 0x01614530},
        {"load", 0x01613620},
        {"next", 0x016143E0},
        {"pairs", 0x01614440},
        {"pcall", 0x01613950},
        {"print", 0x01613AE0},
        {"warn", 0x01613BD0},
        {"rawequal", 0x01614000},
        {"rawlen", 0x01614050},
        {"rawget", 0x016140B0},
        {"rawset", 0x01614100},
        {"select", 0x01613890},
        {"setmetatable", 0x01613F50},
        {"tonumber", 0x01613C80},
        {"tostring", 0x01613AB0},
        {"type", 0x01614380},
        {"xpcall", 0x016139F0},
    };
    constexpr Binding kBind2[] = {
        {"create", 0x01614950},
        {"resume", 0x016148A0},
        {"running", 0x01614B30},
        {"status", 0x01614A50},
        {"wrap", 0x016149B0},
        {"yield", 0x01614A20},
        {"isyieldable", 0x01614AC0},
        {"close", 0x01614B60},
    };
    constexpr Binding kBind3[] = {
        {"concat", 0x01615440},
        {"insert", 0x01614EE0},
        {"pack", 0x01615670},
        {"unpack", 0x01615720},
        {"remove", 0x01615070},
        {"move", 0x016151F0},
        {"sort", 0x01615810},
    };
    constexpr Binding kBind4[] = {
        {"close", 0x016166A0},
        {"flush", 0x01616450},
        {"input", 0x01615E50},
        {"lines", 0x01615FC0},
        {"open", 0x01616790},
        {"output", 0x01615EE0},
        {"popen", 0x016168D0},
        {"read", 0x016160E0},
        {"tmpfile", 0x016169B0},
        {"type", 0x01616560},
        {"write", 0x016161B0},
    };
    constexpr Binding kBind5[] = {
        {"read", 0x01616150},
        {"write", 0x01616220},
        {"lines", 0x01615F70},
        {"flush", 0x016164E0},
        {"seek", 0x01616290},
        {"close", 0x01616630},
        {"setvbuf", 0x01616380},
    };
    constexpr Binding kBind6[] = {
        {"__gc", 0x01616730},
        {"__close", 0x01616730},
        {"__tostring", 0x016165D0},
    };
    constexpr Binding kBind7[] = {
        {"clock", 0x01617F70},
        {"date", 0x01617820},
        {"difftime", 0x01617C30},
        {"execute", 0x01617D70},
        {"exit", 0x01617CF0},
        {"getenv", 0x01617F30},
        {"remove", 0x01617DE0},
        {"rename", 0x01617E40},
        {"setlocale", 0x01617C80},
        {"time", 0x01617AA0},
        {"tmpname", 0x01617EC0},
    };
    constexpr Binding kBind8[] = {
        {"byte", 0x01618720},
        {"char", 0x01618840},
        {"dump", 0x01618920},
    };
    constexpr Binding kBind9[] = {
        {"format", 0x01618E50},
        {"gmatch", 0x01618AF0},
        {"gsub", 0x01618C00},
        {"len", 0x01618250},
        {"lower", 0x01618410},
    };
    constexpr Binding kBind10[] = {
        {"rep", 0x01618590},
        {"reverse", 0x01618370},
        {"sub", 0x01618280},
        {"upper", 0x016184D0},
        {"pack", 0x01619690},
        {"packsize", 0x01619D60},
        {"unpack", 0x01619F00},
    };
    constexpr Binding kBind11[] = {
        {"offset", 0x0161C6F0},
        {"codepoint", 0x0161C3C0},
        {"char", 0x0161C5D0},
        {"len", 0x0161C250},
        {"codes", 0x0161C870},
    };
    constexpr Binding kBind12[] = {
        {"abs", 0x0161CB60},
        {"acos", 0x0161CC90},
        {"asin", 0x0161CC60},
        {"atan", 0x0161CCC0},
        {"ceil", 0x0161CE00},
        {"cos", 0x0161CC00},
        {"deg", 0x0161D1D0},
        {"exp", 0x0161D1A0},
        {"tointeger", 0x0161CD20},
        {"floor", 0x0161CD80},
        {"fmod", 0x0161CE80},
        {"ult", 0x0161D090},
        {"log", 0x0161D0E0},
        {"max", 0x0161D2F0},
        {"min", 0x0161D250},
        {"modf", 0x0161CF80},
        {"rad", 0x0161D210},
        {"sin", 0x0161CBD0},
        {"sqrt", 0x0161D050},
        {"tan", 0x0161CC30},
        {"type", 0x0161D390},
    };
    constexpr Binding kBind13[] = {
        {"debug", 0x0161E9E0},
        {"getuservalue", 0x0161DB40},
        {"gethook", 0x0161E860},
        {"getinfo", 0x0161DC40},
        {"getlocal", 0x0161E0D0},
        {"getregistry", 0x0161DA80},
        {"getmetatable", 0x0161DAA0},
        {"getupvalue", 0x0161E3C0},
        {"upvaluejoin", 0x0161E550},
        {"upvalueid", 0x0161E4D0},
        {"setuservalue", 0x0161DBC0},
        {"sethook", 0x0161E670},
        {"setlocal", 0x0161E250},
        {"setmetatable", 0x0161DAE0},
        {"setupvalue", 0x0161E440},
        {"traceback", 0x0161EBD0},
        {"setcstacklimit", 0x0161ECA0},
    };
    constexpr Binding kBind14[] = {
        {"CreateContext", 0x015E7FA0},
        {"LoadFontFace", 0x015E80C0},
        {"RegisterTag", 0x015E8200},
    };
    constexpr Binding kBind15[] = {
        {"contexts", 0x015E8300},
        {"key_identifier", 0x015E8340},
        {"key_modifier", 0x015E8380},
    };
    constexpr Binding kBind16[] = {
        {"red", 0x015EA090},
        {"green", 0x015EA0E0},
        {"blue", 0x015EA130},
        {"alpha", 0x015EA180},
        {"rgba", 0x015EA1D0},
    };
    constexpr Binding kBind17[] = {
        {"red", 0x015EA250},
        {"green", 0x015EA2B0},
        {"blue", 0x015EA310},
        {"alpha", 0x015EA370},
        {"rgba", 0x015EA3D0},
    };
    constexpr Binding kBind18[] = {
        {"red", 0x015EAAA0},
        {"green", 0x015EAAF0},
        {"blue", 0x015EAB40},
        {"alpha", 0x015EAB90},
        {"rgba", 0x015EABE0},
    };
    constexpr Binding kBind19[] = {
        {"red", 0x015EAC70},
        {"green", 0x015EACE0},
        {"blue", 0x015EAD50},
        {"alpha", 0x015EADC0},
        {"rgba", 0x015EAE30},
    };
    constexpr Binding kBind20[] = {
        {"AddEventListener", 0x015EB780},
        {"CreateDocument", 0x015EBC90},
        {"LoadDocument", 0x015EBDA0},
        {"Render", 0x015EBE90},
        {"UnloadAllDocuments", 0x015EBEC0},
        {"UnloadDocument", 0x015EBEE0},
        {"Update", 0x015EBF20},
        {"OpenDataModel", 0x015EB330},
        {"ProcessMouseMove", 0x015EB370},
        {"ProcessMouseButtonDown", 0x015EB3F0},
        {"ProcessMouseButtonUp", 0x015EB450},
        {"ProcessMouseWheel", 0x015EB4B0},
        {"ProcessMouseLeave", 0x015EB520},
        {"IsMouseInteracting", 0x015EB550},
        {"ProcessKeyDown", 0x015EB580},
        {"ProcessKeyUp", 0x015EB5E0},
        {"ProcessTextInput", 0x015EB640},
    };
    constexpr Binding kBind21[] = {
        {"dimensions", 0x015EBF50},
        {"documents", 0x015EBFC0},
        {"dp_ratio", 0x015EC030},
        {"focus_element", 0x015EC070},
        {"hover_element", 0x015EC0D0},
        {"name", 0x015EC130},
        {"root_element", 0x015EC190},
    };
    constexpr Binding kBind22[] = {
        {"PullToFront", 0x015ECE60},
        {"PushToBack", 0x015ECE80},
        {"Show", 0x015ECEA0},
        {"Hide", 0x015ECF20},
        {"Close", 0x015ECF40},
        {"CreateElement", 0x015ECF60},
        {"CreateTextNode", 0x015ED0D0},
    };
    constexpr Binding kBind23[] = {
        {"AddEventListener", 0x015EDAB0},
        {"AppendChild", 0x015EDD10},
        {"Blur", 0x015EDE10},
        {"Click", 0x015EDE30},
        {"DispatchEvent", 0x015EDE50},
        {"Focus", 0x015EE3A0},
        {"GetAttribute", 0x015EE3C0},
        {"GetElementById", 0x015EE4B0},
        {"GetElementsByTagName", 0x015EE5A0},
        {"QuerySelector", 0x015EE8B0},
        {"QuerySelectorAll", 0x015EE9A0},
        {"Matches", 0x015EECB0},
        {"HasAttribute", 0x015EED80},
        {"HasChildNodes", 0x015EEE50},
        {"InsertBefore", 0x015EEE80},
        {"IsClassSet", 0x015EEFA0},
        {"RemoveAttribute", 0x015EF070},
        {"RemoveChild", 0x015EF130},
        {"ReplaceChild", 0x015EF1A0},
        {"ScrollIntoView", 0x015EF2D0},
        {"SetAttribute", 0x015EF300},
        {"SetClass", 0x015EF470},
    };
    constexpr Binding kBind24[] = {
        {"attributes", 0x015EF560},
        {"child_nodes", 0x015EF5D0},
        {"class_name", 0x015EF640},
        {"client_left", 0x015EF700},
        {"client_height", 0x015EF760},
        {"client_top", 0x015EF7C0},
        {"client_width", 0x015EF820},
        {"first_child", 0x015EF880},
        {"id", 0x015EF8E0},
        {"inner_rml", 0x015EF940},
        {"last_child", 0x015EF9F0},
        {"next_sibling", 0x015EFA50},
        {"offset_height", 0x015EFAB0},
        {"offset_left", 0x015EFB10},
        {"offset_parent", 0x015EFB70},
        {"offset_top", 0x015EFBD0},
        {"offset_width", 0x015EFC30},
        {"owner_document", 0x015EFC90},
        {"parent_node", 0x015EFCF0},
        {"previous_sibling", 0x015EFD50},
        {"scroll_height", 0x015EFDB0},
        {"scroll_left", 0x015EFE10},
        {"scroll_top", 0x015EFE70},
        {"scroll_width", 0x015EFED0},
        {"style", 0x015EFF30},
        {"tag_name", 0x015EFFA0},
    };
    constexpr Binding kBind25[] = {
        {"class_name", 0x015F0000},
        {"id", 0x015F00F0},
        {"inner_rml", 0x015F01E0},
        {"scroll_left", 0x015F02E0},
        {"scroll_top", 0x015F0350},
    };
    constexpr Binding kBind26[] = {
        {"current_element", 0x015F2300},
        {"type", 0x015F2360},
        {"target_element", 0x015F2540},
        {"parameters", 0x015F25A0},
    };
    constexpr Binding kBind27[] = {
        {"DotProduct", 0x015F3330},
        {"Normalise", 0x015F33A0},
        {"Rotate", 0x015F3450},
    };
    constexpr Binding kBind28[] = {
        {"x", 0x015F3520},
        {"y", 0x015F3570},
        {"magnitude", 0x015F35C0},
    };
    constexpr Binding kBind29[] = {
        {"x", 0x015F3E20},
        {"y", 0x015F3E70},
        {"magnitude", 0x015F3EC0},
    };
    constexpr Binding kBind30[] = {
        {"disabled", 0x015F49F0},
        {"name", 0x015F4A40},
        {"value", 0x015F4AF0},
    };
    constexpr Binding kBind31[] = {
        {"disabled", 0x015F4BB0},
        {"name", 0x015F4C20},
        {"value", 0x015F4D10},
    };
    constexpr Binding kBind32[] = {
        {"Select", 0x015F5160},
        {"SetSelection", 0x015F5180},
        {"GetSelection", 0x015F51D0},
    };
    constexpr Binding kBind33[] = {
        {"checked", 0x015F52B0},
        {"maxlength", 0x015F53A0},
        {"size", 0x015F54A0},
        {"max", 0x015F5590},
        {"min", 0x015F5680},
        {"step", 0x015F5770},
    };
    constexpr Binding kBind34[] = {
        {"checked", 0x015F5860},
        {"maxlength", 0x015F59C0},
        {"size", 0x015F5AC0},
        {"max", 0x015F5BB0},
        {"min", 0x015F5CB0},
        {"step", 0x015F5DB0},
    };
    constexpr Binding kBind35[] = {
        {"Add", 0x015F6390},
        {"Remove", 0x015F6540},
        {"RemoveAll", 0x015F6690},
    };
    constexpr Binding kBind36[] = {
        {"Select", 0x015F6BF0},
        {"SetSelection", 0x015F6C10},
        {"GetSelection", 0x015F6C60},
    };
    constexpr Binding kBind37[] = {
        {"cols", 0x015F6D40},
        {"maxlength", 0x015F6D90},
        {"rows", 0x015F6DE0},
        {"wordwrap", 0x015F6E30},
    };
    constexpr Binding kBind38[] = {
        {"cols", 0x015F6E80},
        {"maxlength", 0x015F6EE0},
        {"rows", 0x015F6F40},
        {"wordwrap", 0x015F6FA0},
    };
    constexpr BindingTable kBindingTables[] = {
        {0x01E05030, kBind0, 10},
        {0x01E05CD0, kBind1, 23},
        {0x01E06100, kBind2, 8},
        {0x01E06300, kBind3, 7},
        {0x01E06490, kBind4, 11},
        {0x01E06550, kBind5, 7},
        {0x01E065E0, kBind6, 3},
        {0x01E06950, kBind7, 11},
        {0x01E06BE0, kBind8, 3},
        {0x01E06C20, kBind9, 5},
        {0x01E06C80, kBind10, 7},
        {0x01E072D0, kBind11, 5},
        {0x01E073F0, kBind12, 21},
        {0x01E07670, kBind13, 17},
        {0x02294980, kBind14, 3},
        {0x022949C0, kBind15, 3},
        {0x02294A00, kBind16, 5},
        {0x02294A60, kBind17, 5},
        {0x02294AC0, kBind18, 5},
        {0x02294B20, kBind19, 5},
        {0x02294B80, kBind20, 17},
        {0x02294CA0, kBind21, 7},
        {0x02294D70, kBind22, 7},
        {0x02294E40, kBind23, 22},
        {0x02294FB0, kBind24, 26},
        {0x02295160, kBind25, 5},
        {0x02295290, kBind26, 4},
        {0x022952E0, kBind27, 3},
        {0x02295320, kBind28, 3},
        {0x02295390, kBind29, 3},
        {0x02295420, kBind30, 3},
        {0x02295460, kBind31, 3},
        {0x022954A0, kBind32, 3},
        {0x022954E0, kBind33, 6},
        {0x02295550, kBind34, 6},
        {0x022955C0, kBind35, 3},
        {0x02295650, kBind36, 3},
        {0x02295690, kBind37, 4},
        {0x022956E0, kBind38, 4},
    };
}
