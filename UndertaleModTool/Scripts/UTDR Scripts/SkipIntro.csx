// Script v1.0 by BioTomateDE for UndertaleModTool v0.9
// Licensed under GPL-3.0-only

EnsureDataLoaded();
CodeImportGroup importGroup = new(Data);

if (Data.Code.ByName("gml_Object_obj_initializer2_Step_0") is { } code)
{
    // Deltarune
    importGroup.QueueFindReplace(code, "room_goto(roomchoice)", "room_goto(PLACE_MENU)");
}
else if (Data.Fonts.ByName("fnt_ja_main") is null && Data.Code.ByName("gml_Object_obj_time_Other_2") is { } codeGameStart)
{
    // Undertale - pre console-ports (0.99, 1.00, 1.001 Windows/Linux)
    importGroup.QueueFindReplace(codeGameStart, "room_goto_next()", "room_goto(room_intromenu)");
}
else if (Data.Code.ByName("gml_Object_obj_time_Step_1") is { } codeStep)
{
    // Undertale - post console-ports (1.001 PlayStation, 1.02+)
    importGroup.QueueFindReplace(codeStep, "room_goto_next()", "room_goto(room_intromenu)");
}
else
{
    ScriptError("Unknown game!\nThis script only works for Undertale and Deltarune.");
    return;
}
importGroup.Import();
ScriptMessage("Done! The intro will now be skipped.");
