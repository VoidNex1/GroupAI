using UnrealBuildTool;

public class GroupProjectAITarget : TargetRules
{
	public GroupProjectAITarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("GroupProjectAI");
	}
}
