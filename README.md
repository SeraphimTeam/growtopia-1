# Growtopia offsets

**Latest Growtopia client**

| Version | Build Number | Updated (UTC) |
|---|---:|---|
| v5.62 | `018102026` | 2026-11-18 11:59:19 UTC |

**Image**

| | |
|---|---|
| image base | `0x140000000` |
| `.text` | `0x00001000-0x01C85350` |
| SHA-256 | `22cf77f4b20e4265b3b24d52c6f244089806d89f91bb5fa98f77316214963087` |
| functions in `.pdata` | 75082 |
| generated | 2026-11-30 17:41:08Z |

| Status | Count | Meaning |
| ------ | ----: | ------- |
| VERIFIED | 400 | Address is a `.pdata` function start in the executable `.text` segment |
| CHECK | 2 | Resolved but did not satisfy every check |
| UNRESOLVED | 4 | No single owner found for the anchor |

**Total functions/methods documented:** `402`

---

## Part 1 - Engine & gameplay functions (anchor-string resolution)

| Category | Function | Offset (RVA) | Size | Status | Anchor string / evidence |
| -------- | -------- | ------------ | ---: | ------ | ------------------------ |
| anticheat | `PunchHackDetector` | `0x00B004E0` | 3314 | VERIFIED | `Punch hack detected!` |
| app | `GetApp` | `0x009911F0` | 8 | CHECK | `mov rax,[rip];ret pattern` |
| app | `App_Kill` | `0x00994660` | 592 | VERIFIED | `Don't call App::Kill() again.` |
| app | `GetClient` | `0x00A21F30` | - | VERIFIED | `singleton accessor chain from GetApp` |
| app | `GetPacketProcessor` | `0x00B3C030` | - | VERIFIED | `singleton accessor chain from GetApp` |
| app | `GetLocalAvatar` | `0x00B3C390` | - | CHECK | `singleton accessor chain from GetApp` |
| camera | `CameraManager` | `0x00A3EEB0` | 375 | VERIFIED | `warning: No camera was active` |
| combat | `PunchNoTileHandler` | `0x009C02C0` | 73012 | VERIFIED | `a punch was sent with no tile!` |
| combat | `HarvestInteraction` | `0x00A2B060` | 3894 | VERIFIED | `You can harvest it by punching!` |
| combat | `WeaponDamageTierText` | `0x00C21EC0` | 710 | VERIFIED | `Increases the damage of all Tier 1 Weapons.<CR> `210%``` |
| combat | `PunchAction` | `0x00E08EB0` | 6996 | VERIFIED | `Punch! + audio/punch_organic.wav` |
| combat | `OnDeathEquipTagHandler` | `0x00FF6690` | 8898 | VERIFIED | `OnDeath` |
| econ | `IAPPurchaseValidation` | `0x00D363B0` | 7344 | VERIFIED | `action\|houston_validation_done + currency\| + purchaseState\|` |
| econ | `StoreBuyPacketPath` | `0x00D898D0` | 9274 | VERIFIED | `OnStoreBuyConfirm` |
| economy | `IAPManager_LoadCurrenciesConfig` | `0x011DCAB0` | 1603 | VERIFIED | `IAPManager::LoadCurrenciesConfig() text.empty` |
| economy | `IAPManager_ctor` | `0x011E92F0` | 510 | VERIFIED | `IAPManager::IAPManager() iapText.empty` |
| fx | `SpriteRenderParser` | `0x008EC900` | 344 | VERIFIED | `SpriteRender` |
| fx | `RTFont_GetColorFromString` | `0x00D7B380` | 117 | VERIFIED | `RTFont::GetColorFromString> Bad code` |
| fx | `ParticleEmitter_GetPaintballColor` | `0x00E3A9C0` | 260 | VERIFIED | `ParticleEmitter::GetPaintballColor() un-defined color` |
| fx | `ParticleEmitterParser` | `0x00E3A9C0` | 260 | VERIFIED | `Emitter` |
| fx | `AnimCurveKeyFrameParser` | `0x0102BEE0` | 1507 | VERIFIED | `KeyFrame` |
| fx | `AnimTimeParser` | `0x0102D9D0` | 508 | VERIFIED | `animTime` |
| fx | `SpriteAnimStateParser` | `0x01032E80` | 1419 | VERIFIED | `playOnState` |
| fx | `StateMachineTransitions` | `0x0104FF60` | 3532 | VERIFIED | `Transitions` |
| fx | `RendererConditionParser` | `0x010523A0` | 809 | VERIFIED | `Condition` |
| fx | `OnRenderHandler` | `0x01277620` | 4477 | VERIFIED | `OnRender` |
| fx | `ResourceManager_GetSurfaceResource` | `0x01298620` | 781 | VERIFIED | `ResourceManager::GetSurfaceResource: Unable to load %s` |
| gfx | `VideoModeManager_AddVideoMode` | `0x00DD8CD0` | 264 | VERIFIED | `VideoModeManager::AddVideoMode` |
| gfx | `VideoModeManager_GetCustomVideoModes` | `0x00DD9290` | 436 | VERIFIED | `VideoModeManager::GetCustomVideoModes` |
| gfx | `VideoModeManager_SetFullscreen` | `0x00DDB3A0` | 141 | VERIFIED | `VideoModeManager::SetFullscreenVideoMode` |
| gfx | `VideoModeManager_OnWMSize` | `0x00DDB470` | 479 | VERIFIED | `VideoModeManager::OnWMSize` |
| gfx | `VideoModeManager_SetVideoMode` | `0x00DDBA90` | 384 | VERIFIED | `VideoModeManager::SetVideoMode` |
| inventory | `ItemSurfaceRender` | `0x00A538D0` | 40099 | VERIFIED | `ERROR: Surface for item %d not loaded!` |
| inventory | `ItemHashCheck` | `0x00C45040` | 4293 | VERIFIED | `Warning: No hash found for item %d` |
| inventory | `PlayerItems_AddItem` | `0x00C5C9F0` | 315 | VERIFIED | `PlayerItems::AddItem() nullptr == pItemInfo itemID=%d` |
| inventory | `PlayerItems_HaveRoomForItem` | `0x00C5DB80` | 214 | VERIFIED | `PlayerItems::HaveRoomForItem() can not be.` |
| inventory | `PlayerItems_RemoveItem` | `0x00C5F300` | 324 | VERIFIED | `Error, can't remove all %d items of type %d from inventory` |
| inventory | `InventoryIllegalItemPurge` | `0x00C5F450` | 1256 | VERIFIED | `[Removing Illegal Item] [Glitch] %d for player` |
| inventory | `ItemValidator` | `0x00C734E0` | 1019 | VERIFIED | `Illegal item %d in %s` |
| inventory | `ItemsDatLoader` | `0x00C73A40` | 2065 | VERIFIED | `Bad itemID %d in %s, skipping` |
| inventory | `ChooseVisual` | `0x00C93EA0` | 620 | VERIFIED | `ChooseVisual: ItemId not found: %d` |
| net | `ENetHostConnectSetup` | `0x00A21F50` | 470 | VERIFIED | `No available peers for initiating an ENet connection.` |
| net | `PacketTypeDispatcher` | `0x00A22370` | 1360 | VERIFIED | `Got unknown packet type: %d` |
| net | `GameUpdatePacketSerializer` | `0x00A244A0` | 185 | VERIFIED | `GameUpdatePacket data: ` |
| net | `OnErrorFinishHandler` | `0x00A81B00` | 3511 | VERIFIED | `OnError` |
| net | `TileActionBuilder` | `0x00B02940` | 2289 | VERIFIED | `tileY\|` |
| net | `OnDisconnectedHandler` | `0x00B47AA0` | 54 | VERIFIED | `OnDisconnected` |
| net | `ProcessTankUpdatePacket` | `0x00B520B0` | 17672 | VERIFIED | `Error reading function packet, ignoring` |
| net | `TrackPacketSender` | `0x00B87820` | 3880 | VERIFIED | `Bad Track Packet , eventName not defined` |
| net | `PacketLengthValidator` | `0x00C54B20` | 41 | VERIFIED | `Bad packet length, ignoring message` |
| net | `SendPacket` | `0x00C57A90` | 183 | VERIFIED | `Bad peer` |
| net | `SendPacketRaw` | `0x00C57BB0` | 418 | VERIFIED | `Huge Packet Size %d` |
| net | `LoginPacketBuilder` | `0x00DEDC20` | 14277 | VERIFIED | `tankIDName\| + requestedName\| + rid\|` |
| net | `DialogButtonBuilder` | `0x0110F0E0` | 3790 | VERIFIED | `button\|` |
| net | `VariantListSerializeFromMem` | `0x012D1700` | 892 | VERIFIED | `unknown var type` |
| pets | `Scepter_RenderPet` | `0x006AE840` | 866 | VERIFIED | `ScepterOfTheHonorGuardLogics::RenderPet` |
| pets | `OwlsOfAthenaPets_OnRespawned` | `0x00771310` | 146 | VERIFIED | `OwlsOfAthenaPetsLogics::OnRespawned` |
| pets | `OwlsOfAthenaPets_RenderPet` | `0x00786130` | 2339 | VERIFIED | `OwlsOfAthenaPetsLogics::RenderPet` |
| pets | `Flying2Pets_OnRespawned` | `0x008E6D40` | 146 | VERIFIED | `Flying2PetsLogics::OnRespawned` |
| pets | `Flying2Pets_RenderPet` | `0x008FC130` | 1959 | VERIFIED | `Flying2PetsLogics::RenderPet` |
| pets | `BattlePetConfigLoader` | `0x00BDF570` | 989 | VERIFIED | `Can't load BattlePet info config: %s, error: %s, offset: %d` |
| physics | `ItemRendererXmlLoader` | `0x00FEFD30` | 11502 | VERIFIED | `PhysicsBody %s wasn't loaded correct.` |
| player | `FactionIconLoader` | `0x00AF5F40` | 13239 | VERIFIED | `Error loading Faction icons` |
| player | `NetAvatar_OnAvatarBePaintBalled` | `0x00AFB940` | 582 | VERIFIED | `NetAvatar::OnAvatarBePaintBalled sourceNetID is invalid=%d` |
| player | `NetAvatarNetIDEmitter` | `0x00B4A2A0` | 248 | VERIFIED | `netID\|` |
| player | `NetAvatarSpawnHandler` | `0x00B4D330` | 3665 | VERIFIED | `netID\| + mstate\| + smstate\|` |
| trade | `TradeOtherPlayerGuard` | `0x00D9B7B0` | 4432 | VERIFIED | `other player doesn't exist!` |
| trade | `TradeHandler` | `0x00D9CEF0` | 2294 | VERIFIED | `CancelTrade` |
| ui | `Controller_Release` | `0x009957F0` | 479 | VERIFIED | `Controller::Release` |
| ui | `ItemEffectVariantDispatcher` | `0x00B122C0` | 11776 | VERIFIED | `OnBalloonBunnyUpdate` |
| ui | `OnVariantDispatcher` | `0x00B41430` | 21440 | VERIFIED | `OnZoomCamera + OnPinchMod + OnActivateMenusRequest + OnStoreRequest` |
| ui | `TextOverlayActionHandler` | `0x00B4EE40` | 3702 | VERIFIED | `audioFile\|` |
| ui | `GrowtorialButton` | `0x00CD5E40` | 4370 | VERIFIED | `Error with add_commnty_growtorial_bttn parms` |
| ui | `DialogBuilder` | `0x00D10A90` | 30966 | VERIFIED | `Error with add_searchable_item_list parms` |
| ui | `CaptchaInputDialog` | `0x00D1FF00` | 7496 | VERIFIED | `\|CaptchaID\|` |
| ui | `OnButtonSelectedHandler` | `0x00D25B40` | 4497 | VERIFIED | `OnButtonSelected` |
| ui | `BannerDialogBuilder` | `0x00D8DAF0` | 9568 | VERIFIED | `Error with add_banner parms` |
| ui | `Controller_PopController` | `0x00DA2570` | 534 | VERIFIED | `Controller::PopController` |
| ui | `Controller_PushController` | `0x00DA2790` | 711 | VERIFIED | `Controller::PushController` |
| ui | `Controller_Deactivate` | `0x00DEB520` | 628 | VERIFIED | `Controller::Deactivate` |
| ui | `Controller_OnActivate` | `0x00DEB8E0` | 465 | VERIFIED | `Controller::OnActivate` |
| ui | `OnEventHandler` | `0x01087BB0` | 3202 | VERIFIED | `OnEvent` |
| ui | `Controller_PushChildController` | `0x010A9D40` | 680 | VERIFIED | `Controller::PushChildController` |
| ui | `InventoryTabUI` | `0x010CD2C0` | 3392 | VERIFIED | `tabclothes\|` |
| ui | `UIController_OnActivate` | `0x010FECB0` | 1512 | VERIFIED | `UIController::OnActivate` |
| ui | `UIController_OnDeactivate` | `0x010FF2A0` | 612 | VERIFIED | `UIController::OnDeactivate` |
| ui | `UIController_RemoveScreenView` | `0x010FF520` | 1129 | VERIFIED | `UIController::RemoveScreenView` |
| ui | `OnOverMoveHandler` | `0x01206940` | 5273 | VERIFIED | `OnOverMove` |
| ui | `EnableAllButtonsEntity` | `0x0122A650` | 1526 | VERIFIED | `EnableAllButtonsEntity() nullptr == pEnt` |
| ui | `LogDisplayEntityBuilder` | `0x0122E240` | 2351 | VERIFIED | `LogDisplayEntity` |
| ui | `OnFakeScrollToEntity` | `0x01269650` | 4626 | VERIFIED | `OnFakeScrollToEntity` |
| world | `TileCoordinateHandler` | `0x009BE870` | 228 | VERIFIED | `tileX == %d, tileY == %d` |
| world | `TileLookupGuard` | `0x009D5CB0` | 1184 | VERIFIED | `Error, no tile` |
| world | `TilesheetLoader` | `0x00A42A80` | 832 | VERIFIED | `Error, tile(%d) haven't texture file` |
| world | `WorldLockText` | `0x00B077F0` | 13171 | VERIFIED | ` per World Lock` |
| world | `WorldVersionCheck` | `0x00B520B0` | 17672 | VERIFIED | `ERROR: Wrong world version: %d, dataSize %d` |
| world | `WeatherEffectText` | `0x00C19610` | 3273 | VERIFIED | `Replaces any other active Weather Effect.` |
| world | `TileDefinitionsLoader` | `0x00C40520` | 15833 | VERIFIED | `Please wait, loading tile definitions...` |
| world | `BgItemMapValidator` | `0x00C74280` | 435 | VERIFIED | `Removing illegal bg item %d from map %s` |
| world | `TileExtraParser` | `0x00C85370` | 23652 | VERIFIED | `Bad type of %d detected in tileextra. WorldName: %s` |
| world | `WorldTileMap` | `0x00C9B740` | 1204 | VERIFIED | `WorldTileMap: size: %d, %d; count: %d` |
| world | `SeedTreeItemPath` | `0x00D008D0` | 11101 | VERIFIED | `itemIDseed2tree_itemAmount` |
| world | `TilesheetPageLoader` | `0x00D222B0` | 1057 | VERIFIED | `Error loading tiles_page2.rttex` |
| world | `WorldValidation` | `0x01116790` | 616 | VERIFIED | `Validing World Now %s` |
| world | `WhiteDoorLookup` | `0x0148E8E0` | 754 | VERIFIED | `White door missing from map %s` |
| world | `World_Load` | `0x0148F0E0` | 1095 | VERIFIED | `World::Load: Version %d. f: %d, Name: %s` |

---

## Part 2 - Script-binding metadata (RmlUi + Lua)

The only true `{name -> address}` metadata in the binary: 16-byte `{const char* name, void* fn}` rows. Every row below has a function pointer landing exactly on a `.pdata` function start.

> Property tables store **bare** names (`attributes`, `x`) - the `get_`/`set_` spelling seen in write-ups is an annotation, not shipped data. Names are unique per table, not globally: `x` belongs to both `Vector2f` and `Vector2i`.

| Table | Method | Offset (RVA) |
| ----- | ------ | ------------ |
| `0x01E05030` | `_G` | `0x01614820` |
| `0x01E05030` | `package` | `0x0161FBE0` |
| `0x01E05030` | `coroutine` | `0x01614E90` |
| `0x01E05030` | `table` | `0x01615E00` |
| `0x01E05030` | `io` | `0x01617610` |
| `0x01E05030` | `os` | `0x01618200` |
| `0x01E05030` | `string` | `0x0161C180` |
| `0x01E05030` | `math` | `0x0161D940` |
| `0x01E05030` | `utf8` | `0x0161CAE0` |
| `0x01E05030` | `debug` | `0x0161ED80` |
| `0x01E05CD0` | `assert` | `0x016137B0` |
| `0x01E05CD0` | `collectgarbage` | `0x01614160` |
| `0x01E05CD0` | `dofile` | `0x01613720` |
| `0x01E05CD0` | `error` | `0x01613E70` |
| `0x01E05CD0` | `getmetatable` | `0x01613EF0` |
| `0x01E05CD0` | `ipairs` | `0x016144E0` |
| `0x01E05CD0` | `loadfile` | `0x01614530` |
| `0x01E05CD0` | `load` | `0x01613620` |
| `0x01E05CD0` | `next` | `0x016143E0` |
| `0x01E05CD0` | `pairs` | `0x01614440` |
| `0x01E05CD0` | `pcall` | `0x01613950` |
| `0x01E05CD0` | `print` | `0x01613AE0` |
| `0x01E05CD0` | `warn` | `0x01613BD0` |
| `0x01E05CD0` | `rawequal` | `0x01614000` |
| `0x01E05CD0` | `rawlen` | `0x01614050` |
| `0x01E05CD0` | `rawget` | `0x016140B0` |
| `0x01E05CD0` | `rawset` | `0x01614100` |
| `0x01E05CD0` | `select` | `0x01613890` |
| `0x01E05CD0` | `setmetatable` | `0x01613F50` |
| `0x01E05CD0` | `tonumber` | `0x01613C80` |
| `0x01E05CD0` | `tostring` | `0x01613AB0` |
| `0x01E05CD0` | `type` | `0x01614380` |
| `0x01E05CD0` | `xpcall` | `0x016139F0` |
| `0x01E06100` | `create` | `0x01614950` |
| `0x01E06100` | `resume` | `0x016148A0` |
| `0x01E06100` | `running` | `0x01614B30` |
| `0x01E06100` | `status` | `0x01614A50` |
| `0x01E06100` | `wrap` | `0x016149B0` |
| `0x01E06100` | `yield` | `0x01614A20` |
| `0x01E06100` | `isyieldable` | `0x01614AC0` |
| `0x01E06100` | `close` | `0x01614B60` |
| `0x01E06300` | `concat` | `0x01615440` |
| `0x01E06300` | `insert` | `0x01614EE0` |
| `0x01E06300` | `pack` | `0x01615670` |
| `0x01E06300` | `unpack` | `0x01615720` |
| `0x01E06300` | `remove` | `0x01615070` |
| `0x01E06300` | `move` | `0x016151F0` |
| `0x01E06300` | `sort` | `0x01615810` |
| `0x01E06490` | `close` | `0x016166A0` |
| `0x01E06490` | `flush` | `0x01616450` |
| `0x01E06490` | `input` | `0x01615E50` |
| `0x01E06490` | `lines` | `0x01615FC0` |
| `0x01E06490` | `open` | `0x01616790` |
| `0x01E06490` | `output` | `0x01615EE0` |
| `0x01E06490` | `popen` | `0x016168D0` |
| `0x01E06490` | `read` | `0x016160E0` |
| `0x01E06490` | `tmpfile` | `0x016169B0` |
| `0x01E06490` | `type` | `0x01616560` |
| `0x01E06490` | `write` | `0x016161B0` |
| `0x01E06550` | `read` | `0x01616150` |
| `0x01E06550` | `write` | `0x01616220` |
| `0x01E06550` | `lines` | `0x01615F70` |
| `0x01E06550` | `flush` | `0x016164E0` |
| `0x01E06550` | `seek` | `0x01616290` |
| `0x01E06550` | `close` | `0x01616630` |
| `0x01E06550` | `setvbuf` | `0x01616380` |
| `0x01E065E0` | `__gc` | `0x01616730` |
| `0x01E065E0` | `__close` | `0x01616730` |
| `0x01E065E0` | `__tostring` | `0x016165D0` |
| `0x01E06950` | `clock` | `0x01617F70` |
| `0x01E06950` | `date` | `0x01617820` |
| `0x01E06950` | `difftime` | `0x01617C30` |
| `0x01E06950` | `execute` | `0x01617D70` |
| `0x01E06950` | `exit` | `0x01617CF0` |
| `0x01E06950` | `getenv` | `0x01617F30` |
| `0x01E06950` | `remove` | `0x01617DE0` |
| `0x01E06950` | `rename` | `0x01617E40` |
| `0x01E06950` | `setlocale` | `0x01617C80` |
| `0x01E06950` | `time` | `0x01617AA0` |
| `0x01E06950` | `tmpname` | `0x01617EC0` |
| `0x01E06BE0` | `byte` | `0x01618720` |
| `0x01E06BE0` | `char` | `0x01618840` |
| `0x01E06BE0` | `dump` | `0x01618920` |
| `0x01E06C20` | `format` | `0x01618E50` |
| `0x01E06C20` | `gmatch` | `0x01618AF0` |
| `0x01E06C20` | `gsub` | `0x01618C00` |
| `0x01E06C20` | `len` | `0x01618250` |
| `0x01E06C20` | `lower` | `0x01618410` |
| `0x01E06C80` | `rep` | `0x01618590` |
| `0x01E06C80` | `reverse` | `0x01618370` |
| `0x01E06C80` | `sub` | `0x01618280` |
| `0x01E06C80` | `upper` | `0x016184D0` |
| `0x01E06C80` | `pack` | `0x01619690` |
| `0x01E06C80` | `packsize` | `0x01619D60` |
| `0x01E06C80` | `unpack` | `0x01619F00` |
| `0x01E072D0` | `offset` | `0x0161C6F0` |
| `0x01E072D0` | `codepoint` | `0x0161C3C0` |
| `0x01E072D0` | `char` | `0x0161C5D0` |
| `0x01E072D0` | `len` | `0x0161C250` |
| `0x01E072D0` | `codes` | `0x0161C870` |
| `0x01E073F0` | `abs` | `0x0161CB60` |
| `0x01E073F0` | `acos` | `0x0161CC90` |
| `0x01E073F0` | `asin` | `0x0161CC60` |
| `0x01E073F0` | `atan` | `0x0161CCC0` |
| `0x01E073F0` | `ceil` | `0x0161CE00` |
| `0x01E073F0` | `cos` | `0x0161CC00` |
| `0x01E073F0` | `deg` | `0x0161D1D0` |
| `0x01E073F0` | `exp` | `0x0161D1A0` |
| `0x01E073F0` | `tointeger` | `0x0161CD20` |
| `0x01E073F0` | `floor` | `0x0161CD80` |
| `0x01E073F0` | `fmod` | `0x0161CE80` |
| `0x01E073F0` | `ult` | `0x0161D090` |
| `0x01E073F0` | `log` | `0x0161D0E0` |
| `0x01E073F0` | `max` | `0x0161D2F0` |
| `0x01E073F0` | `min` | `0x0161D250` |
| `0x01E073F0` | `modf` | `0x0161CF80` |
| `0x01E073F0` | `rad` | `0x0161D210` |
| `0x01E073F0` | `sin` | `0x0161CBD0` |
| `0x01E073F0` | `sqrt` | `0x0161D050` |
| `0x01E073F0` | `tan` | `0x0161CC30` |
| `0x01E073F0` | `type` | `0x0161D390` |
| `0x01E07670` | `debug` | `0x0161E9E0` |
| `0x01E07670` | `getuservalue` | `0x0161DB40` |
| `0x01E07670` | `gethook` | `0x0161E860` |
| `0x01E07670` | `getinfo` | `0x0161DC40` |
| `0x01E07670` | `getlocal` | `0x0161E0D0` |
| `0x01E07670` | `getregistry` | `0x0161DA80` |
| `0x01E07670` | `getmetatable` | `0x0161DAA0` |
| `0x01E07670` | `getupvalue` | `0x0161E3C0` |
| `0x01E07670` | `upvaluejoin` | `0x0161E550` |
| `0x01E07670` | `upvalueid` | `0x0161E4D0` |
| `0x01E07670` | `setuservalue` | `0x0161DBC0` |
| `0x01E07670` | `sethook` | `0x0161E670` |
| `0x01E07670` | `setlocal` | `0x0161E250` |
| `0x01E07670` | `setmetatable` | `0x0161DAE0` |
| `0x01E07670` | `setupvalue` | `0x0161E440` |
| `0x01E07670` | `traceback` | `0x0161EBD0` |
| `0x01E07670` | `setcstacklimit` | `0x0161ECA0` |
| `0x02294980` | `CreateContext` | `0x015E7FA0` |
| `0x02294980` | `LoadFontFace` | `0x015E80C0` |
| `0x02294980` | `RegisterTag` | `0x015E8200` |
| `0x022949C0` | `contexts` | `0x015E8300` |
| `0x022949C0` | `key_identifier` | `0x015E8340` |
| `0x022949C0` | `key_modifier` | `0x015E8380` |
| `0x02294A00` | `red` | `0x015EA090` |
| `0x02294A00` | `green` | `0x015EA0E0` |
| `0x02294A00` | `blue` | `0x015EA130` |
| `0x02294A00` | `alpha` | `0x015EA180` |
| `0x02294A00` | `rgba` | `0x015EA1D0` |
| `0x02294A60` | `red` | `0x015EA250` |
| `0x02294A60` | `green` | `0x015EA2B0` |
| `0x02294A60` | `blue` | `0x015EA310` |
| `0x02294A60` | `alpha` | `0x015EA370` |
| `0x02294A60` | `rgba` | `0x015EA3D0` |
| `0x02294AC0` | `red` | `0x015EAAA0` |
| `0x02294AC0` | `green` | `0x015EAAF0` |
| `0x02294AC0` | `blue` | `0x015EAB40` |
| `0x02294AC0` | `alpha` | `0x015EAB90` |
| `0x02294AC0` | `rgba` | `0x015EABE0` |
| `0x02294B20` | `red` | `0x015EAC70` |
| `0x02294B20` | `green` | `0x015EACE0` |
| `0x02294B20` | `blue` | `0x015EAD50` |
| `0x02294B20` | `alpha` | `0x015EADC0` |
| `0x02294B20` | `rgba` | `0x015EAE30` |
| `0x02294B80` | `AddEventListener` | `0x015EB780` |
| `0x02294B80` | `CreateDocument` | `0x015EBC90` |
| `0x02294B80` | `LoadDocument` | `0x015EBDA0` |
| `0x02294B80` | `Render` | `0x015EBE90` |
| `0x02294B80` | `UnloadAllDocuments` | `0x015EBEC0` |
| `0x02294B80` | `UnloadDocument` | `0x015EBEE0` |
| `0x02294B80` | `Update` | `0x015EBF20` |
| `0x02294B80` | `OpenDataModel` | `0x015EB330` |
| `0x02294B80` | `ProcessMouseMove` | `0x015EB370` |
| `0x02294B80` | `ProcessMouseButtonDown` | `0x015EB3F0` |
| `0x02294B80` | `ProcessMouseButtonUp` | `0x015EB450` |
| `0x02294B80` | `ProcessMouseWheel` | `0x015EB4B0` |
| `0x02294B80` | `ProcessMouseLeave` | `0x015EB520` |
| `0x02294B80` | `IsMouseInteracting` | `0x015EB550` |
| `0x02294B80` | `ProcessKeyDown` | `0x015EB580` |
| `0x02294B80` | `ProcessKeyUp` | `0x015EB5E0` |
| `0x02294B80` | `ProcessTextInput` | `0x015EB640` |
| `0x02294CA0` | `dimensions` | `0x015EBF50` |
| `0x02294CA0` | `documents` | `0x015EBFC0` |
| `0x02294CA0` | `dp_ratio` | `0x015EC030` |
| `0x02294CA0` | `focus_element` | `0x015EC070` |
| `0x02294CA0` | `hover_element` | `0x015EC0D0` |
| `0x02294CA0` | `name` | `0x015EC130` |
| `0x02294CA0` | `root_element` | `0x015EC190` |
| `0x02294D70` | `PullToFront` | `0x015ECE60` |
| `0x02294D70` | `PushToBack` | `0x015ECE80` |
| `0x02294D70` | `Show` | `0x015ECEA0` |
| `0x02294D70` | `Hide` | `0x015ECF20` |
| `0x02294D70` | `Close` | `0x015ECF40` |
| `0x02294D70` | `CreateElement` | `0x015ECF60` |
| `0x02294D70` | `CreateTextNode` | `0x015ED0D0` |
| `0x02294E40` | `AddEventListener` | `0x015EDAB0` |
| `0x02294E40` | `AppendChild` | `0x015EDD10` |
| `0x02294E40` | `Blur` | `0x015EDE10` |
| `0x02294E40` | `Click` | `0x015EDE30` |
| `0x02294E40` | `DispatchEvent` | `0x015EDE50` |
| `0x02294E40` | `Focus` | `0x015EE3A0` |
| `0x02294E40` | `GetAttribute` | `0x015EE3C0` |
| `0x02294E40` | `GetElementById` | `0x015EE4B0` |
| `0x02294E40` | `GetElementsByTagName` | `0x015EE5A0` |
| `0x02294E40` | `QuerySelector` | `0x015EE8B0` |
| `0x02294E40` | `QuerySelectorAll` | `0x015EE9A0` |
| `0x02294E40` | `Matches` | `0x015EECB0` |
| `0x02294E40` | `HasAttribute` | `0x015EED80` |
| `0x02294E40` | `HasChildNodes` | `0x015EEE50` |
| `0x02294E40` | `InsertBefore` | `0x015EEE80` |
| `0x02294E40` | `IsClassSet` | `0x015EEFA0` |
| `0x02294E40` | `RemoveAttribute` | `0x015EF070` |
| `0x02294E40` | `RemoveChild` | `0x015EF130` |
| `0x02294E40` | `ReplaceChild` | `0x015EF1A0` |
| `0x02294E40` | `ScrollIntoView` | `0x015EF2D0` |
| `0x02294E40` | `SetAttribute` | `0x015EF300` |
| `0x02294E40` | `SetClass` | `0x015EF470` |
| `0x02294FB0` | `attributes` | `0x015EF560` |
| `0x02294FB0` | `child_nodes` | `0x015EF5D0` |
| `0x02294FB0` | `class_name` | `0x015EF640` |
| `0x02294FB0` | `client_left` | `0x015EF700` |
| `0x02294FB0` | `client_height` | `0x015EF760` |
| `0x02294FB0` | `client_top` | `0x015EF7C0` |
| `0x02294FB0` | `client_width` | `0x015EF820` |
| `0x02294FB0` | `first_child` | `0x015EF880` |
| `0x02294FB0` | `id` | `0x015EF8E0` |
| `0x02294FB0` | `inner_rml` | `0x015EF940` |
| `0x02294FB0` | `last_child` | `0x015EF9F0` |
| `0x02294FB0` | `next_sibling` | `0x015EFA50` |
| `0x02294FB0` | `offset_height` | `0x015EFAB0` |
| `0x02294FB0` | `offset_left` | `0x015EFB10` |
| `0x02294FB0` | `offset_parent` | `0x015EFB70` |
| `0x02294FB0` | `offset_top` | `0x015EFBD0` |
| `0x02294FB0` | `offset_width` | `0x015EFC30` |
| `0x02294FB0` | `owner_document` | `0x015EFC90` |
| `0x02294FB0` | `parent_node` | `0x015EFCF0` |
| `0x02294FB0` | `previous_sibling` | `0x015EFD50` |
| `0x02294FB0` | `scroll_height` | `0x015EFDB0` |
| `0x02294FB0` | `scroll_left` | `0x015EFE10` |
| `0x02294FB0` | `scroll_top` | `0x015EFE70` |
| `0x02294FB0` | `scroll_width` | `0x015EFED0` |
| `0x02294FB0` | `style` | `0x015EFF30` |
| `0x02294FB0` | `tag_name` | `0x015EFFA0` |
| `0x02295160` | `class_name` | `0x015F0000` |
| `0x02295160` | `id` | `0x015F00F0` |
| `0x02295160` | `inner_rml` | `0x015F01E0` |
| `0x02295160` | `scroll_left` | `0x015F02E0` |
| `0x02295160` | `scroll_top` | `0x015F0350` |
| `0x02295290` | `current_element` | `0x015F2300` |
| `0x02295290` | `type` | `0x015F2360` |
| `0x02295290` | `target_element` | `0x015F2540` |
| `0x02295290` | `parameters` | `0x015F25A0` |
| `0x022952E0` | `DotProduct` | `0x015F3330` |
| `0x022952E0` | `Normalise` | `0x015F33A0` |
| `0x022952E0` | `Rotate` | `0x015F3450` |
| `0x02295320` | `x` | `0x015F3520` |
| `0x02295320` | `y` | `0x015F3570` |
| `0x02295320` | `magnitude` | `0x015F35C0` |
| `0x02295390` | `x` | `0x015F3E20` |
| `0x02295390` | `y` | `0x015F3E70` |
| `0x02295390` | `magnitude` | `0x015F3EC0` |
| `0x02295420` | `disabled` | `0x015F49F0` |
| `0x02295420` | `name` | `0x015F4A40` |
| `0x02295420` | `value` | `0x015F4AF0` |
| `0x02295460` | `disabled` | `0x015F4BB0` |
| `0x02295460` | `name` | `0x015F4C20` |
| `0x02295460` | `value` | `0x015F4D10` |
| `0x022954A0` | `Select` | `0x015F5160` |
| `0x022954A0` | `SetSelection` | `0x015F5180` |
| `0x022954A0` | `GetSelection` | `0x015F51D0` |
| `0x022954E0` | `checked` | `0x015F52B0` |
| `0x022954E0` | `maxlength` | `0x015F53A0` |
| `0x022954E0` | `size` | `0x015F54A0` |
| `0x022954E0` | `max` | `0x015F5590` |
| `0x022954E0` | `min` | `0x015F5680` |
| `0x022954E0` | `step` | `0x015F5770` |
| `0x02295550` | `checked` | `0x015F5860` |
| `0x02295550` | `maxlength` | `0x015F59C0` |
| `0x02295550` | `size` | `0x015F5AC0` |
| `0x02295550` | `max` | `0x015F5BB0` |
| `0x02295550` | `min` | `0x015F5CB0` |
| `0x02295550` | `step` | `0x015F5DB0` |
| `0x022955C0` | `Add` | `0x015F6390` |
| `0x022955C0` | `Remove` | `0x015F6540` |
| `0x022955C0` | `RemoveAll` | `0x015F6690` |
| `0x02295650` | `Select` | `0x015F6BF0` |
| `0x02295650` | `SetSelection` | `0x015F6C10` |
| `0x02295650` | `GetSelection` | `0x015F6C60` |
| `0x02295690` | `cols` | `0x015F6D40` |
| `0x02295690` | `maxlength` | `0x015F6D90` |
| `0x02295690` | `rows` | `0x015F6DE0` |
| `0x02295690` | `wordwrap` | `0x015F6E30` |
| `0x022956E0` | `cols` | `0x015F6E80` |
| `0x022956E0` | `maxlength` | `0x015F6EE0` |
| `0x022956E0` | `rows` | `0x015F6F40` |
| `0x022956E0` | `wordwrap` | `0x015F6FA0` |

---

## Small Info

**These RVAs are per-build.** Growtopia re-randomises layout on every update, so they must be re-derived each time - which is what this repo automates. Never hardcode them; re-read this file after each release.

I Wish they could fix bots bruh
