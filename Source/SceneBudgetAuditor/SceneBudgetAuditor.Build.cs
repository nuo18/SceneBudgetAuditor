using UnrealBuildTool;

public class SceneBudgetAuditor : ModuleRules
{
	public SceneBudgetAuditor(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = ModuleRules.PCHUsageMode.UseExplicitOrSharedPCHs;
			
		
		PublicDependencyModuleNames.AddRange(
			new string[]
			{
				"Core",
				"CoreUObject",
				"Engine"
				// ... add other public dependencies that you statically link with here ...
			}
			);
			
		
		PrivateDependencyModuleNames.AddRange(
			new string[]
			{
				"Slate",
				"SlateCore",
				"UnrealEd",
				"EditorSubsystem",
				"AssetRegistry",
				"ToolMenus"
				// ... add private dependencies that you statically link with here ...	
			}
			);
	}
}
