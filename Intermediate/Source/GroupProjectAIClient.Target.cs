using UnrealBuildTool;

public class GroupProjectAIClientTarget : TargetRules
{
	public GroupProjectAIClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("GroupProjectAI");
	}
}
