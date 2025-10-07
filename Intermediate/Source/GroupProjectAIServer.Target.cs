using UnrealBuildTool;

public class GroupProjectAIServerTarget : TargetRules
{
	public GroupProjectAIServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("GroupProjectAI");
	}
}
